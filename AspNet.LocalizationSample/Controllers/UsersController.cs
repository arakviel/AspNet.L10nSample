using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AspNet.LocalizationSample.Models;

namespace AspNet.LocalizationSample.Controllers;

/// <summary>
/// Users controller demonstrating localization in REST API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IStringLocalizer<SharedResources> _localizer;
    private static readonly List<User> _users = new()
    {
        new User { Id = 1, Name = "John Doe", Email = "john@example.com", PreferredLanguage = "en-US" },
        new User { Id = 2, Name = "Іван Петренко", Email = "ivan@example.com", PreferredLanguage = "uk-UA" },
        new User { Id = 3, Name = "Jan Kowalski", Email = "jan@example.com", PreferredLanguage = "pl-PL" }
    };

    public UsersController(IStringLocalizer<SharedResources> localizer)
    {
        _localizer = localizer;
    }

    /// <summary>
    /// Get all users with localized response
    /// </summary>
    /// <returns>List of users with localized messages</returns>
    [HttpGet]
    public ActionResult<IEnumerable<UserResponseDto>> GetUsers()
    {
        var response = _users.Select(u => new UserResponseDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            CreatedAt = u.CreatedAt,
            IsActive = u.IsActive,
            PreferredLanguage = u.PreferredLanguage,
            Message = _localizer["UserName"] + ": " + u.Name
        });

        return Ok(response);
    }

    /// <summary>
    /// Get user by ID with localized response
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User with localized messages</returns>
    [HttpGet("{id}")]
    public ActionResult<UserResponseDto> GetUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        
        if (user == null)
        {
            return NotFound(new {
                Message = _localizer["UserNotFound"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        var response = new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            PreferredLanguage = user.PreferredLanguage,
            Message = _localizer["UserName"] + ": " + user.Name
        };

        return Ok(response);
    }

    /// <summary>
    /// Create new user with localized response
    /// </summary>
    /// <param name="createDto">User creation data</param>
    /// <returns>Created user with localized messages</returns>
    [HttpPost]
    public ActionResult<UserResponseDto> CreateUser(CreateUserDto createDto)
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

        // Validate email uniqueness
        if (_users.Any(u => u.Email.Equals(createDto.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new {
                Message = _localizer["InvalidEmail"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        var user = new User
        {
            Id = _users.Max(u => u.Id) + 1,
            Name = createDto.Name,
            Email = createDto.Email,
            PreferredLanguage = createDto.PreferredLanguage
        };

        _users.Add(user);

        var response = new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            PreferredLanguage = user.PreferredLanguage,
            Message = _localizer["UserCreated"].Value
        };

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, response);
    }

    /// <summary>
    /// Update existing user with localized response
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="updateDto">User update data</param>
    /// <returns>Updated user with localized messages</returns>
    [HttpPut("{id}")]
    public ActionResult<UserResponseDto> UpdateUser(int id, UpdateUserDto updateDto)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        
        if (user == null)
        {
            return NotFound(new {
                Message = _localizer["UserNotFound"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        if (!string.IsNullOrEmpty(updateDto.Name))
            user.Name = updateDto.Name;
        
        if (!string.IsNullOrEmpty(updateDto.Email))
        {
            // Validate email uniqueness
            if (_users.Any(u => u.Id != id && u.Email.Equals(updateDto.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest(new {
                    Message = _localizer["InvalidEmail"].Value,
                    Culture = System.Globalization.CultureInfo.CurrentCulture.Name
                });
            }
            user.Email = updateDto.Email;
        }
        
        if (updateDto.IsActive.HasValue)
            user.IsActive = updateDto.IsActive.Value;
        
        if (!string.IsNullOrEmpty(updateDto.PreferredLanguage))
            user.PreferredLanguage = updateDto.PreferredLanguage;

        var response = new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            PreferredLanguage = user.PreferredLanguage,
            Message = _localizer["UserUpdated"].Value
        };

        return Ok(response);
    }

    /// <summary>
    /// Delete user with localized response
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Localized deletion confirmation</returns>
    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        
        if (user == null)
        {
            return NotFound(new {
                Message = _localizer["UserNotFound"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        _users.Remove(user);

        return Ok(new {
            Message = _localizer["UserDeleted"].Value,
            Culture = System.Globalization.CultureInfo.CurrentCulture.Name
        });
    }

    /// <summary>
    /// Get supported cultures
    /// </summary>
    /// <returns>List of supported cultures with localized welcome message</returns>
    [HttpGet("cultures")]
    public ActionResult GetSupportedCultures()
    {
        return Ok(new
        {
            SupportedCultures = new[] { "en-US", "uk-UA", "pl-PL" },
            CurrentCulture = System.Globalization.CultureInfo.CurrentCulture.Name,
            WelcomeMessage = _localizer["Welcome"].Value,
            HelloMessage = _localizer["Hello"].Value
        });
    }
}
