using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// A plan: a tier users pay for, like Pro, whatever their billing period. Its price and interval are its usual price, which subscriptions default to; each subscription keeps its own. Amounts are in your settings' `currency`.
/// </summary>
[Serializable]
public record AdminPlan : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The plan's ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The plan's key.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; set; }

    /// <summary>
    /// The plan's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The plan's usual price per billing period, or its one-time price when it has no interval.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// How often the usual price renews; `null` when it's one-time.
    /// </summary>
    [JsonPropertyName("interval")]
    public AdminPlanInterval? Interval { get; set; }

    /// <summary>
    /// How many intervals make the usual price's billing period; `null` when it's one-time.
    /// </summary>
    [JsonPropertyName("intervalCount")]
    public int? IntervalCount { get; set; }

    /// <summary>
    /// What a subscriber to the plan is worth to you, like their lifetime value (LTV).
    /// </summary>
    [JsonPropertyName("worth")]
    public required double Worth { get; set; }

    /// <summary>
    /// Entitlement IDs attached to this plan.
    /// </summary>
    [JsonPropertyName("entitlementIds")]
    public IEnumerable<string> EntitlementIds { get; set; } = new List<string>();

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
