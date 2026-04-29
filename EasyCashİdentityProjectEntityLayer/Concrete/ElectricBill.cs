using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectEntityLayer.Concrete
{
    public class ElectricBill
    {
        public string ContractNumber { get; set; } // Sözleşme numarası
        public int ElectricBillId { get; set; } // Elektrik faturası ID
        public string CustomerName { get; set; } // Müşteri adı 
        public string BillingPeriod { get; set; } // Fatura dönemi
        public DateTime PaymentDueDate { get; set; } // Ödeme son tarihi
        public decimal Amount { get; set; } // Tutar
        public bool IsPaid { get; set; } // Ödeme durumu

    }
}
