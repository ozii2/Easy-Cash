using EasyCashİdentityProjectEntityLayer.Concrete;
using EasyCashİdentityProjectPresentation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashİdentityProjectPresentation.Controllers
{
    public class ConfirmMailController : Controller
    {

        private readonly UserManager<AppUser> _userManager;
        public ConfirmMailController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var value = TempData["Mail"];
            ViewBag.v = value;
            //confirmMailViewModel.Mail = value.ToStrSing();

            return View();
        }

        [HttpPost]
         public async Task<IActionResult> Index(ConfirmMailViewModel confirmMailViewModel)
        {
            //var email = TempData["Mail"] as string;
            //TempData["Mail"] = email; // hatalı girşte tekrar kullanılsın
            //ViewBag.v = email;

            //if (string.IsNullOrEmpty(email))
            //{
            //    ModelState.AddModelError("", "Kullanıcı bulunamadı veya e-posta uyuşmuyor.");
            //    return View();
            //}

            var user = await _userManager.FindByEmailAsync(confirmMailViewModel.Mail);
            if (user.ConfirmCode == confirmMailViewModel.ConfirmCode)
            {
                user.EmailConfirmed = true; // email onaylandı
                await _userManager.UpdateAsync(user); 
                return RedirectToAction("Index", "Login");
            }


            return View();
        }



    }
}
