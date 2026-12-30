using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using TrophyApi.Core;

namespace TrophyApi;

/// <summary>
/// The organization's brand kit.
/// </summary>
[Serializable]
public record AdminBrandKit : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The name of the app or platform.
    /// </summary>
    [JsonPropertyName("appName")]
    public required string AppName { get; set; }

    /// <summary>
    /// The URL of the app's website.
    /// </summary>
    [JsonPropertyName("websiteUrl")]
    public required string WebsiteUrl { get; set; }

    /// <summary>
    /// The app's App Store URL, or `null` if not set.
    /// </summary>
    [JsonPropertyName("appStoreUrl")]
    public string? AppStoreUrl { get; set; }

    /// <summary>
    /// The app's Play Store URL, or `null` if not set.
    /// </summary>
    [JsonPropertyName("playStoreUrl")]
    public string? PlayStoreUrl { get; set; }

    /// <summary>
    /// What the app is and who uses it, or `null` if not set.
    /// </summary>
    [JsonPropertyName("appDescription")]
    public string? AppDescription { get; set; }

    /// <summary>
    /// Company logo used in emails, or `null` if none is set.
    /// </summary>
    [JsonPropertyName("logo")]
    public AdminBrandKitLogo? Logo { get; set; }

    /// <summary>
    /// App icon used in push notification previews, or `null` if none is set.
    /// </summary>
    [JsonPropertyName("appIcon")]
    public AdminBrandKitAppIcon? AppIcon { get; set; }

    /// <summary>
    /// Primary brand color as hex (`#RGB` or `#RRGGBB`), `rgb(r,g,b)`, or `rgba(r,g,b,a)`.
    /// </summary>
    [JsonPropertyName("brandColor")]
    public required string BrandColor { get; set; }

    [JsonPropertyName("font")]
    public required AdminFontFamily Font { get; set; }

    /// <summary>
    /// Messages whose tone agents match.
    /// </summary>
    [JsonPropertyName("voiceExamples")]
    public IEnumerable<AdminVoiceExample> VoiceExamples { get; set; } =
        new List<AdminVoiceExample>();

    /// <summary>
    /// Whether agents can use emoji.
    /// </summary>
    [JsonPropertyName("emoji")]
    public required bool Emoji { get; set; }

    /// <summary>
    /// Limits on what agents can say, or `null` if not set.
    /// </summary>
    [JsonPropertyName("additionalGuardrails")]
    public string? AdditionalGuardrails { get; set; }

    /// <summary>
    /// The parts of the app people use.
    /// </summary>
    [JsonPropertyName("features")]
    public IEnumerable<AdminFeature> Features { get; set; } = new List<AdminFeature>();

    /// <summary>
    /// What user attributes mean, keyed by attribute key.
    /// </summary>
    [JsonPropertyName("userAttributes")]
    public Dictionary<string, string> UserAttributes { get; set; } =
        new Dictionary<string, string>();

    /// <summary>
    /// Pages agents can link to.
    /// </summary>
    [JsonPropertyName("destinations")]
    public IEnumerable<AdminDestination> Destinations { get; set; } = new List<AdminDestination>();

    /// <summary>
    /// Images agents can show in emails.
    /// </summary>
    [JsonPropertyName("assets")]
    public IEnumerable<AdminAsset> Assets { get; set; } = new List<AdminAsset>();

    /// <summary>
    /// The URL where users manage their subscription, or `null` if not set.
    /// </summary>
    [JsonPropertyName("billingUrl")]
    public string? BillingUrl { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
