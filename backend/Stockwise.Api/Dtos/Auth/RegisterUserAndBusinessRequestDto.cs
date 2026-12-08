using System.ComponentModel.DataAnnotations;

namespace Stockwise.Api.Dtos.Auth;

public class RegisterUserAndBusinessRequestDto
{
    [Required] public string FirstName { get; set; } = null!;

    [Required] public string LastName { get; set; } = null!;

    [Required] [EmailAddress] public string Email { get; set; } = null!;

    [Required] [MinLength(8)] public string Password { get; set; } = null!;

    [Required] [MaxLength(128)] public string BusinessName { get; set; } = null!;
}