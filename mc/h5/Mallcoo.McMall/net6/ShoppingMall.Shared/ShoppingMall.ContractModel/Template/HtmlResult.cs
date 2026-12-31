using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Template
{
    public class HtmlResult
    {
        public string Name { get; set; }

        public HtmlText HtmlText { get; set; }

        public List<HtmlImage> HtmlImages { get; set; }

        public HtmlResult()
        {
            this.HtmlText = new HtmlText();
            this.HtmlImages = new List<HtmlImage>();
        }
    }
}
