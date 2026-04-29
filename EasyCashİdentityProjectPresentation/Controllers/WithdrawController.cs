using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    [Authorize]
    public class WithdrawController : Controller
    {
        private readonly ICustomerAccountService _customerAccountService;
        private readonly UserManager<AppUser> _userManager;

        public WithdrawController(ICustomerAccountService customerAccountService, UserManager<AppUser> userManager)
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
        public async Task<IActionResult> Index(WithdrawDto dto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            var result = _customerAccountService.Withdraw(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Para çekme başarısız. Yetersiz bakiye veya geçersiz hesap.");
                return View(_customerAccountService.TGetCustomerAccountsList(user!.Id));
            }

            return RedirectToAction("Index", "MyLastProcess");
        }
    }
}
