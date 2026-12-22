using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// Changes to a plan. Fields you leave out don't change.
/// </summary>
[Serializable]
public record UpdatePlanRequestItem : IJsonOnDeserialized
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
    /// The new name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The new price, or `null` to clear the price.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// The new interval, which resets `intervalCount` to 1 unless you send one. `null` makes the usual price one-time.
    /// </summary>
    [JsonPropertyName("interval")]
    public AdminPlanInterval? Interval { get; set; }

    /// <summary>
    /// The new interval count. Needs an interval.
    /// </summary>
    [JsonPropertyName("intervalCount")]
    public int? IntervalCount { get; set; }

    /// <summary>
    /// The new worth (LTV).
    /// </summary>
    [JsonPropertyName("worth")]
    public double? Worth { get; set; }

    /// <summary>
    /// Replaces the plan's attached entitlements with these entitlement IDs. Leave out to keep existing attachments; pass `[]` to clear them.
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
