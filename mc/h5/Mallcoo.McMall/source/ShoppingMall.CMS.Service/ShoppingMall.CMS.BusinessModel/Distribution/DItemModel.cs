using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    public class DItemModel : DistributionItem
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status ShopStatus { get; set; }

        /// <summary>
        /// 商品库
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 是否已经参与
        /// </summary>
        public bool IsJoined { get; set; }

        /// <summary>
        /// 商品完整图片
        /// </summary>
        public string PhotoFullUrl { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string PhotoUrl { get; set; }

    }
}
