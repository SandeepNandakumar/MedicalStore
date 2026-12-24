using Microsoft.AspNetCore.Identity;

namespace MedicalStore.Models
{
    // Represents a user account for the Medical Store application.
    // IdentityUser supplies standard account fields; Identity services handle password hashing.
    public class User : IdentityUser
    {
    }
}
