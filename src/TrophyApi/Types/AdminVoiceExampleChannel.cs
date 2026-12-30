using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace TrophyApi;

[JsonConverter(typeof(AdminVoiceExampleChannelSerializer))]
public enum AdminVoiceExampleChannel
{
    [EnumMember(Value = "email")]
    Email,

    [EnumMember(Value = "push")]
    Push,
}

internal class AdminVoiceExampleChannelSerializer
    : global::System.Text.Json.Serialization.JsonConverter<AdminVoiceExampleChannel>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        AdminVoiceExampleChannel
    > _stringToEnum = new()
    {
        { "email", AdminVoiceExampleChannel.Email },
        { "push", AdminVoiceExampleChannel.Push },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        AdminVoiceExampleChannel,
        string
    > _enumToString = new()
    {
        { AdminVoiceExampleChannel.Email, "email" },
        { AdminVoiceExampleChannel.Push, "push" },
    };

    public override AdminVoiceExampleChannel Read(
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
        AdminVoiceExampleChannel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override AdminVoiceExampleChannel ReadAsPropertyName(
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
        AdminVoiceExampleChannel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
