using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectDataAccessLayer.Concrete
{
    public class Context : IdentityDbContext<AppUser, AppRole, int>
    {
        public Context() { }

        public Context(DbContextOptions<Context> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "server=DESKTOP-99QIRGC\\SQLEXPRESS; initial catalog=EasyCashDb; integrated Security=true; TrustServerCertificate=True"
                );
            }
        }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<CustomerAccountProcess> CustomerAccountProcesses { get; set; }
        public DbSet<ElectricBill> ElectricBills { get; set; }

        protected override void OnModelCreating(ModelBuilder builder) 
        {
            builder.Entity<CustomerAccountProcess>()
                .HasOne(x => x.SenderCustomer) // CustomerAccountProcess nesnesinin bir SenderCustomer ilişkisi var
                .WithMany(y => y.CustomerSender) // SenderCustomer nesnesinin ise birden fazla CustomerSender ilişkisi var
                .HasForeignKey(z => z.SenderID) // Foreign key olarak SenderID kullanılıyor
                .OnDelete(DeleteBehavior.ClientSetNull); // No action on delete to prevent cascade delete
                

            builder.Entity<CustomerAccountProcess>()
                .HasOne(x => x.ReceiverCustomer) // CustomerAccountProcess nesnesinin bir ReceiverCustomer ilişkisi var
                .WithMany(y => y.CustomerReceiver) // ReceiverCustomer nesnesinin ise birden fazla CustomerReceiver ilişkisi var
                .HasForeignKey(z => z.ReceiverID) // Foreign key olarak ReceiverID kullanılıyor
                .OnDelete(DeleteBehavior.ClientSetNull); // No action on delete to prevent cascade delete

            builder.Entity<CustomerAccount>()
            .HasOne(c => c.AppUser)
            .WithMany(u => u.CustomerAccounts)
            .HasForeignKey(c => c.AppUserId);

            //Bir müşteri hesabı silindiğinde, bu müşteri hesabına bağlı işlem kayıtları silinmesin, sadece o işlem kayıtlarındaki müşteri referansı boş kalsın
            base.OnModelCreating(builder); // IdentityDbContext'in OnModelCreating metodunu çağırıyoruz
        }
        
    }
}
