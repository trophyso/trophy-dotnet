using TrophyApi;

namespace TrophyApi.Admin;

public partial interface ISettingsClient
{
    /// <summary>
    /// Get branding, experimentation, aggregation and currency settings.
    /// </summary>
    WithRawResponseTask<AdminSettings> GetAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update branding, experimentation, aggregation and currency settings.
    /// </summary>
    WithRawResponseTask<AdminSettings> UpdateAsync(
        UpdateAdminSettingsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
