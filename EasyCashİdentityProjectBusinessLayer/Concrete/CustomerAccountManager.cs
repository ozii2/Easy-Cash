using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectBusinessLayer.Concrete
{
    public class CustomerAccountManager : ICustomerAccountService
    {

        private readonly ICustomerAccountDal _customerAccountDal;

        public CustomerAccountManager(ICustomerAccountDal customerAccountDal)
        {
            _customerAccountDal = customerAccountDal;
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


    }
}
