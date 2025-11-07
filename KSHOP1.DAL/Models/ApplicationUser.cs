using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? CodeResetPassword { get; set; }
        public DateTime? CodeResetPasswordExpires { get; set; }

    }
}
