using EasyCashİdentityProjectDtoLayer.Dtos.ElectricBillDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;

namespace EasyCashİdentityProjectBusinessLayer.Abstract
{
    public interface IElectricBillService : IGenericService<ElectricBill>
    {
        ElectricBill GetByContractNumber(string contractNumber);
        (bool success, string? errorMessage) PayBill(PayElectricBillDto dto, int appUserId);
    }
}
