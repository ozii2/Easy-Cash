using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EasyCashİdentityProjectBusinessLayer.Concrete
{
    public class CurrencyHelper
    {
        public static async Task<(decimal usdBuying, decimal usdSelling, decimal eurBuying, decimal eurSelling)> GetExchangeRatesAsync()
        {
            string url = "https://www.tcmb.gov.tr/kurlar/today.xml";

            using (HttpClient client = new HttpClient())
            {
                var xmlString = await client.GetStringAsync(url);
                var xml = XDocument.Parse(xmlString);

                var usd = xml.Descendants("Currency").First(c => c.Attribute("Kod").Value == "USD");
                var eur = xml.Descendants("Currency").First(c => c.Attribute("Kod").Value == "EUR");

                decimal usdBuying = decimal.Parse(usd.Element("ForexBuying").Value.Replace(".", ","));
                decimal usdSelling = decimal.Parse(usd.Element("ForexSelling").Value.Replace(".", ","));
                decimal eurBuying = decimal.Parse(eur.Element("ForexBuying").Value.Replace(".", ","));
                decimal eurSelling = decimal.Parse(eur.Element("ForexSelling").Value.Replace(".", ","));

                return (usdBuying, usdSelling, eurBuying, eurSelling);
            }
        }
    }
}
