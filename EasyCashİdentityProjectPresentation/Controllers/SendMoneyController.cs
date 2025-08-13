using EasyCashİdentityProjectBusinessLayer.Abstract;
using EasyCashİdentityProjectDataAccessLayer.Concrete;
using EasyCashİdentityProjectDtoLayer.Dtos.CustomerAccountProcessDtos;
using EasyCashİdentityProjectEntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    public class SendMoneyController : Controller
    {
        private readonly ICustomerAccountProcessService _customerAccountProcessService;
        private readonly UserManager<AppUser> _userManager;
        public SendMoneyController(UserManager<AppUser> userManager, ICustomerAccountProcessService customerAccountProcessService)
        {
            _userManager = userManager;
            _customerAccountProcessService = customerAccountProcessService;
        }

        [HttpGet] 
        public IActionResult Index(string mycurrency)
        {
            ViewBag.Currency = mycurrency;

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Index(SendMonyForCustomerAccountProcessDto sendMonyForCustomerAccountProcessDto)
        {
            var context = new Context();
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var receiverAccountNumber = context.CustomerAccounts.Where
                (x => x.CustomerAccountNumber == sendMonyForCustomerAccountProcessDto.ReceiverAccountNumber).Select(y => y.CustomerAccountId).FirstOrDefault();

            var senderAccountNumberId = context.CustomerAccounts.Where
                (x => x.AppUserId == user.Id).Where(y => y.CustomerAccountCurrency == "Türk Lirası").Select(z => z.CustomerAccountId).FirstOrDefault();

            //sendMonyForCustomerAccountProcessDto.SenderID = user.Id;
            //sendMonyForCustomerAccountProcessDto.ProcessDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            //sendMonyForCustomerAccountProcessDto.ProcessType = "Havale";
            //sendMonyForCustomerAccountProcessDto.ReceiverID = receiverAccountNumber;

            //var result = _customerAccountProcessService.TransferMoney(sendMonyForCustomerAccountProcessDto);


            var values = new CustomerAccountProcess();
            values.SenderID = senderAccountNumberId;
            values.ProcessDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            values.ProcessType = "Havale";
            values.ReceiverID = receiverAccountNumber;
            values.Amount = sendMonyForCustomerAccountProcessDto.Amount;
            values.Description = sendMonyForCustomerAccountProcessDto.Description;
            _customerAccountProcessService.TInsert(values);

            //context.CustomerAccountProcesses.Add(values);
            //context.SaveChanges();

            return RedirectToAction("Index" , "Deneme");
        }

    }
}
