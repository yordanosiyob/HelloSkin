using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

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
        public byte[]? ProfileImageData { get; set; }
        public string? ProfileImageContentType { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

    }
}


