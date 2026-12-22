using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// A user's subscription to one of your plans.
/// </summary>
[Serializable]
public record AdminSubscription : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The subscription's ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The user's ID in your database.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId { get; set; }

    /// <summary>
    /// The subscription's key, unique per user and source. A Stripe subscription's is its ID, and a Stripe one-time purchase's is its Checkout Session ID. A RevenueCat subscription's or one-time purchase's is its ID.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; set; }

    /// <summary>
    /// Where the subscription comes from. Only `api` subscriptions can be written and deleted through the Admin API; those from Stripe or RevenueCat are read-only.
    /// </summary>
    [JsonPropertyName("source")]
    public required AdminSubscriptionSource Source { get; set; }

    /// <summary>
    /// The plan's key, or `null` if the plan was deleted, or the subscription's product grants no plan.
    /// </summary>
    [JsonPropertyName("plan")]
    public string? Plan { get; set; }

    /// <summary>
    /// The product ID, usually from your billing provider.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    [JsonPropertyName("status")]
    public required AdminSubscriptionStatus Status { get; set; }

    /// <summary>
    /// Whether the subscription will renew at the end of the billing period.
    /// </summary>
    [JsonPropertyName("willRenew")]
    public required bool WillRenew { get; set; }

    /// <summary>
    /// How often the subscription renews; `null` for lifetime.
    /// </summary>
    [JsonPropertyName("interval")]
    public AdminPlanInterval? Interval { get; set; }

    /// <summary>
    /// How many intervals make one billing period; `null` for lifetime.
    /// </summary>
    [JsonPropertyName("intervalCount")]
    public int? IntervalCount { get; set; }

    /// <summary>
    /// The price per billing period, in `currency`.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// The currency of `price`, as an ISO 4217 code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// When the subscription started.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required DateTime StartedAt { get; set; }

    /// <summary>
    /// When the trial ends.
    /// </summary>
    [JsonPropertyName("trialEndsAt")]
    public DateTime? TrialEndsAt { get; set; }

    /// <summary>
    /// When the current billing period ends.
    /// </summary>
    [JsonPropertyName("periodEndsAt")]
    public DateTime? PeriodEndsAt { get; set; }

    /// <summary>
    /// When the subscription ended. Only set for expired subscriptions.
    /// </summary>
    [JsonPropertyName("endedAt")]
    public DateTime? EndedAt { get; set; }

    /// <summary>
    /// When the subscription was created.
    /// </summary>
    [JsonPropertyName("created")]
    public required DateTime Created { get; set; }

    /// <summary>
    /// When the subscription was last changed.
    /// </summary>
    [JsonPropertyName("updated")]
    public required DateTime Updated { get; set; }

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
