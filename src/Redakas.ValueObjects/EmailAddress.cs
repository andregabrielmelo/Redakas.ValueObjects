using System.Text.RegularExpressions;
using Redakas.SharedKernel;

namespace Redakas.ValueObjects;

/// <summary>
/// A value object representing an email address.
/// </summary>
/// <remarks>
/// See more details about <see href="https://www.w3.org/Protocols/rfc822/#z8">email address specification</see>
/// </remarks>
public partial class EmailAddress : ValueObject
{
    public string Value { get; }

    public EmailAddress(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        // Kept lower-cased, so Ada@Example.com and ada@example.com are the same address (and a
        // unique index treats them so), whatever the user typed.
        var normalized = value.Trim().ToLowerInvariant();
        if (!EmailRegex.IsMatch(normalized))
        {
            throw new ArgumentException("Invalid email format", nameof(value));
        }

        Value = normalized;
    }

    public override string ToString()
    {
        return Value;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailValidationRegex();

    private static readonly Regex EmailRegex = EmailValidationRegex();
}
