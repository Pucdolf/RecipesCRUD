using System.ComponentModel.DataAnnotations;
using Cookbook.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Core.DTO;

public class RegisterDTO
{
    [Required(ErrorMessage = "{0} is required")]
    public string PersonName { get; set; }

    [Required(ErrorMessage = "{0} is required")]
    [EmailAddress(ErrorMessage = "{0} should be in a proper email address format")]
    [DataType(DataType.EmailAddress)]
    [Remote("IsEmailAlreadyRegistered", "Account", ErrorMessage = "This email is already registered")]
    public string Email { get; set; }

    [Required(ErrorMessage = "{0} is required")]
    [RegularExpression("^[0-9]*$", ErrorMessage = "Please enter a valid phone number")]
    [DataType(DataType.PhoneNumber)]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "{0} is required")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "{0} is required")]
    [DataType(DataType.Password)]
    [Compare("Password",
        ErrorMessage = "The password and confirmation password do not match")]
    public string ConfirmPassword { get; set; }

    public UserTypeOptions UserType { get; set; } = UserTypeOptions.User;
}