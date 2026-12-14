using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi;
using TrophyApi.Core;

namespace TrophyApi.Admin;

[Serializable]
public record SetMetricBaselinesRequestBaselinesItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The user to set the baseline for.
    /// </summary>
    [JsonPropertyName("user")]
    public required AdminUpsertedUser User { get; set; }

    /// <summary>
    /// The UUID of the metric.
    /// </summary>
    [JsonPropertyName("metricId")]
    public required string MetricId { get; set; }

    /// <summary>
    /// An event attribute value. The baseline is then the user's pre-Trophy total for events with that value, and counts toward achievements filtered on it. Without it, the baseline is the user's total for the metric. Set both to count toward both.
    /// </summary>
    [JsonPropertyName("eventAttribute")]
    public MetricBaselineEventAttribute? EventAttribute { get; set; }

    /// <summary>
    /// The user's pre-Trophy total for this metric, or for the event attribute value. Replaces any existing baseline for the same metric and event attribute value.
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; set; }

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
