# Polymorphism

**Prepared by Hamdy**
Session 03 — Week 3: Abstraction, Inheritance & Polymorphism
Software Engineering Bootcamp Track · Object-Oriented Programming in C# / .NET · Beginner to Intermediate


---

**Canva Slide Link:** https://canva.link/k0dxqki24nex5jn

## Agenda

1. Revision on the 4 Pillars of OOP
2. Up/Down casting
3. Polymorphism
4. Method Overloading
5. Method Overriding

---

## Up/Down Casting

### Upcasting: Child → Base, always safe

**Definition:** Treating a child object as its base type. It is implicit, because every child *is-a* base.

**Example:**

```csharp
Product item = new PhysicalProduct("P1", "Mouse", 50m, 0.3, 8); // no cast needed
```

### Downcasting: Base → Child, explicit and risky

**Definition:** Converting a base type reference back to its real child type, to reach members only the child has. It needs an explicit cast and can fail.

**Example:**

```csharp
Product item = new Product();
PhysicalProduct p = (PhysicalProduct)item; // throws InvalidCastException if item is not one
```

---

## Part 1: Polymorphism

> Treat different products as one `Product` type and let each act its own way.

### One base type, many behaviors

From Greek:
- **poly** means "many"
- **morph** means "forms"

### One call, many forms

**Definition:** Use objects through a common base type while each runs its own behavior at runtime.

**Example:** A checkout cart holds a `List<Product>` with physical and digital items.

---

## Two Forms: Overloading & Overriding

- **Overloading:** Same method name, different parameters, in the same class. The compiler picks the method (**compile time**).
- **Overriding:** A child class replaces a base method that has the same signature. The object's real type decides (**runtime**).

---

## Part 2: Method Overloading

> Same method name, different parameters — resolved at compile time.

### Compile-time polymorphism

**Definition:** Multiple methods share the same name in one class, differing in parameter count, types, or order.

**Example:** `ApplyDiscount(decimal amount)` vs. `ApplyDiscount(int percent)` vs. `ApplyDiscount(int percent, decimal cap)`.

### The class hierarchy used in the examples

#### Base class: `Product.cs`

Shared data for every product. It is **abstract**: no `new Product()`.

```csharp
public abstract class Product
{
    public string Id { get; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    protected Product(string id, string name, decimal price)
    {
        Id = id; Name = name; Price = price;
    }
    public abstract decimal CalculateShippingCost();
}
```

#### `PhysicalProduct.cs`

Adds weight and stock. Shipping: $10 + $2.50 per kg.

```csharp
public class PhysicalProduct : Product
{
    public double WeightKg { get; set; }
    public int StockQuantity { get; set; }

    public PhysicalProduct(string id, string name,
        decimal price, double weightKg, int stock)
        : base(id, name, price)
    {
        WeightKg = weightKg; StockQuantity = stock;
    }

    public override decimal CalculateShippingCost()
        => 10.00m + (decimal)WeightKg * 2.50m;
}
```

#### `DigitalProduct.cs`

Adds a download link and a file size. Shipping is free.

```csharp
public class DigitalProduct : Product
{
    public string DownloadUrl { get; set; }
    public double FileSizeMB { get; set; }

    public DigitalProduct(string id, string name,
        decimal price, string url, double sizeMB)
        : base(id, name, price)
    {
        DownloadUrl = url; FileSizeMB = sizeMB;
    }

    public override decimal CalculateShippingCost()
        => 0.00m; // Digital delivery is free
}
```

### Overloading in code: `Product.cs`

Same name, different params:
- type (`decimal` vs `int`)
- count (1 vs 2)

Picked at compile time.

```csharp
public abstract class Product
{
    // 1. Flat dollar discount
    public decimal ApplyDiscount(decimal flatAmount)
        => Math.Max(0, Price - flatAmount);

    // 2. Percentage discount (different param type)
    public decimal ApplyDiscount(int percent)
        => Price * (1 - percent / 100m);

    // 3. Percentage with max cap (different count)
    public decimal ApplyDiscount(int percent, decimal cap)
        => Price - Math.Min(Price * percent / 100m, cap);
}
```

### Compile-time resolution: `Checkout.cs`

The compiler checks argument types and count before the app even runs.

```csharp
var item = new PhysicalProduct("P1", "Mouse", 50m, 0.3, 8);

// Compiler picks the right overload by arguments
decimal p1 = item.ApplyDiscount(10.00m); // decimal → #1
decimal p2 = item.ApplyDiscount(20);     // int → #2
decimal p3 = item.ApplyDiscount(20, 5m); // (int, dec) → #3

// ❌ Return type alone is NOT valid overloading:
// int ApplyDiscount(int p) => ... // Compile error!
```

---

## Part 3: Method Overriding

> Pick the right keyword and safely reach members of a specific subclass.

### Keywords

| Keyword    | Default body in base?                         | Must subclass override? |
|------------|-----------------------------------------------|-------------------------|
| `abstract` | ❌ No, a body is forbidden                    | ✅ Yes                  |

| Keyword    | Meaning                                       |
|------------|-----------------------------------------------|
| `override` | Goes on the child method to replace base behavior |

### One cart

The list type is `Product`. It holds physical and digital items.

```csharp
List<Product> cart = new List<Product>
{
    new PhysicalProduct("P1", "Mechanical Keyboard",
        120m, 1.5, 10),
    new DigitalProduct("P2", "C# Mastery E-Book",
        30m, "https://nexus.com/ebook", 15.2),
    new PhysicalProduct("P3", "27-inch Monitor",
        350m, 6.2, 4)
};
```

### Type checks (the brittle way)

The checkout must know every product type. This is brittle.

```csharp
// ❌ Ugly and brittle without polymorphism
decimal totalShipping = 0;
foreach (var item in cart)
{
    if (item is PhysicalProduct) { ... }
    else if (item is DigitalProduct) { ... }
}
```

### Polymorphism (the right way)

No if-else. The checkout does not care which type each item is.

```csharp
// ✅ Pure polymorphism
decimal totalShipping = 0;
foreach (Product item in cart)
{
    // The runtime picks the right method for each type
    totalShipping += item.CalculateShippingCost();
}
```

### Pattern Matching: checking types with `is`

**Definition:** `is` tests an object's real type and gives you a strongly typed variable.

`is` pattern: check the type and name the variable in one step.

```csharp
// ProductInspector.cs
Product mysteryItem = GetProductFromDatabase();

if (mysteryItem is PhysicalProduct physical)
{
    // 'physical' is strongly typed in this block
    Console.WriteLine(
        $"Physical product weighs: {physical.WeightKg} kg");
}
else if (mysteryItem is DigitalProduct digital)
{
    // 'digital' is a DigitalProduct here
    Console.WriteLine(
        $"Download URL: {digital.DownloadUrl}");
}
```

### Upcasting in practice

The reference is `Product`, the object is `PhysicalProduct`. The child's override runs.

```csharp
// Upcasting: child → base (implicit)
Product item = new PhysicalProduct(
    "P1", "Mouse", 50m, 0.3, 8);

// Runs PhysicalProduct's override
decimal cost = item.CalculateShippingCost();
Console.WriteLine($"{cost:F2}"); // 10.75

// ❌ Compile error: Product has no WeightKg
// double w = item.WeightKg;
```

### Downcasting in practice

Cast back to reach `WeightKg`. The same override still runs. A wrong cast throws.

```csharp
Product item = new PhysicalProduct(
    "P1", "Mouse", 50m, 0.3, 8);

// Downcasting: base → child (explicit)
PhysicalProduct physical = (PhysicalProduct)item;

// Same object, so the same override runs
decimal cost = physical.CalculateShippingCost();
Console.WriteLine($"{cost:F2}"); // 10.75
Console.WriteLine(physical.WeightKg); // 0.3

// ❌ Throws InvalidCastException at runtime
// var digital = (DigitalProduct)item;
```

---

## Overloading vs. Overriding

| Aspect          | Overloading                  | Overriding                       |
|-----------------|------------------------------|----------------------------------|
| **Binding**     | Compile-time (Static)        | Runtime (Dynamic)                |
| **Signature**   | Same name, different params  | Same name, exact same params     |
| **Where & Key** | Same class · no keyword      | Child class · `override`         |

---

## Common Mistakes

### Mistake 1: forgetting `override`

Omit it and you **hide** the base method. The compiler warns, and polymorphic dispatch will not work!

> Note: this warning case applies to a `virtual` base method such as `GetSummary()`. If an `abstract` method is not overridden in a non-abstract child, the build fails.

### Mistake 2: changing only the return type

Changing only the return type is **NOT** valid overloading. Same name + same parameters causes a compile-time error!

> Note: in C#, a method signature includes the method name and parameter list (types, count, order), **NOT** the return type. Changing only the return type causes error `CS0111`.

---

## Self-Check

**Self-Check 1: Upcasting**
- **Question:** What is dynamic dispatch?
- **Answer:** The runtime picks the overridden method from the object's actual type on the Heap.

**Self-Check 2: Overloading vs. Overriding**
- **Question:** When does C# pick an overloaded method vs. an overridden method?
- **Answer:** Overloading is picked at **compile time** by argument types, overriding is picked at **runtime** by the object's actual type.

---

## Hands-on!

Task file: `Task_03_Week03_Inheritance_and_Polymorphism.md` — build the NexusCommerce product hierarchy.
