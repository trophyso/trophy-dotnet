using TrophyApi.Core;

namespace TrophyApi.Admin;

public partial class AdminClient : IAdminClient
{
    private readonly RawClient _client;

    internal AdminClient(RawClient client)
    {
        _client = client;
        Attributes = new AttributesClient(_client);
        Achievements = new AchievementsClient(_client);
        Rewards = new RewardsClient(_client);
        Metrics = new MetricsClient(_client);
        Entitlements = new EntitlementsClient(_client);
        Plans = new PlansClient(_client);
        Subscriptions = new SubscriptionsClient(_client);
        Points = new PointsClient(_client);
        Leaderboards = new LeaderboardsClient(_client);
        Streaks = new StreaksClient(_client);
        BrandKit = new BrandKitClient(_client);
        Settings = new SettingsClient(_client);
        ApplicationApiKeys = new ApplicationApiKeysClient(_client);
        Environments = new EnvironmentsClient(_client);
        Tenants = new TenantsClient(_client);
    }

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
