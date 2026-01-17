using System.ComponentModel.DataAnnotations;

namespace BlankTemplate.Infrastructure.Identity;

public class JwtOptions
{
    [Required]
    public string Issuer { get; init; } = string.Empty;
    [Required]
    public string Audience { get; init; } = string.Empty;
    [Required]
    public string Key { get; init; } = string.Empty;
    [Required]
    public int ExpiryInDays { get; set; }
}