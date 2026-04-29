using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDtoLayer.Dtos.ElectricBillDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    [Authorize]
    public class ElectricBillController : Controller
    {
        private readonly IElectricBillService _electricBillService;
        private readonly ICustomerAccountService _customerAccountService;
        private readonly UserManager<AppUser> _userManager;

        public ElectricBillController(IElectricBillService electricBillService, ICustomerAccountService customerAccountService, UserManager<AppUser> userManager)
        {
            _electricBillService = electricBillService;
            _customerAccountService = customerAccountService;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PayBill(PayElectricBillDto dto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            var (success, errorMessage) = _electricBillService.PayBill(dto, user!.Id);

            if (!success)
            {
                ModelState.AddModelError("", errorMessage ?? "Bilinmeyen hata.");
                return View("Index");
            }

            TempData["Success"] = "Fatura başarıyla ödendi.";
            return RedirectToAction("Index", "MyLastProcess");
        }
    }
}
