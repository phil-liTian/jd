using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Template
{
    public class HtmlImage : ITemplateEntity
    {
        public string Title { get; set; }

        public string Content { get; set; }

        public string Url { get; set; }

        public string File { get; set; }

        public string Width { get; set; }

        public string Height { get; set; }

        public string Category { get; set; }

        public string CategoryContent { get; set; }

        public long? ProductID { get; set; }
    }
}
