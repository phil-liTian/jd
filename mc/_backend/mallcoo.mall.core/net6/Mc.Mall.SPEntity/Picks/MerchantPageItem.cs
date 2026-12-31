using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 电商列表
    /// </summary>
    public class MerchantPageItem : BasePageItem
    {
        /// <summary>
        /// 电商列表构造
        /// </summary>
        public MerchantPageItem()
        {
            PageAsse = PageAsse.Merchant_List;
        }
    }
}
