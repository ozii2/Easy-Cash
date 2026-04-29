using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos
{
    public class SendMonyForCustomerAccountProcessDto
    {
        public string? ProcessType { get; set; } // 1: Deposit, 2: Withdrawal
        public decimal Amount { get; set; }
        public DateTime ProcessDate { get; set; }
        public int SenderID { get; set; } // Foreign key to sender account
        public int ReceiverID { get; set; }
        public string? ReceiverAccountNumber { get; set; }
        public string? Description { get; set; }
        public int AppUserId { get; set; }
    }
}
