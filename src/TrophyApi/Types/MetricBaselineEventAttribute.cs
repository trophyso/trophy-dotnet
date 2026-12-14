using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// An event attribute value a metric baseline is for.
/// </summary>
[Serializable]
public record MetricBaselineEventAttribute : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The UUID of an active event attribute.
    /// </summary>
    [JsonPropertyName("attributeId")]
    public required string AttributeId { get; set; }

    /// <summary>
    /// The attribute value.
    /// </summary>
    [JsonPropertyName("attributeValue")]
    public required string AttributeValue { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
