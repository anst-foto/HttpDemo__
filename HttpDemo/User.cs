using System.Text.Json.Serialization;

namespace HttpDemo;

// Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
public record Address(
    [property: JsonPropertyName("street")] string Street,
    [property: JsonPropertyName("suite")] string Suite,
    [property: JsonPropertyName("city")] string City,
    [property: JsonPropertyName("zipcode")] string Zipcode,
    [property: JsonPropertyName("geo")] Geo Geo
);

public record Company(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("catchPhrase")] string CatchPhrase,
    [property: JsonPropertyName("bs")] string Bs
);

public record Geo(
    [property: JsonPropertyName("lat")] string Lat,
    [property: JsonPropertyName("lng")] string Lng
);

public record User(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("username")] string Username,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("address")] Address Address,
    [property: JsonPropertyName("phone")] string Phone,
    [property: JsonPropertyName("website")] string Website,
    [property: JsonPropertyName("company")] Company Company
);

