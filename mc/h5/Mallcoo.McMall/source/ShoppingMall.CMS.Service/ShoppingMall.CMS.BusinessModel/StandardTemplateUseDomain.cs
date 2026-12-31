using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class StandardTemplateUseDomain
    {
        public List<StandardTemplateUse> StandardTemplateUses { get; set; }
        public List<StandardTemplate> StandardTemplates { get; set; }

        public StandardTemplateUseDomain()
        {
            this.StandardTemplateUses = new List<StandardTemplateUse>();
            this.StandardTemplates = new List<StandardTemplate>();
        }
    }
}
