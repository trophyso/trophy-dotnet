using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// The subscription's current state. Fields you leave out reset to their defaults. Times are ISO 8601; without an offset, they're in the user's timezone.
/// </summary>
[Serializable]
public record SetSubscriptionRequestItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The user's ID in your database.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId { get; set; }

    /// <summary>
    /// The subscription's key, unique per user, like your payment provider's subscription ID. 1–100 letters, numbers, hyphens or underscores.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; set; }

    /// <summary>
    /// The plan's key.
    /// </summary>
    [JsonPropertyName("plan")]
    public required string Plan { get; set; }

    [JsonPropertyName("status")]
    public required AdminSubscriptionStatus Status { get; set; }

    /// <summary>
    /// The product ID, usually from your billing provider.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Whether the subscription will renew at the end of the billing period.
    /// </summary>
    [JsonPropertyName("willRenew")]
    public bool? WillRenew { get; set; }

    /// <summary>
    /// How often the subscription renews. Defaults to the plan's. `null` makes the subscription lifetime, which can't have a `periodEndsAt`, be `trialing` or renew.
    /// </summary>
    [JsonPropertyName("interval")]
    public AdminPlanInterval? Interval { get; set; }

    /// <summary>
    /// How many intervals make one billing period. Needs an `interval`; defaults to 1.
    /// </summary>
    [JsonPropertyName("intervalCount")]
    public int? IntervalCount { get; set; }

    /// <summary>
    /// The price per billing period, with a `currency`. Defaults to the plan's price in your settings' currency, so send a `price` with any other currency.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// The currency of `price` and `amount`, as an ISO 4217 code.
    /// </summary>
    [JsonPropertyName("currency")]
    public AdminCurrency? Currency { get; set; }

    /// <summary>
    /// When the subscription started. Defaults to when the subscription was first set.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public string? StartedAt { get; set; }

    /// <summary>
    /// When the trial ends. Can't be before `startedAt`.
    /// </summary>
    [JsonPropertyName("trialEndsAt")]
    public string? TrialEndsAt { get; set; }

    /// <summary>
    /// When the current billing period ends. Can't be before `startedAt`.
    /// </summary>
    [JsonPropertyName("periodEndsAt")]
    public string? PeriodEndsAt { get; set; }

    /// <summary>
    /// When the subscription ended. Only for expired subscriptions. Defaults to when the subscription became expired.
    /// </summary>
    [JsonPropertyName("endedAt")]
    public string? EndedAt { get; set; }

    /// <summary>
    /// A payment to record with this change, like a renewal, in `currency`.
    /// </summary>
    [JsonPropertyName("amount")]
    public double? Amount { get; set; }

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
