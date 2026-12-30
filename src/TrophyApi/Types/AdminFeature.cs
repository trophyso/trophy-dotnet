using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// A part of the app people use, with the metrics that track it.
/// </summary>
[Serializable]
public record AdminFeature : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// A unique key for the feature. A different key is a different feature.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; set; }

    /// <summary>
    /// The feature's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// What the feature is and what users do in it.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// IDs of the feature's metrics. A metric can be in one feature.
    /// </summary>
    [JsonPropertyName("metricIds")]
    public IEnumerable<string> MetricIds { get; set; } = new List<string>();

    /// <summary>
    /// ID of the metric that means the user used the feature, or `null` without metrics.
    /// </summary>
    [JsonPropertyName("primaryMetricId")]
    public string? PrimaryMetricId { get; set; }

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
