using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商品基本信息 Model
    /// </summary>
    public class ProductInfoByIDDomain
    {

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 默认图片
        /// </summary>
        public string DefaultPhoto { get; set; }
    }
}
