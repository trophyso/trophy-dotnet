using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// A plan to create. Amounts are in your settings' `currency`.
/// </summary>
[Serializable]
public record CreatePlanRequestItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// A unique key for the plan, used when setting subscriptions. 1–100 letters, numbers, hyphens or underscores, except `plural` and `singular`. Can't be changed.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; set; }

    /// <summary>
    /// The plan name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The plan's usual price per billing period, or its one-time price when it has no interval.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// How often the usual price renews. Leave out, or set to `null`, when it's one-time.
    /// </summary>
    [JsonPropertyName("interval")]
    public AdminPlanInterval? Interval { get; set; }

    /// <summary>
    /// How many intervals make the usual price's billing period, like 3 with `interval: month` for a quarterly price. Defaults to 1. Needs an `interval`.
    /// </summary>
    [JsonPropertyName("intervalCount")]
    public int? IntervalCount { get; set; }

    /// <summary>
    /// What a subscriber to the plan is worth to you, like their lifetime value (LTV).
    /// </summary>
    [JsonPropertyName("worth")]
    public required double Worth { get; set; }

    /// <summary>
    /// Optional list of entitlement IDs to attach to this plan.
    /// </summary>
    [JsonPropertyName("entitlementIds")]
    public IEnumerable<string>? EntitlementIds { get; set; }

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
