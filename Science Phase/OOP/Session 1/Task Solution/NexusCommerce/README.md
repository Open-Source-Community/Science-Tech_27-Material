# NexusCommerce: OOP & Encapsulation

## Context & Overview

Welcome to the NexusCommerce development team! Build the foundation of the enterprise store: the models for the items we sell and the customers who buy them.

Last quarter, a production incident traced back to a product with a negative price and another with `null` as its name. Nothing in the code prevented anyone from creating them. Build entities that cannot be put into an invalid state, whether at creation or afterwards, by any caller.

### Setup

Download and unzip the starting code. If your .NET version is older than 10, open the `.csproj` file and change `net10.0` to `net9.0` or `net8.0` to match your installed version. Use the supplied `Program.cs` for testing; its output is formatted to match the expected output below.

### Learning Objectives

1. Class (blueprint) vs. object (instance in memory).
2. Instance vs. `static` state.
3. Fields, properties, and methods as state and behavior.
4. Reference-type semantics: two variables, one object.
5. Encapsulation: who is allowed to change what, and how.
6. Invariants: rules that must hold for the entire lifetime of an object.
7. Domain methods that express business intent instead of raw property assignment.

## Business Requirements

### Product

A product has an **ID**, a **name**, a **price**, and a **stock quantity**.

#### Business Rules

- Every product gets a unique ID in the format `PROD-001`, `PROD-002`, and so on. Callers never choose or change it.
- A product must have a real name.
- A product can be free, but it can never have a negative price. This must remain true even if someone changes the price after creation.
- Stock can never be negative. Callers must not be able to set stock directly. It changes only through business operations: receiving stock (`AddStock`) and selling stock (`DeductStock`).
- Receiving zero or negative units makes no sense, and neither does selling more than you have. These are different kinds of mistake and must use different exception types.
- The class itself (not any single instance) must track how many products have been successfully created and offer a way to reset that tracking for testing.

#### Public Contract

The supplied `Program.cs` depends on these exact names:

| Member | Notes |
| --- | --- |
| `Product(string name, decimal price, int initialStock)` | The only way to create a product |
| `Id`, `Name`, `Price`, `StockQuantity` | Readable by everyone |
| `AddStock(int)`, `DeductStock(int)` | Inventory operations |
| `DisplayDetails()` | Console summary matching the expected output |
| `Product.TotalProductsCreated` | Readable by everyone, settable by no one outside the class |
| `Product.ResetCatalogStats()` | Resets both the counter and the ID sequence |

### Customer

A customer has an **ID** (`CUST-001`, `CUST-002`, ...), a **full name**, an **email**, and a **VIP status**.

#### Business Rules

- Name is required.
- An email must at least look like an email.
- Customers start as non-VIP. VIP status is granted through a business operation, never by direct assignment.
- Like `Product`, the class tracks how many customers have been successfully registered.

#### Public Contract

Implement `Customer(string fullName, string email)`, `Id`, `FullName`, `Email`, `IsVip`, `PromoteToVip()`, `DisplayDetails()`, and `Customer.TotalCustomersCreated`.

### Construction

Neither class may have a parameterless constructor. An object must be valid from the moment it exists.

> **A failed creation must leave no trace.** If someone tries to create an invalid product, the ID sequence and static counters must be exactly as they were before the attempt. The next valid product should receive the very next ID, with no gaps.

### Program.cs

The supplied `Program.cs` demonstrates:

1. Creating products and a customer, and displaying them.
2. Reading static counters through the class name.
3. Reference-type behavior: two variables pointing to the same product.
4. Inventory operations.
5. Invariant defenses: blocked operations caught and reported, plus a check that a failed creation did not change the counters.

## Think Before You Code

Answer these in comments or notes before you start. They are the heart of the exercise.

1. Where should validation live so that it protects both the constructor and later changes to `Price`? What happens if you validate only in the constructor?
2. Look closely at the expected error messages for the negative price and the empty name, in particular the `(Parameter 'value')` suffix. What does that tell you about where the exception was thrown from?
3. In what order must you validate, assign the ID, and update counters so that failure leaves no trace? What breaks if you swap two of those steps?
4. Why is `ArgumentException` right for a bad price but `InvalidOperationException` right for over-deducting stock? What is the difference between a bad *argument* and a bad *state*?
5. After `var copy = laptop;`, how many `Product` objects exist in memory? What does `Product.TotalProductsCreated` say, and why?
6. Which members need `static`, and which must not have it? What goes wrong if ID-generation state is per-instance?

## Verification Checkpoint & Acceptance Criteria

Run:

```bash
dotnet run
```

The output should match exactly:

```text
===============================================
   NEXUSCOMMERCE - WEEKS 1-2: OOP & ENCAPSULATION
===============================================

--- Registered Catalog Products ---
[Product #PROD-001] Developer Workstation Laptop - $1899.99 | In Stock: 12
[Product #PROD-002] Mechanical Tactile Keyboard - $129.50 | In Stock: 45

--- Registered Customer ---
[Customer #CUST-001] Amr Mostafa <amr.mostafa@example.com> | VIP: False

--- System Telemetry (Static State) ---
Total Products in Catalog: 2
Total Registered Customers: 1

--- Reference Type Demonstration ---
Original Laptop Price after Reference Mutation: $1799.99 (Matches copy!)

--- Inventory Operations ---
After Adding 5 Units: Stock = 17
After Deducting 3 Units: Stock = 14

--- Testing Invariant Defenses ---
Attempting to deduct 20 units (exceeds stock)...
[BLOCKED AS EXPECTED]: Insufficient stock for 'Developer Workstation Laptop'. Available: 14, Requested: 20
Attempting to set negative price...
[BLOCKED AS EXPECTED]: Price cannot be negative. (Parameter 'value')
Attempting to create invalid product (empty name)...
[BLOCKED AS EXPECTED]: Product name cannot be empty. (Parameter 'value')
Total Products after failed creation: 2
```

### Acceptance Checklist

- [ ] Outside code cannot assign `Id`, `StockQuantity`, `IsVip`, or either static counter. Try it and confirm the compiler refuses.
- [ ] Static counters are read via the class name, never through an instance.
- [ ] A failed construction leaves counters and the ID sequence untouched. Prove it with a test beyond the supplied one.
- [ ] No parameterless constructors exist.
- [ ] Invalid name, price, full name, or email throws `ArgumentException`.
- [ ] Over-deducting throws `InvalidOperationException`.
- [ ] A price changed to a negative value after creation is also rejected.
- [ ] Output matches the checkpoint exactly.

### Stretch (Optional)

- What happens if `AddStock(int.MaxValue)` is called on a product that already has stock? Decide whether this is an invariant violation and handle it.
- Should `PromoteToVip()` on an already-VIP customer be an error, or a harmless no-op? Defend your choice.
