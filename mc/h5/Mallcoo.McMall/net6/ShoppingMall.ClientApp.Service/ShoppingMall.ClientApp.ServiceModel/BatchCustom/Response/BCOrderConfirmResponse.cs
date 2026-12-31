using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 批量定制订单确认接口返回
    /// </summary>
    [DataContract]
    public class BCOrderConfirmResponse
    {
        /// <summary>
        /// 商品信息相关
        /// </summary>
        [DataMember(Name = "ol")]
        public List<BCOrderConfirmProductSModel> OrderConfirmProductList { get; set; }

        /// <summary>
        /// 商场的一些配置
        /// </summary>
        [DataMember(Name = "config")]
        public ConfigResponse Config { get; set; }

        /// <summary>
        /// 定制预计总耗时 (天)
        /// </summary>
        [DataMember(Name = "customDays")]
        public int CustomDays { get; set; }

        ///// <summary>
        ///// 积分兑换比例 1元 比多少积分
        ///// </summary>
        //[DataMember(Name = "bonusRate")]
        //public decimal BonusRate { get; set; }

        ///// <summary>
        ///// 积分兑换比例 1元 比多少积分
        ///// </summary>
        //[DataMember(Name = "priceRate")]
        //public decimal PriceRate { get; set; }

        /// <summary>
        /// 是否开启线下支付
        /// </summary>
        [DataMember(Name = "openOfflineRemit")]
        public bool OpenOfflineRemit { get; set; }

        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public DateTime ServerCurrentTime { get; set; }

    }


    /// <summary>
    /// 商品信息相关
    /// </summary>
    [DataContract]
    public class BCOrderConfirmProductSModel
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        [DataMember(Name = "sid")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商品封面图片
        /// </summary>
        [DataMember(Name = "img")]
        public string ProductImage { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        [DataMember(Name = "iid")]
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [DataMember(Name = "iName")]
        public string ProductName { get; set; }

        /// <summary>
        /// 商品规格Id
        /// </summary>
        [DataMember(Name = "skuId")]
        public long ProductSpecID { get; set; }

        /// <summary>
        /// 商品规格值
        /// </summary>
        [DataMember(Name = "proIds")]
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品规格说明
        /// </summary>
        [DataMember(Name = "proNames")]
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        [DataMember(Name = "qua")]
        public int Quantity { get; set; }

        /// <summary>
        /// 商品售价
        /// </summary>
        [DataMember(Name = "p")]
        public decimal ProductSpecPrice { get; set; }

        /// <summary>
        /// 商品积分
        /// </summary>
        [DataMember(Name = "b")]
        public decimal ProductSpecBonus { get; set; }

        /// <summary>
        /// sku销售价(ProductSpecExpenses.SumPrice)
        /// </summary>
        [DataMember(Name = "sp")]
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 划线价
        /// </summary>
        [DataMember(Name = "mp")]
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        [DataMember(Name = "et")]
        public ExpensesType? ExpensesType { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        [DataMember(Name = "opencld")]
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 商品折扣后的售价
        /// </summary>
        [DataMember(Name = "p2")]
        public decimal ProductSpecPrice2 { get; set; }

        /// <summary>
        /// 商品折扣后的积分
        /// </summary>
        [DataMember(Name = "b2")]
        public decimal ProductSpecBonus2 { get; set; }

        /// <summary>
        /// 商品售价优惠金额【ProductSpecPrice - ProductSpecPrice2】
        /// </summary>
        [DataMember(Name = "dprice")]
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 商品售价优惠积分【ProductSpecBonus - ProductSpecBonus2】
        /// </summary>
        [DataMember(Name = "dbonus")]
        public decimal DiscountBonus { get; set; }

        /// <summary>
        /// 单售卖折扣率
        /// </summary>
        [DataMember(Name = "drate")]
        public double DiscountRate { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public long Stock { get; set; }
    }
}
