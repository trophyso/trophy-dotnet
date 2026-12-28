using TrophyApi;

namespace TrophyApi.Users;

public partial interface IPersonalBestsClient
{
    /// <summary>
    /// Get a user's longest streak.
    /// </summary>
    WithRawResponseTask<PersonalBestStreakResponse> StreakAsync(
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
