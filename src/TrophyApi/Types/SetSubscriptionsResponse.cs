using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// Response containing the subscriptions written and any per-item issues.
/// </summary>
[Serializable]
public record SetSubscriptionsResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Array of subscriptions created or replaced, in the request's order.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<AdminSubscription> Subscriptions { get; set; } =
        new List<AdminSubscription>();

    /// <summary>
    /// Array of issues for subscriptions that couldn't be saved, by index.
    /// </summary>
    [JsonPropertyName("issues")]
    public IEnumerable<AdminIssue> Issues { get; set; } = new List<AdminIssue>();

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
