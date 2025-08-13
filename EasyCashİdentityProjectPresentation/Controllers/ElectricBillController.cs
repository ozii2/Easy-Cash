using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    public class ElectricBillController : Controller
    {
        private readonly ICustomerAccountService _customerAccountService;
        private readonly UserManager<AppUser> _userManager;

        public ElectricBillController(ICustomerAccountService customerAccountService, UserManager<AppUser> userManager)
        {
            _customerAccountService = customerAccountService;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index()
        {
            return View();
        }
    }
}
