using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 批量修改第三方商品价格
    /// </summary>
    public class BatchChange3TPPriceRequest
    {
        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 比例
        /// </summary>
        public double Scale { get; set; }
    }
}
