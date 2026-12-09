using TrophyApi;

namespace TrophyApi.Admin;

public partial interface IPlansClient
{
    /// <summary>
    /// List plans.
    /// </summary>
    WithRawResponseTask<IEnumerable<AdminPlan>> ListAsync(
        PlansListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create plans.
    /// </summary>
    WithRawResponseTask<CreatePlansResponse> CreateAsync(
        IEnumerable<CreatePlanRequestItem> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete plans by ID. Subscriptions to a deleted plan stay, with `plan` set to `null`.
    /// </summary>
    WithRawResponseTask<DeletePlansResponse> DeleteAsync(
        PlansDeleteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update plans by ID. Fields you leave out don't change.
    /// </summary>
    WithRawResponseTask<UpdatePlansResponse> UpdateAsync(
        IEnumerable<UpdatePlanRequestItem> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a plan by ID.
    /// </summary>
    WithRawResponseTask<AdminPlan> GetAsync(
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
