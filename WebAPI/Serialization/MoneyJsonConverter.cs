using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Order.Domain.ValueObjects.Money;

namespace WebAPI.Serialization;

public class MoneyJsonConverter : JsonConverter<Money>
{
    private static readonly string AmountProp = (
        typeof(Money)
            .GetProperty(nameof(Money.Amount))!
            .GetCustomAttribute<JsonPropertyNameAttribute>()
            ?.Name ?? nameof(Money.Amount)
    ).ToLower();

    private static readonly string CurrencyProp = (
        typeof(Money)
            .GetProperty(nameof(Money.Currency))!
            .GetCustomAttribute<JsonPropertyNameAttribute>()
            ?.Name ?? nameof(Money.Currency)
    ).ToLower();

    public override Money Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var doc = JsonDocument.ParseValue(ref reader);

        var amount = doc.RootElement.GetProperty(AmountProp).GetDecimal();
        var currency =
            doc.RootElement.GetProperty(CurrencyProp).GetString() ?? throw new JsonException(
                "Currency is required"
            );

        return Money.Create(amount, currency);
    }

    public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber(AmountProp, value.Amount);
        writer.WriteString(CurrencyProp, value.Currency);
        writer.WriteEndObject();
    }
}
