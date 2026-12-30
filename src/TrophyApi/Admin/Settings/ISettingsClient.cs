using TrophyApi;

namespace TrophyApi.Admin;

public partial interface ISettingsClient
{
    /// <summary>
    /// Get experimentation, aggregation and currency settings.
    /// </summary>
    WithRawResponseTask<AdminSettings> GetAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update experimentation, aggregation and currency settings.
    /// </summary>
    WithRawResponseTask<AdminSettings> UpdateAsync(
        UpdateAdminSettingsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
