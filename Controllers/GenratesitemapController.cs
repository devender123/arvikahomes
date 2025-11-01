
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Xml;
using arvikahomes.IRepository;
using arvikahomes.ModelClass;

namespace GarvThakurAspCore.Controllers
{
    public class GenratesitemapController : Controller
    {
        private readonly IMasterRepository _repository;
        public GenratesitemapController(IMasterRepository repository)
        {
            _repository = repository;
        }




        [Route("/sitemap.xml")]
        public async Task<IActionResult> Index()
        {

            var staticUrls = new List<(string loc, double priority)>
        {
            ("https://vashok.com/", 1.00),
            ("https://vashok.com/our-value", 0.80),
            ("https://vashok.com/news-articles", 0.80),
            ("https://vashok.com/meet-the-team", 0.80),
            ("https://vashok.com/our-founder", 0.80),
            ("https://vashok.com/criminal", 0.80),
            ("https://vashok.com/civil", 0.80),
            ("https://vashok.com/corporate-commercial-law", 0.80),
            ("https://vashok.com/litigation-dispute-resolution", 0.80),
            ("https://vashok.com/taxation-direct-indirect", 0.80),
            ("https://vashok.com/intellectual-property", 0.80),
            ("https://vashok.com/contract-management", 0.80),
            ("https://vashok.com/insolvency-bankruptcy", 0.80),
            ("https://vashok.com/sector-expertise", 0.80),
            ("https://vashok.com/fintech-banking", 0.80),
            ("https://vashok.com/automobile", 0.80),
            ("https://vashok.com/it-ites", 0.80),
            ("https://vashok.com/healthcare", 0.80),
            ("https://vashok.com/infrastructure", 0.80),
            ("https://vashok.com/energy-power", 0.80),
            ("https://vashok.com/fmcg-retail", 0.80),
            ("https://vashok.com/internship", 0.80),
            ("https://vashok.com/retainership", 0.80),
            ("https://vashok.com/contact", 0.80),
            ("https://vashok.com/disclaimer", 0.80)
        };

            // Fetch dynamic URLs from DB/repository
            List<ArticleListsiteMap> dynamicUrls = await _repository.Getsitemapurl();

            var stringBuilder = new StringBuilder();
            using (var writer = XmlWriter.Create(stringBuilder, new XmlWriterSettings { Indent = true }))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");

                // Add static URLs
                foreach (var (loc, priority) in staticUrls)
                {
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", loc);
                    writer.WriteElementString("lastmod", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:sszzz"));
                    writer.WriteElementString("changefreq", "Weekly");
                    writer.WriteElementString("priority", priority.ToString("0.00"));
                    writer.WriteEndElement();
                }


                foreach (var item in dynamicUrls)
                { 
                    if (string.IsNullOrWhiteSpace(item.Url))
                        continue;

                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", "https://vashok.com/" + item.Url);
                    writer.WriteElementString("lastmod", (item.LastModified != default ? item.LastModified : DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:sszzz"));
                    writer.WriteElementString("changefreq", "Weekly");
                    writer.WriteElementString("priority", "0.70");
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }

            Response.ContentType = "application/xml";
            await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(stringBuilder.ToString()));
            return new EmptyResult();
        }
    }

}