using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

[Serializable]
public record UsersLeaderboardRequest
{
    /// <summary>
    /// Specific run date in YYYY-MM-DD format. If not provided, returns the user's current run, in their timezone, or the last run once the leaderboard has ended.
    /// </summary>
    [JsonIgnore]
    public string? Run { get; set; }

    /// <summary>
    /// The number of days to return in the leaderboard history for the user.
    /// </summary>
    [JsonIgnore]
    public int? NumEvents { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
