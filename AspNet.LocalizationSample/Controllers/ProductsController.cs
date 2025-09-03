using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AspNet.LocalizationSample.Models;

namespace AspNet.LocalizationSample.Controllers;

/// <summary>
/// Products controller demonstrating localization in REST API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IStringLocalizer<SharedResources> _localizer;
    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 999.99m },
        new Product { Id = 2, Name = "Mouse", Description = "Wireless optical mouse", Price = 29.99m },
        new Product { Id = 3, Name = "Keyboard", Description = "Mechanical gaming keyboard", Price = 149.99m }
    };

    public ProductsController(IStringLocalizer<SharedResources> localizer)
    {
        _localizer = localizer;
    }

    /// <summary>
    /// Get all products with localized response
    /// </summary>
    /// <returns>List of products with localized messages</returns>
    [HttpGet]
    public ActionResult<IEnumerable<ProductResponseDto>> GetProducts()
    {
        var response = _products.Select(p => new ProductResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            CreatedAt = p.CreatedAt,
            IsActive = p.IsActive,
            Message = _localizer["ProductName"] + ": " + p.Name
        });

        return Ok(response);
    }

    /// <summary>
    /// Get product by ID with localized response
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Product with localized messages</returns>
    [HttpGet("{id}")]
    public ActionResult<ProductResponseDto> GetProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound(new {
                Message = _localizer["ProductNotFound"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        var response = new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CreatedAt = product.CreatedAt,
            IsActive = product.IsActive,
            Message = _localizer["ProductName"] + ": " + product.Name
        };

        return Ok(response);
    }

    /// <summary>
    /// Create new product with localized response
    /// </summary>
    /// <param name="createDto">Product creation data</param>
    /// <returns>Created product with localized messages</returns>
    [HttpPost]
    public ActionResult<ProductResponseDto> CreateProduct(CreateProductDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            
            return BadRequest(new {
                Message = _localizer["BadRequest"].Value,
                Errors = errors,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        var product = new Product
        {
            Id = _products.Max(p => p.Id) + 1,
            Name = createDto.Name,
            Description = createDto.Description,
            Price = createDto.Price
        };

        _products.Add(product);

        var response = new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CreatedAt = product.CreatedAt,
            IsActive = product.IsActive,
            Message = _localizer["ProductCreated"].Value
        };

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, response);
    }

    /// <summary>
    /// Update existing product with localized response
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="updateDto">Product update data</param>
    /// <returns>Updated product with localized messages</returns>
    [HttpPut("{id}")]
    public ActionResult<ProductResponseDto> UpdateProduct(int id, UpdateProductDto updateDto)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound(new {
                Message = _localizer["ProductNotFound"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        if (!string.IsNullOrEmpty(updateDto.Name))
            product.Name = updateDto.Name;
        
        if (!string.IsNullOrEmpty(updateDto.Description))
            product.Description = updateDto.Description;
        
        if (updateDto.Price.HasValue)
            product.Price = updateDto.Price.Value;
        
        if (updateDto.IsActive.HasValue)
            product.IsActive = updateDto.IsActive.Value;

        var response = new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CreatedAt = product.CreatedAt,
            IsActive = product.IsActive,
            Message = _localizer["ProductUpdated"].Value
        };

        return Ok(response);
    }

    /// <summary>
    /// Delete product with localized response
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Localized deletion confirmation</returns>
    [HttpDelete("{id}")]
    public ActionResult DeleteProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound(new {
                Message = _localizer["ProductNotFound"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        _products.Remove(product);

        return Ok(new {
            Message = _localizer["ProductDeleted"].Value,
            Culture = System.Globalization.CultureInfo.CurrentCulture.Name
        });
    }
}
