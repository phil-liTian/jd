using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class StandardTemplateDomain
    {
        public List<StandardTemplate> StandardTemplates { get; set; }

        public int Count { get; set; }

        public StandardTemplateDomain()
        {
            this.StandardTemplates = new List<StandardTemplate>();
        }
    }
}
