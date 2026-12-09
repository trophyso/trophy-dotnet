using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

[Serializable]
public record CompleteObjectiveRequest
{
    /// <summary>
    /// When the user completed the objective, in ISO 8601.
    /// </summary>
    [JsonPropertyName("completedAt")]
    public string? CompletedAt { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
