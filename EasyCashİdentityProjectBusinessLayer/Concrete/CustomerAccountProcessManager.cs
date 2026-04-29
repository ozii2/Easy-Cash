using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectBusinessLayer.Concrete
{
    public class CustomerAccountProcessManager : ICustomerAccountProcessService
    {
        private readonly ICustomerAccountProcessDal _customerAccountProcessDal;
        private readonly Context _context;

        public CustomerAccountProcessManager(ICustomerAccountProcessDal customerAccountProcessDal, Context context)
        {
            _customerAccountProcessDal = customerAccountProcessDal;
            _context = context;
        }

        public List<CustomerAccountProcess> MyLastProcess(int id)
        {
            return _customerAccountProcessDal.MyLastProcess(id);
        }

        public void TDelete(CustomerAccountProcess t)
        {
            _customerAccountProcessDal.Delete(t);
        }

        public List<CustomerAccountProcess> TGetAll()
        {
            return _customerAccountProcessDal.GetAll();
        }

        public CustomerAccountProcess TGetById(int id)
        {
            return _customerAccountProcessDal.GetById(id);
        }

        public void TInsert(CustomerAccountProcess t)
        {
            _customerAccountProcessDal.Insert(t);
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

        public void TUpdate(CustomerAccountProcess t)
        {
            _customerAccountProcessDal.Update(t);
        }

        public bool TransferMoney(SendMonyForCustomerAccountProcessDto dto)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var senderAccount = _context.CustomerAccounts
                    .FirstOrDefault(x => x.AppUserId == dto.AppUserId && x.CustomerAccountCurrency == "Türk Lirası");

                var receiverAccount = _context.CustomerAccounts
                    .FirstOrDefault(x => x.CustomerAccountNumber == dto.ReceiverAccountNumber);

                if (senderAccount == null || receiverAccount == null) return false;
                if (senderAccount.CustomerAccountId == receiverAccount.CustomerAccountId) return false;
                if (senderAccount.CustomerAccountBalance < dto.Amount) return false;

                senderAccount.CustomerAccountBalance -= dto.Amount;
                receiverAccount.CustomerAccountBalance += dto.Amount;

                _context.CustomerAccountProcesses.Add(new CustomerAccountProcess
                {
                    SenderID = senderAccount.CustomerAccountId,
                    ReceiverID = receiverAccount.CustomerAccountId,
                    Amount = dto.Amount,
                    ProcessDate = DateTime.Now,
                    ProcessType = "Havale",
                    Description = dto.Description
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
    }
}
