using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace TrophyApi;

[JsonConverter(typeof(AdminSubscriptionStatusSerializer))]
public enum AdminSubscriptionStatus
{
    [EnumMember(Value = "trialing")]
    Trialing,

    [EnumMember(Value = "active")]
    Active,

    [EnumMember(Value = "past_due")]
    PastDue,

    [EnumMember(Value = "paused")]
    Paused,

    [EnumMember(Value = "expired")]
    Expired,
}

internal class AdminSubscriptionStatusSerializer
    : global::System.Text.Json.Serialization.JsonConverter<AdminSubscriptionStatus>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        AdminSubscriptionStatus
    > _stringToEnum = new()
    {
        { "trialing", AdminSubscriptionStatus.Trialing },
        { "active", AdminSubscriptionStatus.Active },
        { "past_due", AdminSubscriptionStatus.PastDue },
        { "paused", AdminSubscriptionStatus.Paused },
        { "expired", AdminSubscriptionStatus.Expired },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        AdminSubscriptionStatus,
        string
    > _enumToString = new()
    {
        { AdminSubscriptionStatus.Trialing, "trialing" },
        { AdminSubscriptionStatus.Active, "active" },
        { AdminSubscriptionStatus.PastDue, "past_due" },
        { AdminSubscriptionStatus.Paused, "paused" },
        { AdminSubscriptionStatus.Expired, "expired" },
    };

    public override AdminSubscriptionStatus Read(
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
        AdminSubscriptionStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override AdminSubscriptionStatus ReadAsPropertyName(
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
        AdminSubscriptionStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
