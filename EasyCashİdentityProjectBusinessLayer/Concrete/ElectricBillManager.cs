using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDtoLayer.Dtos.ElectricBillDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace EasyCashİdentityProjectBusinessLayer.Concrete
{
    public class ElectricBillManager : IElectricBillService
    {
        private readonly IElectricBillDal _electricBillDal;
        private readonly Context _context;

        public ElectricBillManager(IElectricBillDal electricBillDal, Context context)
        {
            _electricBillDal = electricBillDal;
            _context = context;
        }

        public ElectricBill GetByContractNumber(string contractNumber)
            => _electricBillDal.GetByContractNumber(contractNumber);

        public (bool success, string? errorMessage) PayBill(PayElectricBillDto dto, int appUserId)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var bill = _context.ElectricBills
                    .FirstOrDefault(x => x.ContractNumber == dto.ContractNumber);

                if (bill == null) return (false, "Sözleşme numarasına ait fatura bulunamadı.");
                if (bill.IsPaid) return (false, "Bu fatura zaten ödenmiş.");

                var tlAccount = _context.CustomerAccounts
                    .FirstOrDefault(x => x.AppUserId == appUserId && x.CustomerAccountCurrency == "Türk Lirası");

                if (tlAccount == null) return (false, "TL hesabı bulunamadı.");
                if (tlAccount.CustomerAccountBalance < bill.Amount) return (false, "Yetersiz bakiye.");

                tlAccount.CustomerAccountBalance -= bill.Amount;
                bill.IsPaid = true;

                _context.CustomerAccountProcesses.Add(new CustomerAccountProcess
                {
                    SenderID = tlAccount.CustomerAccountId,
                    ReceiverID = null,
                    Amount = bill.Amount,
                    ProcessDate = DateTime.Now,
                    ProcessType = "Fatura Ödemesi",
                    Description = $"Elektrik Faturası - Sözleşme No: {bill.ContractNumber}"
                });

                _context.SaveChanges();
                transaction.Commit();
                return (true, null);
            }
            catch
            {
                transaction.Rollback();
                return (false, "İşlem sırasında bir hata oluştu.");
            }
        }

        public void TDelete(ElectricBill t) => _electricBillDal.Delete(t);
        public List<ElectricBill> TGetAll() => _electricBillDal.GetAll();
        public ElectricBill TGetById(int id) => _electricBillDal.GetById(id);
        public void TInsert(ElectricBill t) => _electricBillDal.Insert(t);
        public void TUpdate(ElectricBill t) => _electricBillDal.Update(t);
    }
}
