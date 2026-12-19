using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi;
using TrophyApi.Core;

namespace TrophyApi.Admin;

[Serializable]
public record SetPointsTotalsRequestTotalsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The user to set the total for.
    /// </summary>
    [JsonPropertyName("user")]
    public required AdminUpsertedUser User { get; set; }

    /// <summary>
    /// The UUID of the points system.
    /// </summary>
    [JsonPropertyName("systemId")]
    public required string SystemId { get; set; }

    /// <summary>
    /// The user's total in the points system. Replaces their current total.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; set; }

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
