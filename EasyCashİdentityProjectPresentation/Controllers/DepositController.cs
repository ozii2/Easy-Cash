using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    [Authorize]
    public class DepositController : Controller
    {
        private readonly ICustomerAccountService _customerAccountService;
        private readonly UserManager<AppUser> _userManager;

        public DepositController(ICustomerAccountService customerAccountService, UserManager<AppUser> userManager)
        {
            _customerAccountService = customerAccountService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            var accounts = _customerAccountService.TGetCustomerAccountsList(user!.Id);
            return View(accounts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(DepositDto dto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            var result = _customerAccountService.Deposit(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Para yatırma işlemi başarısız. Geçerli bir hesap ve tutar seçiniz.");
                return View(_customerAccountService.TGetCustomerAccountsList(user!.Id));
            }

            return RedirectToAction("Index", "MyLastProcess");
        }
    }
}
