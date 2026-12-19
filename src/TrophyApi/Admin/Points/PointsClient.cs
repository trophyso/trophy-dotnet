using global::System.Text.Json;
using TrophyApi;
using TrophyApi.Admin.Points;
using TrophyApi.Core;

namespace TrophyApi.Admin;

public partial class PointsClient : IPointsClient
{
    private readonly RawClient _client;

    internal PointsClient(RawClient client)
    {
        _client = client;
        Systems = new SystemsClient(_client);
        Boosts = new BoostsClient(_client);
        Levels = new LevelsClient(_client);
        Triggers = new TrophyApi.Admin.Points.TriggersClient(_client);
    }

    public ISystemsClient Systems { get; }

    public IBoostsClient Boosts { get; }

    public ILevelsClient Levels { get; }

    public TrophyApi.Admin.Points.ITriggersClient Triggers { get; }

    private async Task<WithRawResponse<SetPointsTotalsResponse>> SetTotalsAsyncCore(
        SetPointsTotalsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new TrophyApi.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new TrophyApi.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.Admin,
                    Method = HttpMethod.Post,
                    Path = "points/totals",
                    Body = request,
                    QueryString = _queryString,
                    Headers = _headers,
                    ContentType = "application/json",
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<SetPointsTotalsResponse>(responseBody)!;
                return new WithRawResponse<SetPointsTotalsResponse>()
                {
                    Data = responseData,
                    RawResponse = new TrophyApi.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TrophyApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new TrophyApi.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new TrophyApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new TrophyApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new TrophyApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new TrophyApi.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    /// <summary>
    /// Set users' totals in points systems.
    /// </summary>
    /// <example><code>
    /// await client.Admin.Points.SetTotalsAsync(
    ///     new SetPointsTotalsRequest
    ///     {
    ///         Totals = new List&lt;SetPointsTotalsRequestTotalsItem&gt;()
    ///         {
    ///             new SetPointsTotalsRequestTotalsItem
    ///             {
    ///                 User = new AdminUpsertedUser
    ///                 {
    ///                     Id = "user-123",
    ///                     Email = "user@example.com",
    ///                     Tz = "Europe/London",
    ///                 },
    ///                 SystemId = "0040fe51-6bce-4b44-b0ad-bddc4e123534",
    ///                 Total = 1200,
    ///             },
    ///             new SetPointsTotalsRequestTotalsItem
    ///             {
    ///                 User = new AdminUpsertedUser { Id = "user-456" },
    ///                 SystemId = "0040fe51-6bce-4b44-b0ad-bddc4e123534",
    ///                 Total = 300,
    ///             },
    ///         },
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<SetPointsTotalsResponse> SetTotalsAsync(
        SetPointsTotalsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<SetPointsTotalsResponse>(
            SetTotalsAsyncCore(request, options, cancellationToken)
        );
    }
}
