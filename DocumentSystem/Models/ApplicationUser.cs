using System.Reflection.Metadata;
using Microsoft.AspNetCore.Identity;

namespace DocumentSystem.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }

    // Связь с документами
    public virtual ICollection<Document> Documents { get; set; }
}