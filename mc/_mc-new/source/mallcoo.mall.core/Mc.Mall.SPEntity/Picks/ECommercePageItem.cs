using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 电商推广
    /// </summary>
    public class ECommercePageItem : BasePageItem
    {
        public ECommercePageItem()
        {
            PageAsse = PageAsse.UC_ECommerce;
        }
    }
}
