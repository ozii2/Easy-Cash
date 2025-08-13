using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDataAccessLayer.Repositories;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectDataAccessLayer.EntityFramework
{
    public class EfCustomerAccountProcessDal : GenericRepository<CustomerAccountProcess>, ICustomerAccountProcessDal
    {
        public List<CustomerAccountProcess> MyLastProcess(int id)
        {
            using var context = new Context();
            var values = context.CustomerAccountProcesses.Include(y=> y.SenderCustomer)
                .ThenInclude(sc => sc.AppUser)
                .Include(y => y.ReceiverCustomer)
                .ThenInclude(rc => rc.AppUser)
                .Where(x => x.ReceiverID == id || x.SenderID == id)
                .ToList();
            return values;
        }
    }
}
