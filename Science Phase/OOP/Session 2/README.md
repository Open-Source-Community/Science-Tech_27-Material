[Canva Templates](https://www.canva.com/design/DAHcebduxmY/mCxJ8e1x1asgd0z-kqIF1Q/edit)

# Part 1 — Designing Class Structures: Abstraction, Inheritance, Interfaces, Composition & Class Relationships

> **Science & Technology Committee — Software Engineering Bootcamp Track**
> **Course Track:** Object-Oriented Programming (OOP) in C# / .NET
> **Templates:** [Canva Templates](https://www.canva.com/design/DAHcebduxmY/mCxJ8e1x1asgd0z-kqIF1Q/edit)

---

## Table of Contents

1. [The Challenge: Diverse Products in an E-Commerce Store](#1-the-challenge-diverse-products-in-an-e-commerce-store)
2. [Abstraction & Abstract Classes](#2-abstraction--abstract-classes)
3. [Inheritance: The "IS-A" Relationship](#3-inheritance-the-is-a-relationship)
4. [The Limits of Inheritance](#4-the-limits-of-inheritance)
5. [Interfaces: The Behavioral Contract](#5-interfaces-the-behavioral-contract)
6. [Abstract Class vs. Interface: Which to Choose?](#6-abstract-class-vs-interface-which-to-choose)
7. [Relationships Between Classes](#7-relationships-between-classes)
   - [7.1 Dependency: Uses Briefly](#71-dependency-uses-briefly)
   - [7.2 Association: Knows](#72-association-knows)
   - [7.3 Aggregation: Group, Parts Can Leave](#73-aggregation-group-parts-can-leave)
   - [7.4 Composition: Owns Its Parts](#74-composition-owns-its-parts)
   - [7.5 Inheritance and Realization](#75-inheritance-and-realization)
   - [7.6 The One Test That Decides Everything](#76-the-one-test-that-decides-everything)
   - [7.7 UML Arrows Cheat Sheet](#77-uml-arrows-cheat-sheet)
8. [Composition vs. Inheritance: "HAS-A" vs. "IS-A"](#8-composition-vs-inheritance-has-a-vs-is-a)
   - [8.1 The Famous Rule](#81-the-famous-rule)
   - [8.2 Why Inheritance Can Cause Trouble](#82-why-inheritance-can-cause-trouble)
   - [8.3 The Solution: Build with Parts](#83-the-solution-build-with-parts)
   - [8.4 Example: The Address](#84-example-the-address)
   - [8.5 So Is Inheritance Bad?](#85-so-is-inheritance-bad)
   - [8.6 Common Mistakes](#86-common-mistakes)
   - [8.7 Key Takeaways](#87-key-takeaways)
   - [8.8 Quick Quiz](#88-quick-quiz)
   - [8.9 Discussion Questions for the Session](#89-discussion-questions-for-the-session)
9. [Common Beginner Mistakes](#9-common-beginner-mistakes)
10. [Summary & Self-Assessment](#10-summary--self-assessment)

---

## Roadmap

This part answers one big question: **"How do I structure my classes, and how are they related to each other?"**

```
Problem (God Class)
      ↓
Abstraction  →  Inheritance (IS-A)  →  Limits of Inheritance
                                              ↓
                                   Interfaces (CAN-DO)
                                              ↓
                    Class Relationships (Dependency → Association → Aggregation → Composition)
                                              ↓
                       Composition vs. Inheritance (HAS-A vs. IS-A)
```

---

## 1. The Challenge: Diverse Products in an E-Commerce Store

In weeks 1 and 2, our `Product` class assumed all items had physical stock. In modern commerce, not everything is a physical box in a warehouse:

- **Physical Products** (Laptops, Keyboards): weight, shipping dimensions, limited warehouse inventory.
- **Digital Products** (E-books, Software licenses): download URLs, file sizes in MB, infinite stock.
- **Subscription Products** (Cloud storage, Monthly coffee beans): recurring billing cycles and renewal periods.

If we stuff every field into one `Product` class, we get an unmaintainable monster where half the fields are unused or `null`:

```csharp
// ❌ The "God Class" Anti-Pattern:
public class Product
{
    // Physical stuff
    public double WeightKg { get; set; }        // Null for software!

    // Digital stuff
    public string DownloadUrl { get; set; }     // Null for laptops!

    // Subscription stuff
    public int BillingCycleMonths { get; set; } // Meaningless for keyboards!
}
```

**Goal:** share common attributes, customize specific behavior, and keep the design flexible.
**Tools:** Abstraction → Inheritance → Interfaces → Composition.

---

## 2. Abstraction & Abstract Classes

### What is Abstraction?
**Abstraction** means focusing on the essential characteristics of an entity while hiding complex implementation details.

In our system, what is a "Product"? Can you walk into a store and say *"I want to buy a pure product"*? No! You buy a *laptop*, a *book*, or a *Spotify subscription*. So `Product` is an **abstract concept**, and it should not be possible to create a generic `Product` directly.

### The `abstract` Keyword
Marking a class as `abstract` prevents anyone from writing `new Product()`:

```csharp
public abstract class Product
{
    public string Id { get; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    protected Product(string id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    // Abstract method: every subclass MUST implement this, but Product doesn't know how!
    public abstract decimal CalculateShippingCost();
}
```

> [!NOTE]
> - An `abstract class` cannot be instantiated with `new`.
> - An `abstract method` has **no body `{}`** in the base class. It is an order: *"Any subclass that inherits from me must write its own logic for this method!"*

---

## 3. Inheritance: The "IS-A" Relationship

**Inheritance** lets a child (derived) class receive all the properties, fields, and methods of a parent (base) class.

- A `PhysicalProduct` **is a** `Product`.
- A `DigitalProduct` **is a** `Product`.

```
              ┌─────────────────────────────────────┐
              │          Product (Abstract)         │
              │  - Id, Name, Price                  │
              │  - CalculateShippingCost() [abstract]│
              └──────────────────┬──────────────────┘
                                 │
         ┌───────────────────────┼────────────────────────┐
         ▼                       ▼                        ▼
┌──────────────────┐    ┌──────────────────┐    ┌──────────────────┐
│ PhysicalProduct  │    │  DigitalProduct  │    │SubscriptionProd..│
│ - WeightKg       │    │ - DownloadUrl    │    │ - BillingCycle   │
│ - ShippingFee    │    │ - FileSizeMB     │    │ - RenewalNotice  │
└──────────────────┘    └──────────────────┘    └──────────────────┘
```

### Syntax & Constructor Chaining (`base`)

```csharp
public class PhysicalProduct : Product // ':' signifies inheritance ("is a")
{
    public double WeightKg { get; set; }
    public int StockQuantity { get; set; }

    // ': base(...)' passes common data up to Product's constructor
    public PhysicalProduct(string id, string name, decimal price, double weightKg, int initialStock)
        : base(id, name, price)
    {
        WeightKg = weightKg;
        StockQuantity = initialStock;
    }

    // Implementing the abstract method from Product
    public override decimal CalculateShippingCost()
    {
        return 10.00m + (decimal)WeightKg * 2.50m; // Base $10 fee + $2.50 per kg
    }
}
```

```csharp
public class DigitalProduct : Product
{
    public string DownloadUrl { get; set; }
    public double FileSizeMB { get; set; }

    public DigitalProduct(string id, string name, decimal price, string downloadUrl, double fileSizeMB)
        : base(id, name, price)
    {
        DownloadUrl = downloadUrl;
        FileSizeMB = fileSizeMB;
    }

    public override decimal CalculateShippingCost()
    {
        return 0.00m; // Digital delivery is completely free!
    }
}
```

### ⚠️ Inheritance Pitfall: Forgetting `: base(...)`
If a base class has no parameterless constructor, the child's constructor won't compile unless it explicitly calls `base(...)`.

---

## 4. The Limits of Inheritance

As software grows, pure class inheritance starts breaking down.

### 4.1 Single Inheritance & the Diamond Problem
In C# (and Java), **a class can inherit from only ONE base class**. Why? If a class could inherit from several classes that define the same method, the computer wouldn't know which one to run. This is the dreaded **Diamond Problem**.

### 4.2 Behaviors Don't Fit Neat Trees
- Can an item be both **taxable** and **shippable**? Yes!
- Is a customer's address taxable too? A `Customer` is not a `Product`, so it can't inherit from `Product`.

### 4.3 Deep Hierarchies Become Brittle
Changes to a base class ripple down and can break every subclass.

> **How do we represent capabilities that cross different class hierarchies?**
> With **Interfaces** (next section) and **Composition** (Sections 7 and 8).

---

## 5. Interfaces: The Behavioral Contract

An **Interface** is a pure contract. It declares *what* a class can do, without specifying *how*.

- By C# convention, interface names start with a capital `I` (`IShippable`, `IDownloadable`, `ITaxable`).
- A class can implement **multiple interfaces** at the same time.

```mermaid
classDiagram
    class IShippable {
        <<interface>>
        +double WeightKg
        +decimal CalculateShipping()
    }
    class ITaxable {
        <<interface>>
        +decimal CalculateTax(decimal rate)
    }
    class IDownloadable {
        <<interface>>
        +string DownloadUrl
        +void GenerateDownloadLink()
    }

    class PhysicalProduct {
        +string Name
        +decimal Price
    }

    IShippable <|.. PhysicalProduct
    ITaxable <|.. PhysicalProduct
```

### Declaring Interfaces

```csharp
namespace NexusCommerce.Contracts
{
    public interface IShippable
    {
        double WeightKg { get; }
        Dimensions PackageDimensions { get; }
        decimal CalculateShippingCost();
    }

    public interface ITaxable
    {
        decimal CalculateTax(decimal taxRatePercentage);
    }
}
```

### Implementing Multiple Interfaces

```csharp
public class PhysicalProduct : Product, IShippable, ITaxable
{
    public double WeightKg { get; set; }
    public Dimensions PackageDimensions { get; set; }

    public PhysicalProduct(string id, string name, decimal price, double weight, Dimensions dims)
        : base(id, name, price)
    {
        WeightKg = weight;
        PackageDimensions = dims;
    }

    // Implementing IShippable
    public decimal CalculateShippingCost()
    {
        return 15.00m + (decimal)WeightKg * 1.50m;
    }

    // Implementing ITaxable
    public decimal CalculateTax(decimal taxRatePercentage)
    {
        return Price * (taxRatePercentage / 100m);
    }
}
```

### Why It's Powerful
Any service only needs to care about the **contract**, not the concrete class:

```csharp
public class ShippingService
{
    public void Dispatch(IShippable item)
    {
        Console.WriteLine($"Shipping item weighing {item.WeightKg}kg for ${item.CalculateShippingCost()}");
    }
}
```

`ShippingService` doesn't even care if the item is a `Product`. It could be furniture, a warranty document, or a promotional swag bag. If it implements `IShippable`, it can be dispatched.

---

## 6. Abstract Class vs. Interface: Which to Choose?

| Criterion | Abstract Class | Interface |
| :--- | :--- | :--- |
| **Relationship** | **"IS-A"** (identity / taxonomy) | **"CAN-DO"** (behavior / capability) |
| **Inheritance** | Single (only ONE base class) | Multiple (unlimited interfaces) |
| **State / Fields** | Can have private fields, state & constructors | Cannot have instance fields or state |
| **Code Reuse** | Can provide complete shared method bodies | Primarily signatures (contracts) |
| **Best Used For** | Core base types that share code & data | Pluggable behaviors, cross-cutting contracts |

**Rule of thumb:**
- Shared **identity + code + data** → abstract class.
- Shared **capability** across unrelated types → interface.

---

## 7. Relationships Between Classes

> When one class needs another class, **how are they connected?**

There are several answers. Each one affects how easy your code is to **change**, **test**, and **understand**.

Think of it like relationships between people:

| In real life | In code |
| :--- | :--- |
| Someone you ask for directions once | **Dependency** |
| A friend whose number you keep | **Association** |
| A football team and its players | **Aggregation** |
| A house and its rooms | **Composition** |
| A parent and child | **Inheritance** |

They go from the **weakest** link to the **strongest** one:

```
Dependency → Association → Aggregation → Composition → Inheritance
 (weakest)                                               (strongest)
```

> **Golden rule:** use the **weakest** relationship that still tells the truth. Weak links keep your code flexible.

### 7.1 Dependency: Uses Briefly

*"I use you for a moment."* A class uses another class **only inside a method**, then forgets it. It never saves it.

**Real life:** you ask a stranger for directions. You use them once, then walk away.

```csharp
public class ShippingService
{
    // IShippable is only a parameter. ShippingService doesn't keep it.
    public void Dispatch(IShippable item)
    {
        Console.WriteLine($"Shipping: ${item.CalculateShippingCost()}");
    }
}
```

**How to spot it:** the other class appears only as a **method parameter** or **local variable**. No field.

### 7.2 Association: Knows

*"I know you."* A class **keeps a reference** to another class. They know each other, but each one can live without the other.

**Real life:** a friend whose number is in your phone. If you delete the number, your friend still exists.

```csharp
public class Order
{
    public Customer Customer { get; set; }   // Order knows its Customer
}
```

If the order is deleted, the customer is still there.

**How to spot it:** a **field or property** that holds the other object, and neither depends on the other for survival.

### 7.3 Aggregation: Group, Parts Can Leave

*"We are a group, but members can leave."* A whole is made of parts, but the **parts can live on their own**. The whole didn't create them. It just gathers them.

**Real life:** a football team and its players. If the team breaks up, the players still exist and can join other teams.

```csharp
public class Warehouse
{
    public List<Product> Products { get; } = new();   // products are created elsewhere
}
```

If the warehouse closes, the products still exist and can move to another warehouse.

**How to spot it:** the parts are **passed in from outside**, and the same part could belong to more than one whole.

### 7.4 Composition: Owns Its Parts

*"I own you, and you die with me."* A whole is made of parts, and it **creates and owns** them. If the whole is destroyed, the parts have no reason to exist.

**Real life:** a house and its rooms. If the house is demolished, the rooms are gone too. A room can't exist alone.

```csharp
public class Order
{
    private readonly List<OrderLine> _lines = new();      // private: only Order controls it

    public void AddLine(Product product, int quantity)
        => _lines.Add(new OrderLine(product, quantity));  // Order creates its own parts
}
```

An order line like "2 × Keyboard" means nothing without its order.

**How to spot it:** the whole creates the parts with `new`, keeps them **private**, and nobody else shares them.

### 7.5 Inheritance and Realization

- **Inheritance, "is a":** `PhysicalProduct` **is a** `Product`.
- **Realization, "can do":** `PhysicalProduct` **can** be shipped, because it implements `IShippable`.

### 7.6 The One Test That Decides Everything

Ask: **"If I delete A, what happens to B?"**

| If A is deleted... | Relationship |
| :--- | :--- |
| A never stored B (only used it in a method) | **Dependency** |
| B is fine, and they only know each other | **Association** |
| B is fine, but A was a group made of B's | **Aggregation** |
| B must be deleted too | **Composition** |

**Quick examples**

| Pair | Relationship | Why |
| :--- | :--- | :--- |
| `ShippingService` uses `IShippable` in a method | Dependency | Used once, not stored |
| `Order` ↔ `Customer` | Association | Customer lives on after the order |
| `Warehouse` ↔ `Product` | Aggregation | Products can move to another warehouse |
| `Order` ↔ `OrderLine` | Composition | A line is meaningless without its order |

> **Important:** in C#, the code for association, aggregation, and composition looks very similar. The difference is in your **design intention**: who creates the part, and who controls its life.

### 7.7 UML Arrows Cheat Sheet

```mermaid
classDiagram
    direction LR
    class ShippingService
    class IShippable { <<interface>> }
    class Customer
    class Order
    class OrderLine
    class Warehouse
    class Product

    ShippingService ..> IShippable : Dependency
    Order "*" --> "1" Customer : Association
    Warehouse "1" o-- "*" Product : Aggregation
    Order "1" *-- "*" OrderLine : Composition
```

| Arrow | Name | Easy way to remember |
| :--- | :--- | :--- |
| `..>` | Dependency | Dotted = temporary |
| `-->` | Association | Solid arrow = I hold you |
| `o--` | Aggregation | **Empty** diamond = parts can leave |
| `*--` | Composition | **Filled** diamond = full ownership |

The diamond always sits on the **whole** side.

---

## 8. Composition vs. Inheritance: "HAS-A" vs. "IS-A"

### 8.1 The Famous Rule

> **"Favor composition over inheritance."**
> — Gang of Four (GoF)

Notice it says **favor**, not "never use inheritance." It means: **think about composition first.**

| | Inheritance | Composition |
| :--- | :--- | :--- |
| **Question** | "Is it a...?" | "Does it have a...?" |
| **Relationship** | IS-A | HAS-A |
| **Coupling** | Tight | Loose |
| **Can change while running?** | No | Yes |

**Simple picture:**
- **Inheritance = a family tree.** You are born into one fixed family.
- **Composition = LEGO.** You snap pieces together and swap them whenever you want.

### 8.2 Why Inheritance Can Cause Trouble

**1. Changes ripple down.** If the parent class changes, **every child** can break, sometimes without anyone noticing.

**2. Only one parent allowed.** In C#, a class can inherit from **only one** class. If you use that slot just to reuse code, it's gone.

**3. Class explosion.** Say a product can be **physical or digital**, and **discounted or not**:

```
PhysicalProduct
DigitalProduct
DiscountedPhysicalProduct
DiscountedDigitalProduct
... and it doubles every time you add a new feature!
```

**4. Inheriting things that don't make sense.**

```csharp
public class Bird { public virtual void Fly() { } }

public class Penguin : Bird
{
    public override void Fly() => throw new Exception("Penguins can't fly!");   // ❌
}
```

A `Penguin` **is a** `Bird`, but it breaks the promise that birds can fly.

### 8.3 The Solution: Build with Parts

Instead of creating a class for every combination, give the product a **discount part** that can be swapped.

**Step 1: Describe the changing behavior as a contract.**

```csharp
public interface IDiscountPolicy
{
    decimal Apply(decimal price);
}
```

**Step 2: Write small, simple parts.**

```csharp
public class NoDiscount : IDiscountPolicy
{
    public decimal Apply(decimal price) => price;
}

public class PercentageDiscount : IDiscountPolicy
{
    private readonly decimal _percent;
    public PercentageDiscount(decimal percent) => _percent = percent;

    public decimal Apply(decimal price) => price * (1 - _percent / 100m);
}
```

**Step 3: The product HAS-A discount.**

```csharp
public abstract class Product
{
    public decimal Price { get; }
    public IDiscountPolicy Discount { get; set; } = new NoDiscount();

    public decimal GetFinalPrice() => Discount.Apply(Price);   // hand the work to the part
}
```

**Step 4: Swap it anytime.**

```csharp
laptop.Discount = new PercentageDiscount(10);   // 10% off, just one line!
```

**Before vs. after**

| | Inheritance | Composition |
| :--- | :--- | :--- |
| Adding a new discount | New classes for each product type | **One** new small class |
| Changing a discount later | Impossible | **One line** |
| Duplicated code | Yes | No |

### 8.4 Example: The Address

Is a `Customer` an `Address`? **No.** Does a `Customer` **have** an address? **Yes.**

```csharp
// ❌ Wrong: copying the same fields into every class
public class Customer { public string Street, City, Country; }
public class Order    { public string ShipStreet, ShipCity, ShipCountry; }

// ❌ Also wrong: inheriting just to reuse fields
public class Customer : Address { }     // "A customer IS an address"? Nonsense!

// ✅ Right: build one Address and use it everywhere
public class Address  { public string Street, City, Country; }
public class Customer { public Address ShippingAddress { get; set; } }
public class Order    { public Address ShippingAddress { get; set; } }
```

One definition, reused everywhere. Fix it once and every class benefits.

*(How to define `Address` cleanly as a Value Object is covered in Part 2.)*

### 8.5 So Is Inheritance Bad?

**No.** Use it when **all** of these are true:

- ✅ It is a true **"is-a"** (and it behaves correctly everywhere the parent is used)
- ✅ The children **share real code and data**
- ✅ The hierarchy is **small and stable**

That's why `PhysicalProduct`, `DigitalProduct`, and `SubscriptionProduct` **are** a good use of inheritance. Each one truly **is a** `Product`.

**Best practice: use both**

```
Inheritance  →  the stable identity     (PhysicalProduct IS-A Product)
Composition  →  the parts that change   (Product HAS-A IDiscountPolicy)
```

| Use Inheritance when... | Use Composition / Interfaces when... |
| :--- | :--- |
| True "is-a" | "has-a" or "can-do" |
| Shared code and data | You need to mix and swap behavior |
| Shallow, stable hierarchy | Behavior will change or grow |

### 8.6 Common Mistakes

| Mistake | Fix |
| :--- | :--- |
| Inheriting just to reuse code (`Customer : Address`) | Ask "is-a?" first. If no, use composition. |
| Very deep inheritance trees | Keep them shallow; use interfaces and parts. |
| Making the parts public (`public List<OrderLine> Lines { get; set; }`) | Keep parts `private`; expose safe methods. |
| Using `if/else` on a type flag to change behavior | Plug in a part (like `IDiscountPolicy`). |

### 8.7 Key Takeaways

1. **Dependency** → uses briefly. **Association** → knows. **Aggregation** → group; parts can leave. **Composition** → owns; parts die with it.
2. Ask **"If I delete A, what happens to B?"** to decide.
3. Use the **weakest** relationship that tells the truth.
4. **IS-A** (inheritance) is tightly coupled. **HAS-A** (composition) is flexible.
5. **Favor composition**, and keep inheritance for true, shallow "is-a" families.

### 8.8 Quick Quiz

1. **A method receives a `Report`, prints it, and forgets it. What is the relationship?**
   *Dependency.*

2. **A `Team` holds `Player`s who can transfer to other teams. Which relationship?**
   *Aggregation.*

3. **Why is `Order` → `OrderLine` composition and not aggregation?**
   *A line has no meaning without its order, and it's created and owned by the order.*

4. **Why is `Penguin : Bird` (with `Fly()`) a bad design?**
   *A penguin can't fly, so it breaks what `Bird` promises.*

5. **How does composition help with the "discount × product type" problem?**
   *Instead of a class for every combination, the product holds a swappable discount part.*

### 8.9 Discussion Questions for the Session

- Think of an app you use daily. Can you find one example of each relationship in it?
- Where have you seen an inheritance tree that felt too deep or too fragile?
- Would you rather add a new feature by writing a new class, or by editing five old ones? Why does that matter?

---

## 9. Common Beginner Mistakes

### ❌ Mistake 1: The God Class
Cramming every possible field into one class (Section 1). Split it with inheritance or composition.

### ❌ Mistake 2: Forgetting `: base(...)`
Child constructors must call a base constructor when the base has no parameterless one (Section 3).

### ❌ Mistake 3: Deep Inheritance Trees
`Object` → `StoreItem` → `SellableItem` → `PhysicalItem` → `ElectronicItem` → `Laptop` creates brittle code that is nearly impossible to refactor. Prefer composition and interfaces.

### ❌ Mistake 4: Making Everything an Interface Prematurely
Don't create `IProduct` if `Product` is a simple data model with no alternative implementations. Interfaces shine when multiple implementations exist or when decoupling external services.

### ❌ Mistake 5: Using Inheritance Just to Reuse Code
If the relationship is not truly "is-a", use composition instead.

---

## 10. Summary & Self-Assessment

**Key takeaways**
- **Abstraction** hides details and exposes essentials; `abstract` classes can't be instantiated.
- **Inheritance** = "IS-A". One base class only.
- **Interfaces** = "CAN-DO". Implement as many as you want.
- **Class relationships** from weak to strong: Dependency → Association → Aggregation → Composition → Inheritance.
- **Favor composition over inheritance.**

**Questions**

1. **Why can't we instantiate an abstract class?**
   *Answer:* Abstract classes are incomplete conceptual blueprints meant only to be inherited and specialized.
2. **Can a C# class implement more than one interface? Inherit more than one class?**
   *Answer:* It can implement as many interfaces as needed, but inherit from only one base class.
3. **What does "Favor composition over inheritance" mean?**
   *Answer:* Instead of rigid "is-a" hierarchies, build flexible systems by combining smaller, focused objects that "have-a" reference to other components.
4. **What is the difference between Aggregation and Composition?**
   *Answer:* In aggregation the part can exist independently of the whole; in composition the whole owns the part and the part's lifetime ends with the whole.
5. **When would you choose an interface over an abstract class?**
   *Answer:* When you're describing a capability that can apply to unrelated classes and no shared state or code is required.

