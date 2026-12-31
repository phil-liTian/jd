using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.YTG.Response
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class YtgGetProductListModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 是否会员专享
        /// </summary>
        public bool OnlyMember { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商品卖点
        /// </summary>
        public string SellingPoints { get; set; }

        /// <summary>
        /// 商品需支付金额
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 商品需支付积分
        /// </summary>
        public decimal Points { get; set; }
    }
}
