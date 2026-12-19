using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi.Admin;

[Serializable]
public record SetPointsTotalsRequest
{
    /// <summary>
    /// Totals to set. Maximum 100 per request.
    /// </summary>
    [JsonPropertyName("totals")]
    public IEnumerable<SetPointsTotalsRequestTotalsItem> Totals { get; set; } =
        new List<SetPointsTotalsRequestTotalsItem>();

    /// <summary>
    /// Send points webhooks for the changes. Defaults to false.
    /// </summary>
    [JsonPropertyName("notify")]
    public bool? Notify { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
