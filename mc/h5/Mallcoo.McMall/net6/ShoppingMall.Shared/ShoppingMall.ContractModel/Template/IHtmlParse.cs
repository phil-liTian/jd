using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Template
{
    public interface IHtmlParse
    {
        string Name { get; set; }

        HtmlResult ToHtmlResult(string html);

        string ToHtml(string html, string id);
    }
}
