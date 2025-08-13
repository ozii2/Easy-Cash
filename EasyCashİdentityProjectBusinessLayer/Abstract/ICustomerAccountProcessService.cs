using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectBusinessLayer.Abstract
{
    public interface ICustomerAccountProcessService:IGenericService<CustomerAccountProcess>
    {
        List<CustomerAccountProcess> MyLastProcess(int id);
        //object TMyLastProcess(int ıd);
        //void TransferMoney(SendMonyForCustomerAccountProcessDto sendMonyForCustomerAccountProcessDto);
        //void TInsert(CustomerAccountProcess customerAccountProcess);
        //void TUpdate(CustomerAccountProcess customerAccountProcess);
        //void TDelete(CustomerAccountProcess customerAccountProcess);
        //List<CustomerAccountProcess> TGetList();
        //CustomerAccountProcess TGetById(int id);
    }
}
