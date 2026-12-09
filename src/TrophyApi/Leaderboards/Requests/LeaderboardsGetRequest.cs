using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

[Serializable]
public record LeaderboardsGetRequest
{
    /// <summary>
    /// Number of rankings to skip for pagination.
    /// </summary>
    [JsonIgnore]
    public int? Offset { get; set; }

    /// <summary>
    /// Maximum number of rankings to return. Cannot be greater than the size of the leaderboard.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <summary>
    /// Specific run date in YYYY-MM-DD format, on or before today in any timezone. If not provided, returns the current run, in the timezone of the user given by userId, or in UTC without one, or the last run once the leaderboard has ended.
    /// </summary>
    [JsonIgnore]
    public string? Run { get; set; }

    /// <summary>
    /// When provided, offset is relative to this user's position on the leaderboard. If the user is not found in the leaderboard, returns empty rankings array.
    /// </summary>
    [JsonIgnore]
    public string? UserId { get; set; }

    /// <summary>
    /// Attribute key and value to filter the rankings by, separated by a colon. For example, `city:London`. This parameter is required, and only valid for leaderboards with a breakdown attribute.
    /// </summary>
    [JsonIgnore]
    public string? UserAttributes { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
