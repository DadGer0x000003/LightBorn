using System;
using System.Net.Http;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using LightBorn.Preventive;

using HtmlAgilityPack;
using Newtonsoft.Json.Linq;

namespace LightBorn.Scanning
{
    internal sealed class CryptoAddress
    {
        private static readonly HttpClient client = new HttpClient()
        {
            DefaultRequestHeaders =
            {
                { "User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36 GLS/100.10.9939.100" },
            }
        };


        public static void CheckClipboard(string content)
        {
            foreach (string coin in CryptoCurrencyPatterns.Keys)
            {
                if (GetPatten(coin).IsMatch(content))
                {
                    foreach (var abuse in AbuseLookup(content))
                    {
                        string abuseText = string.Format("COIN={0}, TYPE={1},\nADDRESS={2}", coin.ToUpper(), abuse["category"].ToString(), content);
                        Incident.Report(IncidentType.CryptocurrencyThreat, process: abuseText);
                    }
                }
            }
        }

        private static Regex GetPatten(string pattern)
        {
            string p = CryptoCurrencyPatterns[pattern];
            return new Regex("(?:^" + p + "$)");
        }

        /// <summary>
        /// Crypto currency patterns to detect addresses in clipboard
        /// </summary>
        private static readonly Dictionary<string, string> CryptoCurrencyPatterns = new Dictionary<string, string>()
        {
            
            // (?:^(ltc1|[LM])[a-zA-HJ-NP-Z0-9]{26,40}$)
            { "ltc", "(ltc1|[LM])[a-zA-HJ-NP-Z0-9]{26,40}" },

            // (?:^r[0-9a-zA-Z]{24,34}$)
            { "xrp", "r[0-9a-zA-Z]{24,34}" },

            // (?:^(bnb)([a-z0-9]{39})$)
            { "bnb", "(bnb)([a-z0-9]{39})" },
            
            // (?:^[1-9A-HJ-NP-Za-km-z]{44}$)
            { "sol", "[1-9A-HJ-NP-Za-km-z]{44}" },

            // (?:^[A-Z2-7]{58}$)
            { "alg", "[A-Z2-7]{58}" },

            // (?:^4[0-9AB][1-9A-HJ-NP-Za-km-z]{93}$)
            { "xmr", "4[0-9AB][1-9A-HJ-NP-Za-km-z]{93}" },
            
            // (?:^(bc1|[13])[a-zA-HJ-NP-Z0-9]{26,62}$)
            { "btc", "(bc1|[13])[a-zA-HJ-NP-Z0-9]{26,62}" },

            // (?:^((bitcoincash|bchreg|bchtest):)?(q|p)[a-z0-9]{41}$)
            { "bch", "((bitcoincash|bchreg):)?(q|p)[a-z0-9]{41}" },
            
            // (?:^(t1|z[sc])[a-zA-Z0-9]{33,100}$)
            { "zec", "(t1|z[sc])[a-zA-Z0-9]{33,100}" },

            // (?:^X[1-9A-HJ-NP-Za-km-z]{33}$)
            { "dash", "X[1-9A-HJ-NP-Za-km-z]{33}" },
            
            // (?:^A[0-9a-zA-Z]{33}$)
            { "neo", "A[0-9a-zA-Z]{33}" },
            
            // (?:^G[ABCDEFGHIJKLMNOPQRSTUVWXYZ234567]{55}$)
            { "xlm", "G[ABCDEFGHIJKLMNOPQRSTUVWXYZ234567]{55}" },

            // (?:^0x[a-fA-F0-9]{40}$)
            { "eth", "0x[a-fA-F0-9]{40}" },

            // (?:^D{1}[5-9A-HJ-NP-U]{1}[1-9A-HJ-NP-Za-km-z]{32}$)
            { "doge", "D{1}[5-9A-HJ-NP-U]{1}[1-9A-HJ-NP-Za-km-z]{32}" },

            // (?:^T[A-Za-z1-9]{33}$)
            { "trx", "T[A-Za-z1-9]{33}" },

        };

        public static IEnumerable<Dictionary<string, object>> AbuseLookup(string address)
        {
            string url = $"https://www.chainabuse.com/address/{address}";
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string htmlContent = response.Content.ReadAsStringAsync().Result;
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(htmlContent);

                HtmlNode scriptNode = htmlDocument.DocumentNode.SelectSingleNode("//script[@id='__NEXT_DATA__']");
                if (scriptNode != null)
                {
                    JObject data = JObject.Parse(scriptNode.InnerText);
                    JObject initialApolloState = data["props"]?["pageProps"]?["initialApolloState"] as JObject;

                    if (initialApolloState != null)
                    {
                        foreach (var property in initialApolloState.Properties())
                        {
                            if (property.Name.StartsWith("Report:"))
                            {
                                JObject report = (JObject)property.Value;
                                yield return new Dictionary<string, object>
                                {
                                    { "date", report["createdAt"].ToString() },
                                    { "category", report["scamCategory"].ToString() },
                                    { "description", report["description"].ToString() }
                                };
                            }
                        }
                    }
                }
            }
        }

    }
}
