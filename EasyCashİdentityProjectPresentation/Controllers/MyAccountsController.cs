using EasyCashİdentityProjectDtoLayer.Dtos.AppUserDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EasyCashIdentityProjectPresentation.Controllers
{

    [Authorize]
    public class MyAccountsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        public MyAccountsController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var value = await _userManager.FindByNameAsync(User.Identity!.Name!);
            AppUserEditDto appUserEditDto = new AppUserEditDto
            {
                Name = value!.Name,
                Surname = value!.Surname,
                District = value!.District,
                City = value!.City,
                ImageUrl = value!.ImageUrl,
                Email = value!.Email,
                PhoneNumber = value!.PhoneNumber,
                Password = "",
                ConfirmPassword = ""
            };

            return View(appUserEditDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AppUserEditDto appUserEditDto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);

            user!.PhoneNumber = appUserEditDto.PhoneNumber;
            user.Surname = appUserEditDto.Surname;
            user.City = appUserEditDto.City;
            user.District = appUserEditDto.District;
            user.Name = appUserEditDto.Name;
            user.Email = appUserEditDto.Email;

            if (!string.IsNullOrWhiteSpace(appUserEditDto.Password))
            {
                if (appUserEditDto.Password != appUserEditDto.ConfirmPassword)
                {
                    ModelState.AddModelError("", "Şifre ve şifre tekrarı eşleşmiyor.");
                    return View(appUserEditDto);
                }

                await _userManager.RemovePasswordAsync(user);
                var passwordResult = await _userManager.AddPasswordAsync(user, appUserEditDto.Password!);
                if (!passwordResult.Succeeded)
                {
                    foreach (var error in passwordResult.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(appUserEditDto);
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(appUserEditDto);
        }

    }
}
