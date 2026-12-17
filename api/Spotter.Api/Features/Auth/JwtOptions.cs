using System.ComponentModel.DataAnnotations;

namespace Spotter.Api.Features.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = "spotter-api";

    [Required]
    public string Audience { get; set; } = "spotter-mobile";

    /// <summary>HMAC-SHA256 key. At least 32 characters. Never commit the production value.</summary>
    [Required, MinLength(32)]
    public string SigningKey { get; set; } = "";

    [Range(1, 60 * 24 * 30)]
    public int ExpiresMinutes { get; set; } = 60 * 24 * 7;
}
