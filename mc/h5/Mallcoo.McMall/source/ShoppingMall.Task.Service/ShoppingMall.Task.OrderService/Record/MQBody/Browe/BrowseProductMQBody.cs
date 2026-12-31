using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Record
{
    public class BrowseProductMQBody: BaseBrowseMQBody
    {
        /// <summary>
        /// 分享人Id
        /// </summary>
        public long ShareUID { get; set; }

        /// <summary>
        /// uid 
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品SKU Id
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 分享来源 1普通分享 2海报分享
        /// </summary>
        public ShareSourceType ShareSource { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime OccurTime { get; set; }
    }
}
