using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    [Authorize]
    public class NewAccountController : Controller
    {
        private readonly ICustomerAccountService _customerAccountService;
        private readonly UserManager<AppUser> _userManager;

        public NewAccountController(ICustomerAccountService customerAccountService, UserManager<AppUser> userManager)
        {
            _customerAccountService = customerAccountService;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CreateAccountDto dto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            dto.AppUserId = user!.Id;

            var result = _customerAccountService.CreateAccount(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Hesap oluşturulamadı. Lütfen tekrar deneyin.");
                return View(dto);
            }

            return RedirectToAction("Index", "AccountListForCopy");
        }
    }
}
