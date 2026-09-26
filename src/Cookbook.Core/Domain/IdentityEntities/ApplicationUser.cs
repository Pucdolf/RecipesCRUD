using Microsoft.AspNetCore.Identity;

namespace Cookbook.Core.Domain.IdentityEntities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? PersonName { get; set; }
}