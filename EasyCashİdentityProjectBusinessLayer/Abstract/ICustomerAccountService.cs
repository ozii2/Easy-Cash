using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountDtos;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;

namespace EasyCashİdentityProjectBusinessLayer.Abstract
{
    public interface ICustomerAccountService : IGenericService<CustomerAccount>
    {
        List<CustomerAccount> TGetCustomerAccountsList(int id);
        bool Deposit(DepositDto dto);
        bool Withdraw(WithdrawDto dto);
        bool CreateAccount(CreateAccountDto dto);
    }
}
