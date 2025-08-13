using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Linq;

namespace EasyCashIdentityProjectPresentation.Controllers
{
    public class ExchangeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            string url = "https://www.tcmb.gov.tr/kurlar/today.xml";

            using (HttpClient client = new HttpClient())
            {
                var xmlString = await client.GetStringAsync(url);
                var xml = XDocument.Parse(xmlString);

                var usd = xml.Descendants("Currency").First(c => c.Attribute("Kod").Value == "USD");
                var eur = xml.Descendants("Currency").First(c => c.Attribute("Kod").Value == "EUR");
                var sterlin = xml.Descendants("Currency").First(c => c.Attribute("Kod").Value == "GBP");

                decimal usdBuying = decimal.Parse(usd.Element("ForexBuying").Value.Replace(".", ","));
                decimal usdSelling = decimal.Parse(usd.Element("ForexSelling").Value.Replace(".", ","));
                decimal eurBuying = decimal.Parse(eur.Element("ForexBuying").Value.Replace(".", ","));
                decimal eurSelling = decimal.Parse(eur.Element("ForexSelling").Value.Replace(".", ","));
                decimal sterlinBuying = decimal.Parse(sterlin.Element("ForexBuying").Value.Replace(".", ","));

                decimal eurUsdRate = Math.Round(eurBuying / usdBuying, 4);

                // ViewBag'a aktar
                ViewBag.usdBuying = usdBuying;
                ViewBag.eurBuying = eurBuying;
                ViewBag.sterlinBuying = sterlinBuying;
                ViewBag.eurUsdRate = eurUsdRate;


                return View(); // Views/Exchange/Index.cshtml dosyasını döndürür
            }
        }
    }
}
