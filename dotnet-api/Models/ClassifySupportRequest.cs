using System.ComponentModel.DataAnnotations;

namespace DotnetApi.Models;

public sealed class ClassifySupportRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(5000)]
    public string Text { get; set; } = string.Empty;
}
