using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDataAccessLayer.Repositories;
using EasyCashİdentityProjectEntityLayer.Concrete;

namespace EasyCashİdentityProjectDataAccessLayer.EntityFramework
{
    public class EfElectricBillDal : GenericRepository<ElectricBill>, IElectricBillDal
    {
        public ElectricBill GetByContractNumber(string contractNumber)
        {
            using var context = new Context();
            return context.ElectricBills.FirstOrDefault(x => x.ContractNumber == contractNumber);
        }
    }
}
