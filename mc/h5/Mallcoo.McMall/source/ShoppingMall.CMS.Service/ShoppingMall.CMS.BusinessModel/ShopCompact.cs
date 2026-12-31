using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商户信息
    /// </summary>
    public class ShopCompact
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public long MallID { get; set; }

        public string MallName { get; set; }

        public string ShopCode { get; set; }
    }
}
