using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class StandardTemplateSearch
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public string Name { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public StandardTemplateSearch()
        {
            this.PageSize = 10;
        }
    }
}
