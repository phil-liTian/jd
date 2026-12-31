using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class MallConfigDomain
    {
        public List<string> Keys { get; set; }

        public List<string> Values { get; set; }

        public long MallID { get; set; }

        public MallConfigDomain()
        {
            this.Keys = new List<string>();
            this.Values = new List<string>();            
        }
    }
}
