using System.ComponentModel.DataAnnotations;

namespace Stockwise.Api.Dtos.Auth;

public class RegisterBusinessRequestDto
{
    [Required] [MaxLength(128)] public string BusinessName { get; set; } = null!;
}