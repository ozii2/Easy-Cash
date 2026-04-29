using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    [Authorize]
    public class SendMoneyController : Controller
    {
        private readonly ICustomerAccountProcessService _customerAccountProcessService;
        private readonly ICustomerAccountService _customerAccountService;
        private readonly UserManager<AppUser> _userManager;

        public SendMoneyController(UserManager<AppUser> userManager, ICustomerAccountProcessService customerAccountProcessService, ICustomerAccountService customerAccountService)
        {
            _userManager = userManager;
            _customerAccountProcessService = customerAccountProcessService;
            _customerAccountService = customerAccountService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string mycurrency)
        {
            ViewBag.Currency = mycurrency ?? "Türk Lirası";
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            var accounts = _customerAccountService.TGetCustomerAccountsList(user!.Id);
            var tlAccount = accounts.FirstOrDefault(x => x.CustomerAccountCurrency == "Türk Lirası");
            ViewBag.Balance = tlAccount?.CustomerAccountBalance ?? 0;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SendMonyForCustomerAccountProcessDto dto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            dto.AppUserId = user!.Id;

            var result = _customerAccountProcessService.TransferMoney(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Transfer başarısız. Alıcı hesap bulunamadı, yetersiz bakiye veya kendi hesabınıza transfer yapamazsınız.");
                ViewBag.Currency = "Türk Lirası";
                var accounts = _customerAccountService.TGetCustomerAccountsList(user!.Id);
                ViewBag.Balance = accounts.FirstOrDefault(x => x.CustomerAccountCurrency == "Türk Lirası")?.CustomerAccountBalance ?? 0;
                return View(dto);
            }

            return RedirectToAction("Index", "MyLastProcess");
        }
    }
}
