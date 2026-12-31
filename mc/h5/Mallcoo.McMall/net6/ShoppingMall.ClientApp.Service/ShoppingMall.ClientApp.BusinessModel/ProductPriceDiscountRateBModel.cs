using ShoppingMall.Entity.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 商品总的折扣优惠价格计算
    /// </summary>
    public class ProductPriceDiscountRateBModel
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品配置的售价
        /// </summary>
        public decimal ProductSpecPrice { get; set; }

        /// <summary>
        /// 商品配置的积分
        /// </summary>
        public decimal ProductSpecBonus { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 商品折扣后的售价
        /// </summary>
        public decimal ProductSpecPrice2 { get; set; }

        /// <summary>
        /// 商品折扣后的积分
        /// </summary>
        public decimal ProductSpecBonus2 { get; set; }

        /// <summary>
        /// 商品售价优惠金额【ProductSpecPrice - ProductSpecPrice2】
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 商品售价优惠积分【ProductSpecBonus - ProductSpecBonus2】
        /// </summary>
        public decimal DiscountBonus { get; set; }

        /// <summary>
        /// 此商品实际使用的折扣配置
        /// </summary>
        public CardLevelDRConfig CardLevelDRConfig { get; set; }
    }
}
