using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

[Serializable]
public record UserAchievementWithStatsResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The date and time the achievement was completed, in ISO 8601 format. Null if the achievement has not been completed.
    /// </summary>
    [JsonPropertyName("achievedAt")]
    public DateTime? AchievedAt { get; set; }

    /// <summary>
    /// The user's current total for the metric, counting only events that match `eventAttributes` (only applicable if trigger = 'metric')
    /// </summary>
    [JsonPropertyName("currentMetricValue")]
    public double? CurrentMetricValue { get; set; }

    /// <summary>
    /// The number of users who have completed this achievement.
    /// </summary>
    [JsonPropertyName("completions")]
    public required int Completions { get; set; }

    /// <summary>
    /// The percentage of all users who have completed this achievement.
    /// </summary>
    [JsonPropertyName("rarity")]
    public required double Rarity { get; set; }

    /// <summary>
    /// The unique ID of the achievement.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The name of this achievement.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The trigger of the achievement.
    /// </summary>
    [JsonPropertyName("trigger")]
    public required AchievementResponseTrigger Trigger { get; set; }

    /// <summary>
    /// The description of this achievement.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The URL of the badge image for the achievement, if one has been uploaded.
    /// </summary>
    [JsonPropertyName("badgeUrl")]
    public string? BadgeUrl { get; set; }

    /// <summary>
    /// The key used to reference this achievement in the API (only applicable if trigger = 'api')
    /// </summary>
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    /// <summary>
    /// The length of the streak required to complete the achievement (only applicable if trigger = 'streak')
    /// </summary>
    [JsonPropertyName("streakLength")]
    public int? StreakLength { get; set; }

    /// <summary>
    /// The number of years after sign-up required to complete the achievement (only applicable if trigger = 'anniversary')
    /// </summary>
    [JsonPropertyName("anniversaryYears")]
    public int? AnniversaryYears { get; set; }

    /// <summary>
    /// The IDs of the prerequisite achievements that must be completed to earn this achievement (only applicable if trigger = 'achievement')
    /// </summary>
    [JsonPropertyName("achievementIds")]
    public IEnumerable<string>? AchievementIds { get; set; }

    /// <summary>
    /// The ID of the metric associated with this achievement (only applicable if trigger = 'metric')
    /// </summary>
    [JsonPropertyName("metricId")]
    public string? MetricId { get; set; }

    /// <summary>
    /// The value of the metric required to complete the achievement (only applicable if trigger = 'metric')
    /// </summary>
    [JsonPropertyName("metricValue")]
    public double? MetricValue { get; set; }

    /// <summary>
    /// The name of the metric associated with this achievement (only applicable if trigger = 'metric')
    /// </summary>
    [JsonPropertyName("metricName")]
    public string? MetricName { get; set; }

    /// <summary>
    /// User attribute filters that must be met for this achievement to be completed.
    /// </summary>
    [JsonPropertyName("userAttributes")]
    public IEnumerable<AchievementResponseUserAttributesItem> UserAttributes { get; set; } =
        new List<AchievementResponseUserAttributesItem>();

    /// <summary>
    /// Deprecated. Event attribute filter that must be met for this achievement to be completed. Only present if the achievement has an event filter configured.
    /// </summary>
    [JsonPropertyName("eventAttribute")]
    public AchievementResponseEventAttribute? EventAttribute { get; set; }

    /// <summary>
    /// Event attribute filters that must be met for this achievement to be completed. Omitted for non-metric achievements.
    /// </summary>
    [JsonPropertyName("eventAttributes")]
    public IEnumerable<AchievementResponseEventAttributesItem>? EventAttributes { get; set; }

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
