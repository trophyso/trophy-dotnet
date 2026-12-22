using TrophyApi;

namespace TrophyApi.Admin;

public partial interface ISubscriptionsClient
{
    /// <summary>
    /// List a user's subscriptions.
    /// </summary>
    WithRawResponseTask<IEnumerable<AdminSubscription>> ListAsync(
        SubscriptionsListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create or replace subscriptions, each matched by `userId` and `key`. Send the whole subscription each time: fields you leave out reset to their defaults.
    /// </summary>
    WithRawResponseTask<SetSubscriptionsResponse> SetAsync(
        IEnumerable<SetSubscriptionRequestItem> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete subscriptions by ID. Subscriptions from Stripe or RevenueCat are read-only, so each of their IDs is returned as an issue.
    /// </summary>
    WithRawResponseTask<DeleteSubscriptionsResponse> DeleteAsync(
        SubscriptionsDeleteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
