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
        private static readonly HttpClient _httpClient = new HttpClient();

        public static async Task<(decimal usdBuying, decimal usdSelling, decimal eurBuying, decimal eurSelling)> GetExchangeRatesAsync()
        {
            string url = "https://www.tcmb.gov.tr/kurlar/today.xml";

            var xmlString = await _httpClient.GetStringAsync(url);
            var xml = XDocument.Parse(xmlString);

            var usd = xml.Descendants("Currency").First(c => c.Attribute("Kod")!.Value == "USD");
            var eur = xml.Descendants("Currency").First(c => c.Attribute("Kod")!.Value == "EUR");

            decimal usdBuying = ParseRate(usd.Element("ForexBuying")?.Value);
            decimal usdSelling = ParseRate(usd.Element("ForexSelling")?.Value);
            decimal eurBuying = ParseRate(eur.Element("ForexBuying")?.Value);
            decimal eurSelling = ParseRate(eur.Element("ForexSelling")?.Value);

            return (usdBuying, usdSelling, eurBuying, eurSelling);
        }

        private static decimal ParseRate(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;
            return decimal.TryParse(value.Replace(".", ","), out var result) ? result : 0;
        }
    }
}
