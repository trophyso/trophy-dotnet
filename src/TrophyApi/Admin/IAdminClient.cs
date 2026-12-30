namespace TrophyApi.Admin;

public partial interface IAdminClient
{
    public IAttributesClient Attributes { get; }
    public IAchievementsClient Achievements { get; }
    public IRewardsClient Rewards { get; }
    public IMetricsClient Metrics { get; }
    public IEntitlementsClient Entitlements { get; }
    public IPlansClient Plans { get; }
    public ISubscriptionsClient Subscriptions { get; }
    public IPointsClient Points { get; }
    public ILeaderboardsClient Leaderboards { get; }
    public IStreaksClient Streaks { get; }
    public IBrandKitClient BrandKit { get; }
    public ISettingsClient Settings { get; }
    public IApplicationApiKeysClient ApplicationApiKeys { get; }
    public IEnvironmentsClient Environments { get; }
    public ITenantsClient Tenants { get; }
}
