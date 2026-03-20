using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace CustomUserManagement.Areas.Identity.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? Address { get; set; }   // valfri
        public string? City { get; set; }      // valfri
        public string? ZipCode { get; set; }  // Inlagd av Haidar
        public DateTime? BirthDate { get; set; } // valfri
        
        public string? CardNumber { get; set; }     
        public string? ExpiryDate { get; set; }  
        public string? CVC { get; set; } 

    }
}


