using TrophyApi;
using TrophyApi.Admin.Points;

namespace TrophyApi.Admin;

public partial interface IPointsClient
{
    public ISystemsClient Systems { get; }
    public IBoostsClient Boosts { get; }
    public ILevelsClient Levels { get; }
    public TrophyApi.Admin.Points.ITriggersClient Triggers { get; }

    /// <summary>
    /// Set users' totals in points systems.
    /// </summary>
    WithRawResponseTask<SetPointsTotalsResponse> SetTotalsAsync(
        SetPointsTotalsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
