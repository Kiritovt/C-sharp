using System.ComponentModel.DataAnnotations;
namespace LibraryApi.Dtos;

public class LoginDto
{
    [Required]
    public string Username { get; set; } = null!;
    [Required]
    public string Password { set; get; } = null!;
}