using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectEntityLayer.Concrete
{
    public class AppUser:IdentityUser<int>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string ImageUrl { get; set; }
        public int ConfirmCode { get; set; } // Mail onay kodu
        //public CustomerAccount CustomerAccount { get; set; } // Navigation property to CustomerAccount app userın accountı vardır
        public List<CustomerAccount> CustomerAccounts { get; set; } // Navigation property for related customer accounts

    }
}
