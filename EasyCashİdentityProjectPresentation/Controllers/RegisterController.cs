using EasyCashİdentityProjectDtoLayer.Dtos.AppUserDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using MailKit.Net;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using MimeKit;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectPresentation.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(AppUserRegisterDto appUserRegisterDto)
        {
            if ( ModelState.IsValid)
            {
                Random random = new Random();
                int code = random.Next(100000, 999999); // 6 haneli rastgele sayı üretir
                AppUser appUser = new AppUser()
                {
                    UserName = appUserRegisterDto.Username,
                    Name = appUserRegisterDto.Name,
                    Surname = appUserRegisterDto.Surname,
                    Email = appUserRegisterDto.Email,
                    City = "balıkesir",
                    District = "bigadiç",
                    ImageUrl = "aaa",
                    ConfirmCode = code,

                };
                var result = await _userManager.CreateAsync(appUser, appUserRegisterDto.Password);
                if(result.Succeeded)
                {
                    MimeMessage mimeMessage = new MimeMessage();
                    MailboxAddress mailboxAddressFrom = new MailboxAddress("Easy Cash Admin", "oguzhan1kandemir@gmail.com");
                    MailboxAddress mailboxAddressTo = new MailboxAddress("User" , appUser.Email);

                    mimeMessage.From.Add(mailboxAddressFrom);
                    mimeMessage.To.Add(mailboxAddressTo);
                    
                    var bodyBuilder = new BodyBuilder();
                    bodyBuilder.TextBody = $"Hesabınızı aktifleştirmek için lütfen aşağıdaki kodu kullanın: {code}";
                    mimeMessage.Body = bodyBuilder.ToMessageBody();
                    mimeMessage.Subject = "Easy Cash Activation Code:";

                    SmtpClient client = new SmtpClient();
                    client.Connect("smtp.gmail.com", 587, false);
                    client.Authenticate("oguzhan1kandemir@gmail.com", "npdejlkniizhmdax");
                    client.Send(mimeMessage);
                    client.Disconnect(true);

                    TempData["Mail"]=appUserRegisterDto.Email; //mail adresini tempdata ile saklıyoruz

                    return RedirectToAction("Index", "ConfirmMail");
                }
                else
                {
                    foreach (var item in result.Errors) // result.Errors identity frameworkten gelen hata listesi 
                    {
                        ModelState.AddModelError("", item.Description); //razor viewde hata mesajlarının görünür yapar
                    }   
                }

            }
            return View();


        }
    }
}
//şifre en az 6 karaker - 1 küçük 1 büyük 1 rakam 1 sembol içermeli 
