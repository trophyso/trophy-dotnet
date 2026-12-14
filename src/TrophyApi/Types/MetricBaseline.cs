using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// A user's metric baseline.
/// </summary>
[Serializable]
public record MetricBaseline : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The ID of the user in your database.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId { get; set; }

    /// <summary>
    /// The UUID of the metric.
    /// </summary>
    [JsonPropertyName("metricId")]
    public required string MetricId { get; set; }

    /// <summary>
    /// The event attribute value the baseline is for, or null for the metric's baseline.
    /// </summary>
    [JsonPropertyName("eventAttribute")]
    public MetricBaselineEventAttribute? EventAttribute { get; set; }

    /// <summary>
    /// The baseline value set.
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; set; }

    /// <summary>
    /// The user's lifetime total for this metric, or for the event attribute value, including the baseline.
    /// </summary>
    [JsonPropertyName("total")]
    public required double Total { get; set; }

    /// <summary>
    /// IDs of achievements completed by setting this baseline.
    /// </summary>
    [JsonPropertyName("completedAchievementIds")]
    public IEnumerable<string> CompletedAchievementIds { get; set; } = new List<string>();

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
