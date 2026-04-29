using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectBusinessLayer.Concrete;
using EasyCashİdentityProjectDataAccessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDataAccessLayer.EntityFramework;
using EasyCashİdentityProjectEntityLayer.Concrete;
using EasyCashİdentityProjectPresentation.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<Context>()
    .AddErrorDescriber<CustomIdentityValidator>();

// DAL
builder.Services.AddScoped<ICustomerAccountDal, EfCustomerAccountDal>();
builder.Services.AddScoped<ICustomerAccountProcessDal, EfCustomerAccountProcessDal>();
builder.Services.AddScoped<IElectricBillDal, EfElectricBillDal>();

// BLL
builder.Services.AddScoped<ICustomerAccountService, CustomerAccountManager>();
builder.Services.AddScoped<ICustomerAccountProcessService, CustomerAccountProcessManager>();
builder.Services.AddScoped<IElectricBillService, ElectricBillManager>();

builder.WebHost.UseUrls("http://localhost:5029");
builder.WebHost.UseStaticWebAssets();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
