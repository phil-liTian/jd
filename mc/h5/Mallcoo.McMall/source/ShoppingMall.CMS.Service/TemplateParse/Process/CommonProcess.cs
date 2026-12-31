using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template;

namespace TemplateParse
{
    public class CommonProcess
    {
        public string Name { get; set; }


        public HtmlResult ToHtmlResult(string html)
        {
            HtmlResult result = new HtmlResult() { Name = this.Name };
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);
            result.HtmlText.Title = doc.ToNodeByClass("div", "title").InnerText.Trim();
            var images = doc.ToNodesByTag("img");
            foreach (var image in images)
            {
                var productid = Convert.ToInt64(image.GetAttributeValue("productid", "0").Trim());
                if (productid > 0)
                {
                    result.HtmlImages.Add(new HtmlImage()
                    {
                        Url = image.GetAttributeValue("src", "").Trim(),
                        File = image.GetAttributeValue("srcvalue", "").Trim(),
                        Content = image.GetAttributeValue("data-content", "").Trim(),
                        Title = image.GetAttributeValue("data-title", "").Trim(),
                        Height = image.GetAttributeValue("data-height", "").Trim(),
                        Width = image.GetAttributeValue("data-width", "").Trim(),
                        CategoryContent = image.GetAttributeValue("data-categorycontent", "").Trim(),
                        Category = image.GetAttributeValue("data-category", "").Trim(),
                        ProductID = productid,
                    });
                }
                else
                {
                    result.HtmlImages.Add(new HtmlImage()
                    {
                        Url = image.GetAttributeValue("src", "").Trim(),
                        File = image.GetAttributeValue("srcvalue", "").Trim(),
                        Content = image.GetAttributeValue("data-content", "").Trim(),
                        Title = image.GetAttributeValue("data-title", "").Trim(),
                        Height = image.GetAttributeValue("data-height", "").Trim(),
                        Width = image.GetAttributeValue("data-width", "").Trim(),
                        CategoryContent = image.GetAttributeValue("data-categorycontent", "").Trim(),
                        Category = image.GetAttributeValue("data-category", "").Trim(),
                    });
                }
            }
            return result;
        }

        public string ToHtml(string html, string id)
        {
            html = html.Replace("current", "").Replace("datadbid", id);
            return html;
        }
    }
}
