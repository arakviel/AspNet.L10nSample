using System.ComponentModel.DataAnnotations;

namespace AspNet.LocalizationSample.Models;

/// <summary>
/// User model for demonstration of localization
/// </summary>
public class User
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "RequiredAttribute_ValidationError")]
    [StringLength(50, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "RequiredAttribute_ValidationError")]
    [EmailAddress(ErrorMessage = "EmailAddressAttribute_Invalid")]
    [StringLength(100, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Email { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public bool IsActive { get; set; } = true;
    
    [StringLength(10)]
    public string PreferredLanguage { get; set; } = "en-US";
}

/// <summary>
/// DTO for creating a new user
/// </summary>
public class CreateUserDto
{
    [Required(ErrorMessage = "RequiredAttribute_ValidationError")]
    [StringLength(50, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "RequiredAttribute_ValidationError")]
    [EmailAddress(ErrorMessage = "EmailAddressAttribute_Invalid")]
    [StringLength(100, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(10)]
    public string PreferredLanguage { get; set; } = "en-US";
}

/// <summary>
/// DTO for updating an existing user
/// </summary>
public class UpdateUserDto
{
    [StringLength(50, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string? Name { get; set; }

    [EmailAddress(ErrorMessage = "EmailAddressAttribute_Invalid")]
    [StringLength(100, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string? Email { get; set; }
    
    public bool? IsActive { get; set; }
    
    [StringLength(10)]
    public string? PreferredLanguage { get; set; }
}

/// <summary>
/// DTO for user response with localized messages
/// </summary>
public class UserResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public string PreferredLanguage { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
