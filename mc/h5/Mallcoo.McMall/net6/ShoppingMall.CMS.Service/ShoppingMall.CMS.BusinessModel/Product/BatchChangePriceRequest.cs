using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 批量修改公共商品价格
    /// </summary>
    public class BatchChangePriceRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 比例
        /// </summary>
        public double Scale { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public  ScaleType ScaleType { get; set; }
    }
}
