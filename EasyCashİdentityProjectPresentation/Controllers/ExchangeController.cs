using EasyCashİdentityProjectBusinessLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    [Authorize]
    public class ExchangeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            try
            {
                var (usdBuying, usdSelling, eurBuying, eurSelling) = await CurrencyHelper.GetExchangeRatesAsync();

                ViewBag.usdBuying = usdBuying;
                ViewBag.usdSelling = usdSelling;
                ViewBag.eurBuying = eurBuying;
                ViewBag.eurSelling = eurSelling;
                ViewBag.eurUsdRate = usdBuying > 0 ? Math.Round(eurBuying / usdBuying, 4) : 0;
            }
            catch
            {
                ViewBag.Error = "Döviz kurları şu an alınamıyor. Lütfen daha sonra tekrar deneyin.";
            }

            return View();
        }
    }
}
