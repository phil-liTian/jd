using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Model
{
    public class TiktokOrderVerifyBaseModel
    {
        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal OrderPrice { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string ProductPhoto { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 可用时段
        /// </summary>
        public string AvailablePeriod { get; set; }

        /// <summary>
        /// 核销门店
        /// </summary>
        public string VerifyShop { get; set; }
    }
}
