using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    public class MyLastProcessController : Controller
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly ICustomerAccountProcessService _customerAccountProcessService;

        public MyLastProcessController(UserManager<AppUser> userManager, ICustomerAccountProcessService customerAccountProcessService)
        {
            _userManager = userManager;
            _customerAccountProcessService = customerAccountProcessService;
        }


        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var context = new Context();
            int id = context.CustomerAccounts.Where(x => x.AppUserId == user.Id && x.CustomerAccountCurrency == "Türk Lirası").Select(y => y.CustomerAccountId).FirstOrDefault();
            var values = _customerAccountProcessService.MyLastProcess(id);
            foreach (var v in values)
            {
                Console.WriteLine($"Sender: {v.SenderCustomer?.AppUser?.Name} {v.SenderCustomer?.AppUser?.Surname}");
                Console.WriteLine($"Receiver: {v.ReceiverCustomer?.AppUser?.Name} {v.ReceiverCustomer?.AppUser?.Surname}");
            }

            return View(values);
        }
    }
}
