using global::System.Text.Json.Serialization;
using TrophyApi;
using TrophyApi.Core;

namespace TrophyApi.Admin;

[Serializable]
public record UpdateAdminBrandKitRequest
{
    /// <summary>
    /// The name of the app or platform. Send an empty string to clear it.
    /// </summary>
    [JsonPropertyName("appName")]
    public string? AppName { get; set; }

    /// <summary>
    /// The URL of the app's website. Send an empty string to clear it.
    /// </summary>
    [JsonPropertyName("websiteUrl")]
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// The app's App Store URL, or `null` to clear it.
    /// </summary>
    [JsonPropertyName("appStoreUrl")]
    public string? AppStoreUrl { get; set; }

    /// <summary>
    /// The app's Play Store URL, or `null` to clear it.
    /// </summary>
    [JsonPropertyName("playStoreUrl")]
    public string? PlayStoreUrl { get; set; }

    /// <summary>
    /// What the app is and who uses it, or `null` to clear it.
    /// </summary>
    [JsonPropertyName("appDescription")]
    public string? AppDescription { get; set; }

    /// <summary>
    /// Company logo, or `null` to clear it.
    /// </summary>
    [JsonPropertyName("logo")]
    public UpdateAdminBrandKitRequestLogo? Logo { get; set; }

    /// <summary>
    /// App icon, or `null` to clear it.
    /// </summary>
    [JsonPropertyName("appIcon")]
    public UpdateAdminBrandKitRequestAppIcon? AppIcon { get; set; }

    /// <summary>
    /// Primary brand color as hex (`#RGB` or `#RRGGBB`), `rgb(r,g,b)`, or `rgba(r,g,b,a)`.
    /// </summary>
    [JsonPropertyName("brandColor")]
    public string? BrandColor { get; set; }

    [JsonPropertyName("font")]
    public AdminFontFamily? Font { get; set; }

    /// <summary>
    /// Messages whose tone agents match, replacing the current ones.
    /// </summary>
    [JsonPropertyName("voiceExamples")]
    public IEnumerable<AdminVoiceExample>? VoiceExamples { get; set; }

    /// <summary>
    /// Whether agents can use emoji.
    /// </summary>
    [JsonPropertyName("emoji")]
    public bool? Emoji { get; set; }

    /// <summary>
    /// Limits on what agents can say, or `null` to clear them.
    /// </summary>
    [JsonPropertyName("additionalGuardrails")]
    public string? AdditionalGuardrails { get; set; }

    /// <summary>
    /// The parts of the app people use, replacing the current ones.
    /// </summary>
    [JsonPropertyName("features")]
    public IEnumerable<AdminFeature>? Features { get; set; }

    /// <summary>
    /// What user attributes mean, keyed by attribute key, replacing the current ones.
    /// </summary>
    [JsonPropertyName("userAttributes")]
    public Dictionary<string, string>? UserAttributes { get; set; }

    /// <summary>
    /// Pages agents can link to, replacing the current ones.
    /// </summary>
    [JsonPropertyName("destinations")]
    public IEnumerable<AdminDestination>? Destinations { get; set; }

    /// <summary>
    /// Images agents can show in emails, replacing the current ones.
    /// </summary>
    [JsonPropertyName("assets")]
    public IEnumerable<AdminAsset>? Assets { get; set; }

    /// <summary>
    /// The URL where users manage their subscription, or `null` to clear it.
    /// </summary>
    [JsonPropertyName("billingUrl")]
    public string? BillingUrl { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
