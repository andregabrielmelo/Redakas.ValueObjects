# Redakas.ValueObjects

Value objects for money and measurements, after Fowler's
[Money](https://martinfowler.com/eaaCatalog/money.html),
[Quantity](https://martinfowler.com/eaaDev/quantity.html) and
[Value Object](https://martinfowler.com/bliki/ValueObject.html). Each derives from
`Redakas.SharedKernel`'s `ValueObject` (equality and ordering by components), and the ones built
from outside input return a `Redakas.Results` result. Needs .NET 11 (C# 15 unions).

## `Money`

An amount in a `Currency` (Redakas.Enumerations).

- **Exact to the currency.** An amount never has more decimals than the currency's ISO 4217 minor
  units. One that needs fractions of a minor unit (a unit price more precise than the currency, an
  exchange rate) gets a type of its own, never a looser `Money`.
- **From outside, never negative.** `Money.Create(amount, currency)` returns
  `Result<Money>`: `Invalid` for a negative amount or one with too many decimals, which is
  rejected, not rounded. Zero is allowed.
- **Computed amounts round as receipts do.** `Times(factor)`, `PerUnit(total, quantity, currency)`
  and `Rounded(amount, currency)` round to the minor units, halves away from zero.
- **Arithmetic can go below zero.** `Subtract` and `Negate` give differences, such as how far a
  total is over a budget.
- **One currency at a time.** `Add`, `Subtract`, `CompareTo` and `<`/`>` throw
  `InvalidOperationException` for different currencies: a programming error, not input.
  Converting is an `ExchangeRate`'s job.
- **Equality includes the currency:** `BRL 1.00` isn't `USD 1.00`.
- **Splitting keeps every minor unit.** `Allocate(3, 7)` splits by ratios: each part rounds toward
  zero and the rest goes one minor unit at a time to the first parts (10.00 by 1:1:1 is 3.34, 3.33
  and 3.33).
- `ToString()` (`BRL 12.48`) is for logs and tests. Formatting for people belongs to the reader's
  locale.

## `Quantity`

An amount in a `MeasurementUnit`: more than zero, at most 3 decimals, and whole for pieces and packs.
`Quantity.Create(value, unit)` returns `Result<Quantity>`. `ConvertTo(unit)` and `Times(factor)`
return a result too, since their outcome can break those rules; `Add` gives the sum in the finer
unit (1 kg and 500 g is 1500 g). Units that don't convert (pieces and kilograms) are never added or
compared: that throws. Equality is by value and unit (1 kg isn't 1000 g), while `CompareTo` says
they're the same amount.

## `ExchangeRate`

How many units of `To` one unit of `From` buys, as precise as the quote (5.4321). `Create(from, to,
rate)` returns a result; `Convert(money)` rounds to the target currency.

## `EmailAddress`

A mailbox's address, `LocalPart` and `Domain`, with `Address` for the whole.

- **Two ways in.** `EmailAddress.Create(input)` takes outside input, trims it and returns
  `Result<EmailAddress>`; `EmailAddress.From(address)` is for an address already known to be valid
  (a stored one) and throws `ArgumentException` otherwise.
- **The everyday part of [RFC 5321](https://www.rfc-editor.org/rfc/rfc5321#section-4.1.2)'s
  syntax:** a dotted local part of at most 64 characters, a domain name of at least two labels, and
  at most 254 characters in all. Quoted local parts, comments, address literals and non-ASCII
  characters are refused; an internationalized domain works in its `xn--` form.
- **The local part stays as typed,** since only the receiving host may interpret it; the domain is
  lower-cased. Equality ignores case in both, so compare values, not `Address`es. No `+tag` or dot
  is ever removed.
- **In JSON it's one string,** read back through the same rules. With EF Core, store it with
  `HasConversion(email => email.Address, address => EmailAddress.From(address))` and
  `HasMaxLength(EmailAddress.MaxLength)`. A unique index compares case, so index the
  lower-cased address, or a normalized copy of it.

## `PhoneNumber`

A country code, a number and an optional extension. Its constructor throws `ArgumentException` for
a blank country code or number, so every instance is valid.

## Storing them with EF Core

Map `Money` and `Quantity` as complex types, and store `Currency` and `MeasurementUnit` by name with
a value converter. Name every property of the complex type, the smart enum included: EF otherwise
takes the class-typed `Currency`/`Unit` for a navigation and can't call the constructor.

```csharp
protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
{
    configurationBuilder.Properties<Currency>().HaveConversion<CurrencyConverter>();
    configurationBuilder.Properties<MeasurementUnit>().HaveConversion<MeasurementUnitConverter>();
}

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<OrderLine>(line =>
    {
        line.Ignore(l => l.LineTotal);
        line.ComplexProperty(l => l.Quantity, quantity =>
        {
            quantity.Property(q => q.Value).HasPrecision(12, 3);
            quantity.Property(q => q.Unit);
        });
        line.ComplexProperty(l => l.UnitPrice, price =>
        {
            price.Property(m => m.Amount).HasPrecision(12, 2);
            price.Property(m => m.Currency);
        });
    });
}

private sealed class CurrencyConverter()
    : ValueConverter<Currency, string>(
        currency => currency.Name,
        name => Currency.FromName(name, false)
    );

private sealed class MeasurementUnitConverter()
    : ValueConverter<MeasurementUnit, string>(
        unit => unit.Name,
        name => MeasurementUnit.FromName(name, false)
    );
```

## Versioning

`Create` returns a `Redakas.Results` union, so a major version of Redakas.Results is a major
version of this package too.

Copied from Cartly at `24db868` (`Core/ValueObjects`), with Ardalis.GuardClauses replaced by the
BCL's `ArgumentException` helpers.
