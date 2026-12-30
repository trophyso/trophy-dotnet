using TrophyApi;

namespace TrophyApi.Admin;

public partial interface IBrandKitClient
{
    /// <summary>
    /// Get the brand kit.
    /// </summary>
    WithRawResponseTask<AdminBrandKit> GetAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update the brand kit.
    /// </summary>
    WithRawResponseTask<AdminBrandKit> UpdateAsync(
        UpdateAdminBrandKitRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
