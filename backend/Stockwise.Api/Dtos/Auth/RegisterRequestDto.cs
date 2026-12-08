using System.ComponentModel.DataAnnotations;

namespace Stockwise.Api.Dtos.Auth;

public class RegisterRequestDto
{
    [Required] public string FirstName { get; set; } = null!;

    [Required] public string LastName { get; set; } = null!;

    [Required] [EmailAddress] public string Email { get; set; } = null!;

    [Required] [MinLength(8)] public string Password { get; set; } = null!;

}