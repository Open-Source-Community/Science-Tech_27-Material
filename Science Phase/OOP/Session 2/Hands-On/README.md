# 📘 Session 2 — Hands-On Solution

## Overview

This hands-on exercise reinforces the Session 2 OOP concepts of **abstraction, inheritance, and interfaces**. You build a shared payment abstraction, implement it with two payment types, and use an interface to represent refund capability.

- Abstract classes and abstract methods
- Inheritance and constructor chaining with `base`
- Interfaces as behavioral contracts
- Polymorphism through a base-class variable
- Encapsulation with private setters

> **Project:** `Session2` — .NET 10 Console Application

## Project Structure

```
Hands-On/
├── Models/
│   └── PaymentMethod.cs   ← Abstract base, interface, and payment types
├── Program.cs             ← TODOs 5–7 and the demo
├── Session2.csproj        ← Project file (.NET 10)
└── Session2.slnx          ← Solution file
```

## Step-by-Step Solution

### 🔹 TODOs 1–2 — Abstract Payment Method and Refund Contract

The `PaymentMethod` base class stores the common owner information and requires every payment type to implement `Process`:

```csharp
public abstract class PaymentMethod
{
    public string Owner { get; }

    protected PaymentMethod(string owner)
    {
        Owner = owner;
    }

    public abstract bool Process(decimal amount);

    public void PrintReceipt(decimal amount, bool success)
    {
        string status = success ? "APPROVED" : "DECLINED";
        Console.WriteLine($"{Owner} - ${amount:F2} - {status}");
    }
}
```

- `abstract` prevents direct construction of the general `PaymentMethod` type.
- The `protected` constructor lets derived payment types initialize `Owner`.
- `Process` is abstract, so each concrete payment method supplies its own approval rules.
- `PrintReceipt` is shared behavior, formatting the amount to two decimal places.

The separate `IRefundable` interface defines the refund capability:

```csharp
public interface IRefundable
{
    void Refund(decimal amount);
}
```

An interface is appropriate here because not every payment method supports refunds.

### 🔹 TODO 3 — Credit Card Payment

```csharp
public class CreditCardPayment : PaymentMethod, IRefundable
{
    public decimal AvailableCredit { get; private set; }
    // ...
}
```

`CreditCardPayment` **is a** `PaymentMethod` and **can do** `IRefundable`. Its constructor passes the owner to the protected base constructor with `: base(owner)`. `Process` approves only positive amounts that do not exceed the available credit; approved payments reduce the credit. `Refund` restores the refunded amount.

### 🔹 TODO 4 — Wallet Payment

```csharp
public class WalletPayment : PaymentMethod
{
    public decimal Balance { get; private set; }
    // ...
}
```

`WalletPayment` also derives from `PaymentMethod`, but does not implement `IRefundable`. Its `Process` method approves only positive amounts covered by the balance and deducts approved payments.

### 🔹 TODO 5 — Process Payments and Refund the Card

```csharp
var card = new CreditCardPayment("Shalaby", 500m);
var wallet = new WalletPayment("Shalaby", 100m);

card.Process(150m);
wallet.Process(150m);
card.Refund(150m);
Console.WriteLine($"Card credit: ${card.AvailableCredit:F2}");
```

The card payment is approved, reducing credit from `$500.00` to `$350.00`. The wallet payment is declined because its balance is only `$100.00`. Refunding the card restores its credit to `$500.00`.

### 🔹 TODO 6 — Polymorphism and Interface Check

```csharp
PaymentMethod method = wallet;
method.Process(50m);

if (method is IRefundable)
{
    Console.WriteLine("This method supports refunds.");
}
else
{
    Console.WriteLine("This method does not support refunds.");
}
```

The variable is declared as `PaymentMethod`, but the actual object is a `WalletPayment`, so the wallet's `Process` implementation runs. The `is IRefundable` check is false because wallets do not support refunds.

### 🔹 TODO 7 — Abstract Classes Cannot Be Instantiated

Uncomment the line in `Program.cs` to see the compiler reject direct construction:

```csharp
// PaymentMethod generic = new PaymentMethod("Nobody");
```

The compiler reports **CS0144** because `PaymentMethod` is abstract. Create one of its concrete derived types instead.

## Complete Program Output

```text
Shalaby - $150.00 - APPROVED
Shalaby - $150.00 - DECLINED
Refunded $150.00 to Shalaby's card.
Card credit: $500.00
Shalaby - $50.00 - APPROVED
This method does not support refunds.
```

## How to Run

```bash
cd "Hands-On"
dotnet run
```

> Requires **.NET 10 SDK** or later.
