using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace TrophyApi;

[JsonConverter(typeof(AdminSubscriptionSourceSerializer))]
public enum AdminSubscriptionSource
{
    [EnumMember(Value = "api")]
    Api,

    [EnumMember(Value = "stripe")]
    Stripe,

    [EnumMember(Value = "revenuecat")]
    Revenuecat,
}

internal class AdminSubscriptionSourceSerializer
    : global::System.Text.Json.Serialization.JsonConverter<AdminSubscriptionSource>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        AdminSubscriptionSource
    > _stringToEnum = new()
    {
        { "api", AdminSubscriptionSource.Api },
        { "stripe", AdminSubscriptionSource.Stripe },
        { "revenuecat", AdminSubscriptionSource.Revenuecat },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        AdminSubscriptionSource,
        string
    > _enumToString = new()
    {
        { AdminSubscriptionSource.Api, "api" },
        { AdminSubscriptionSource.Stripe, "stripe" },
        { AdminSubscriptionSource.Revenuecat, "revenuecat" },
    };

    public override AdminSubscriptionSource Read(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception("The JSON value could not be read as a string.");
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void Write(
        global::System.Text.Json.Utf8JsonWriter writer,
        AdminSubscriptionSource value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override AdminSubscriptionSource ReadAsPropertyName(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception(
                "The JSON property name could not be read as a string."
            );
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void WriteAsPropertyName(
        global::System.Text.Json.Utf8JsonWriter writer,
        AdminSubscriptionSource value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
