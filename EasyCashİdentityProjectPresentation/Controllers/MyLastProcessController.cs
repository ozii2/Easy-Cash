using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    [Authorize]
    public class MyLastProcessController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ICustomerAccountProcessService _customerAccountProcessService;
        private readonly ICustomerAccountService _customerAccountService;

        public MyLastProcessController(UserManager<AppUser> userManager, ICustomerAccountProcessService customerAccountProcessService, ICustomerAccountService customerAccountService)
        {
            _userManager = userManager;
            _customerAccountProcessService = customerAccountProcessService;
            _customerAccountService = customerAccountService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            var accounts = _customerAccountService.TGetCustomerAccountsList(user!.Id);
            int id = accounts.FirstOrDefault(x => x.CustomerAccountCurrency == "Türk Lirası")?.CustomerAccountId ?? 0;
            var values = _customerAccountProcessService.MyLastProcess(id);
            return View(values);
        }
    }
}
