using Redakas.SharedKernel;

namespace Redakas.ValueObjects;

/// <summary>
/// A value object representing a phone number: a country code, the number, and an optional
/// extension. The constructor refuses a blank country code or number, so every instance is valid,
/// including those an ORM loads and System.Text.Json reads back.
/// </summary>
public class PhoneNumber : ValueObject
{
    public string CountryCode { get; }
    public string Number { get; }
    public string? Extension { get; }

    public PhoneNumber(string countryCode, string number, string? extension)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(countryCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        CountryCode = countryCode;
        Number = number;
        Extension = extension;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return CountryCode;
        yield return Number;
        yield return Extension ?? string.Empty;
    }

    public override string ToString()
    {
        return $"{CountryCode} {Number}{(string.IsNullOrEmpty(Extension) ? string.Empty : $" x{Extension}")}";
    }
}
