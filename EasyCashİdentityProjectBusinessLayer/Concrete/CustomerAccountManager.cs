using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountDtos;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace EasyCashİdentityProjectBusinessLayer.Concrete
{
    public class CustomerAccountManager : ICustomerAccountService
    {
        private readonly ICustomerAccountDal _customerAccountDal;
        private readonly Context _context;

        public CustomerAccountManager(ICustomerAccountDal customerAccountDal, Context context)
        {
            _customerAccountDal = customerAccountDal;
            _context = context;
        }

        public void TDelete(CustomerAccount t)
        {

            _customerAccountDal.Delete(t);
        }

        public List<CustomerAccount> TGetAll()
        {
            return _customerAccountDal.GetAll();
        }

        public CustomerAccount TGetById(int id)
        {
            return _customerAccountDal.GetById(id);
        }

        public List<CustomerAccount> TGetCustomerAccountsList(int id)
        {
            return _customerAccountDal.GetCustomerAccountsList(id);
        }

        public void TInsert(CustomerAccount t)
        {
            _customerAccountDal.Insert(t);
        }

        //public bool TransferMoney(SendMonyForCustomerAccountProcessDto dto)
        //{
        //    using (var context = new Context())
        //    {
        //        var senderAccount = context.CustomerAccounts
        //            .FirstOrDefault(x => x.AppUserId == dto.SenderID);

        //        var receiverAccount = context.CustomerAccounts
        //            .FirstOrDefault(x => x.CustomerAccountNumber == dto.ReceiverAccountNumber);

        //        if (senderAccount == null || receiverAccount == null)
        //            return false;

        //        if (senderAccount.CustomerAccountBalance < dto.Amount)
        //            return false;

        //        using (var transaction = context.Database.BeginTransaction())
        //        {
        //            try
        //            {
        //                // Bakiyeleri güncelle
        //                senderAccount.CustomerAccountBalance -= dto.Amount;
        //                receiverAccount.CustomerAccountBalance += dto.Amount;

        //                // İşlem kaydı ekle
        //                var process = new CustomerAccountProcess
        //                {
        //                    SenderID = senderAccount.CustomerAccountId,
        //                    ReceiverID = receiverAccount.CustomerAccountId,
        //                    Amount = dto.Amount,
        //                    ProcessDate = DateTime.Now,
        //                    ProcessType = "Havale"
        //                };
        //                context.CustomerAccountProcesses.Add(process);

        //                context.SaveChanges();
        //                transaction.Commit();
        //                return true;
        //            }
        //            catch
        //            {
        //                transaction.Rollback();
        //                return false;
        //            }
        //        }
        //    }
        //}

        public void TUpdate(CustomerAccount t)
        {
            _customerAccountDal.Update(t);
        }

        public bool Deposit(DepositDto dto)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var account = _context.CustomerAccounts.Find(dto.AccountId);
                if (account == null || dto.Amount <= 0) return false;

                account.CustomerAccountBalance += dto.Amount;

                _context.CustomerAccountProcesses.Add(new CustomerAccountProcess
                {
                    ReceiverID = account.CustomerAccountId,
                    SenderID = null,
                    Amount = dto.Amount,
                    ProcessDate = DateTime.Now,
                    ProcessType = "Para Yatırma"
                });

                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public bool Withdraw(WithdrawDto dto)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var account = _context.CustomerAccounts.Find(dto.AccountId);
                if (account == null || dto.Amount <= 0) return false;
                if (account.CustomerAccountBalance < dto.Amount) return false;

                account.CustomerAccountBalance -= dto.Amount;

                _context.CustomerAccountProcesses.Add(new CustomerAccountProcess
                {
                    SenderID = account.CustomerAccountId,
                    ReceiverID = null,
                    Amount = dto.Amount,
                    ProcessDate = DateTime.Now,
                    ProcessType = "Para Çekme"
                });

                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public bool CreateAccount(CreateAccountDto dto)
        {
            try
            {
                var random = new Random();
                string accountNumber;
                do
                {
                    accountNumber = string.Concat(Enumerable.Range(0, 16).Select(_ => random.Next(0, 10).ToString()));
                } while (_context.CustomerAccounts.Any(x => x.CustomerAccountNumber == accountNumber));

                _context.CustomerAccounts.Add(new CustomerAccount
                {
                    CustomerAccountNumber = accountNumber,
                    CustomerAccountCurrency = dto.Currency,
                    CustomerAccountBalance = 0,
                    BankBranch = "Easy Cash",
                    AppUserId = dto.AppUserId
                });

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
