using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectEntityLayer.Concrete
{
    public class CustomerAccountProcess
    {
        public int CustomerAccountProcessId { get; set; }
        public string ProcessType { get; set; } // 1: Deposit, 2: Withdrawal
        public decimal Amount { get; set; }
        public DateTime ProcessDate { get; set; }
        public int? SenderID { get; set; } // Foreign key to sender account
        public int? ReceiverID { get; set; }

        public CustomerAccount SenderCustomer { get; set; }
        public CustomerAccount ReceiverCustomer { get; set; }// Navigation property for sender account
        public string? Description { get; set; } // Optional description field
    }
}
/*
 ID - işlem türü - miktar - tarih - alıcı - gönderici
 */

