using EasyCashİdentityProjectEntityLayer.Concrete;

namespace EasyCashİdentityProjectDataAccessLayer.Abstract
{
    public interface IElectricBillDal : IGenericDal<ElectricBill>
    {
        ElectricBill GetByContractNumber(string contractNumber);
    }
}
