using System.Text.Json;

namespace Redakas.ValueObjects.Tests;

public class EmailAddressJson
{
    [Fact]
    public void RoundTripsAsOneStringThatKeepsItsCase()
    {
        var json = JsonSerializer.Serialize(EmailAddress.From("Ada.Lovelace@example.com"));

        json.ShouldBe("\"Ada.Lovelace@example.com\"");
        JsonSerializer
            .Deserialize<EmailAddress>(json)!
            .Address.ShouldBe("Ada.Lovelace@example.com");
    }

    [Fact]
    public void RefusesAnInvalidAddress()
    {
        Should.Throw<JsonException>(() =>
            JsonSerializer.Deserialize<EmailAddress>("\"not-an-email\"")
        );
    }
}
