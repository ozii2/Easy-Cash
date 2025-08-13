using EasyCashİdentityProjectEntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectBusinessLayer.Abstract
{
    public interface ICustomerAccountService:IGenericService<CustomerAccount>
    {
        public List<CustomerAccount> TGetCustomerAccountsList(int id); //belirli bir kullanıcıya ait tüm hesapları getirecek
    }
}
