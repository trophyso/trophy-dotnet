using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace TrophyApi;

[JsonConverter(typeof(AdminPlanIntervalSerializer))]
public enum AdminPlanInterval
{
    [EnumMember(Value = "day")]
    Day,

    [EnumMember(Value = "week")]
    Week,

    [EnumMember(Value = "month")]
    Month,

    [EnumMember(Value = "year")]
    Year,
}

internal class AdminPlanIntervalSerializer
    : global::System.Text.Json.Serialization.JsonConverter<AdminPlanInterval>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        AdminPlanInterval
    > _stringToEnum = new()
    {
        { "day", AdminPlanInterval.Day },
        { "week", AdminPlanInterval.Week },
        { "month", AdminPlanInterval.Month },
        { "year", AdminPlanInterval.Year },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        AdminPlanInterval,
        string
    > _enumToString = new()
    {
        { AdminPlanInterval.Day, "day" },
        { AdminPlanInterval.Week, "week" },
        { AdminPlanInterval.Month, "month" },
        { AdminPlanInterval.Year, "year" },
    };

    public override AdminPlanInterval Read(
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
        AdminPlanInterval value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override AdminPlanInterval ReadAsPropertyName(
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
        AdminPlanInterval value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
