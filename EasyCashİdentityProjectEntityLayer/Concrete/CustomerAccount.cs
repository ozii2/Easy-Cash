using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectEntityLayer.Concrete
{
    public class CustomerAccount
    {
        public int CustomerAccountId { get; set; }
        public string CustomerAccountNumber { get; set; }
        public string CustomerAccountCurrency { get; set; }
        public decimal CustomerAccountBalance { get; set; }
        public string BankBranch { get; set; }
        public int AppUserId { get; set; } // Foreign key to AppUser    
        public AppUser AppUser { get; set; } // Navigation property to AppUser
        public List<CustomerAccountProcess> CustomerSender { get; set; } // Navigation property for related processes
        public List<CustomerAccountProcess> CustomerReceiver { get; set; }
        //public string? Description { get; set; } // Optional description field


    }
}
