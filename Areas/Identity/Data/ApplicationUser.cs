using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace CustomUserManagement.Areas.Identity.Data
{    
  public class ApplicationUser : IdentityUser
    {
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string BirthDate { get; set; }     
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

