using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi.Admin;

[Serializable]
public record SetMetricBaselinesRequest
{
    /// <summary>
    /// Baselines to set. Maximum 100 per request.
    /// </summary>
    [JsonPropertyName("baselines")]
    public IEnumerable<SetMetricBaselinesRequestBaselinesItem> Baselines { get; set; } =
        new List<SetMetricBaselinesRequestBaselinesItem>();

    /// <summary>
    /// Send achievement emails, push notifications, and webhooks for any achievements completed. Defaults to false.
    /// </summary>
    [JsonPropertyName("notify")]
    public bool? Notify { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
