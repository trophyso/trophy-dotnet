using TrophyApi;

namespace TrophyApi.Admin;

public partial interface IEntitlementsClient
{
    /// <summary>
    /// List entitlements.
    /// </summary>
    WithRawResponseTask<IEnumerable<AdminEntitlement>> ListAsync(
        EntitlementsListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create entitlements.
    /// </summary>
    WithRawResponseTask<CreateEntitlementsResponse> CreateAsync(
        IEnumerable<CreateEntitlementRequestItem> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete entitlements by ID. Deleted entitlements are removed from any plans they were attached to.
    /// </summary>
    WithRawResponseTask<DeleteEntitlementsResponse> DeleteAsync(
        EntitlementsDeleteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update entitlements by ID. Fields you leave out don't change.
    /// </summary>
    WithRawResponseTask<UpdateEntitlementsResponse> UpdateAsync(
        IEnumerable<UpdateEntitlementRequestItem> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get an entitlement by ID.
    /// </summary>
    WithRawResponseTask<AdminEntitlement> GetAsync(
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
