using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商场信息
    /// </summary>
    public class MallCompact
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string MallLogo { get; set; }
    }
}
