using System.ComponentModel.DataAnnotations;

namespace AspNet.LocalizationSample.Models;

/// <summary>
/// Product model for demonstration of localization
/// </summary>
public class Product
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "RequiredAttribute_ValidationError")]
    [StringLength(100, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "RangeAttribute_ValidationError")]
    public decimal Price { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for creating a new product
/// </summary>
public class CreateProductDto
{
    [Required(ErrorMessage = "RequiredAttribute_ValidationError")]
    [StringLength(100, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "RangeAttribute_ValidationError")]
    public decimal Price { get; set; }
}

/// <summary>
/// DTO for updating an existing product
/// </summary>
public class UpdateProductDto
{
    [StringLength(100, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "StringLengthAttribute_ValidationError")]
    public string? Description { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "RangeAttribute_ValidationError")]
    public decimal? Price { get; set; }
    
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for product response with localized messages
/// </summary>
public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public string Message { get; set; } = string.Empty;
}
