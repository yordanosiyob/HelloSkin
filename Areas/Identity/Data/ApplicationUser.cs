using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace CustomUserManagement.Areas.Identity.Data
{
    // Klassen för användare i systemet
    public class ApplicationUser : IdentityUser
    {
        // Fullständigt namn
        public string FullName { get; set; }

        // När användaren skapades
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

