using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDataAccessLayer.Repositories;
using EasyCashİdentityProjectEntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectDataAccessLayer.EntityFramework
{
    public class EfCustomerAccountDal : GenericRepository<CustomerAccount>, ICustomerAccountDal //CRUD işlemleri için GenericRepository sınıfını kullanıyoruz, DI için ICustomerAccountDal arayüzünü implement ediyoruz
    {
        public List<CustomerAccount> GetCustomerAccountsList(int id) // bir kullanıcının tüm müşteri hesaplarını listelemek için bir metot ekliyoruz
        {

            using var context = new Context();
            var values = context.CustomerAccounts.Where(x => x.AppUserId == id).ToList(); // AppUserId'si verilen id ile eşleşen CustomerAccount nesnelerini getiriyoruz
            return values;

        }
    }
}
