using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 定制订单确认接口返回
    /// </summary>
    [DataContract]
    public class COrderConfirmResponse
    {
        /// <summary>
        /// 商品信息相关
        /// </summary>
        [DataMember(Name = "ol")]
        public List<COrderConfirmProductSModel> OrderConfirmProductList { get; set; }

        /// <summary>
        /// 商品运费模板相关
        /// </summary>
        [DataMember(Name = "fl")]
        public List<OrderConfirmDeliverAllSModel> OrderConfirmDeliverList { get; set; }
        //public Dictionary<long, List<OrderConfirmDeliverBModel>> OrderConfirmDeliverDic { get; set; }

        /// <summary>
        /// 用户收货地址
        /// </summary>
        [DataMember(Name = "addr")]
        public OrderConfirmUserAddressSModel UserAddressModel { get; set; }

        /// <summary>
        /// 订单确认的各种判断存储
        /// </summary>
        [DataMember(Name = "judge")]
        public OrderConfirmJudgeSModel OrderConfirmJudgeSModel { get; set; }

        //所有商品是否全部可自提（true：自提，false：不能自提）
        [DataMember(Name = "isAllSp")]
        public bool isAllStorePickup { get; set; }

        //至少有一个商品支持物流（true：是）
        [DataMember(Name = "isOneExistsLogistics")]
        public bool isOneExistsLogistics { get; set; }

        //来源：1：购物车，否则为商品详情直接进入
        [DataMember(Name = "source")]
        public int Source { get; set; }

        /// <summary>
        /// 优惠列表
        /// </summary>
        [DataMember(Name = "psm")]
        public List<PromotionItemModel> OrderPromotionSModelList { get; set; }

        /// <summary>
        /// 友情提示文案
        /// </summary>
        [DataMember(Name = "remind")]
        public string ReminderText { get; set; }

        /// <summary>
        /// 商场的一些配置
        /// </summary>
        [DataMember(Name = "config")]
        public ConfigResponse Config { get; set; }

        /// <summary>
        /// 商品库存
        /// </summary>
        [DataMember(Name = "stockList")]
        public List<StockDto> ProductStockList { get; set; }

        /// <summary>
        /// 商品限购起购
        /// </summary>
        [DataMember(Name = "limitList")]
        public List<LimitDto> ProductLimitList { get; set; }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        [DataMember(Name = "deliverType")]
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 选择寄存方式唯一标识
        /// </summary>
        [DataMember(Name = "depositUniqueID")]
        public string DepositUniqueID { get; set; }

        /// <summary>
        /// 定制预计总耗时 (天)
        /// </summary>
        [DataMember(Name = "customDays")]
        public int CustomDays { get; set; }

        /// <summary>
        /// 平台佣金比例
        /// </summary>
        [DataMember(Name = "bkgeRate")]
        public decimal BkgeRate { get; set; }

        /// <summary>
        /// 平台服务费比例
        /// </summary>

        [DataMember(Name = "pkgSvcRate")]
        public decimal PkgSvcRate { get; set; }

        /// <summary>
        /// 平台复购佣金比例
        /// </summary>
        [DataMember(Name = "reBkgeRate")]
        public decimal ReBkgeRate { get; set; }

        /// <summary>
        /// 商品活动类型
        /// </summary>
        [DataMember(Name = "actType")]
        public ActTypeEnum ActType { get; set; }


        /// <summary>
        /// 积分兑换比例 1元 比多少积分
        /// </summary>
        [DataMember(Name = "bonusRate")]
        public decimal BonusRate { get; set; }

        /// <summary>
        /// 积分兑换比例 1元 比多少积分
        /// </summary>
        [DataMember(Name = "priceRate")]
        public decimal PriceRate { get; set; }

        /// <summary>
        /// 是否开启线下支付
        /// </summary>
        [DataMember(Name = "openOfflineRemit")]
        public bool OpenOfflineRemit { get; set; }

        /// <summary>
        /// 是否展示优惠券组件
        /// </summary>
        [DataMember(Name = "showCouponModule")]
        public bool ShowCouponModule { get; set; }

        /// <summary>
        /// 是否展示积分抵扣组件
        /// </summary>
        [DataMember(Name = "showIntegralModule")]
        public bool ShowIntegralModule { get; set; }
    }

    /// <summary>
    /// 商品限购起购
    /// </summary>
    public class LimitDto
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 起购数量  如果为0 则表示不限制
        /// </summary>
        public int StartNum { get; set; }

        /// <summary>
        /// 限购 如果为null则表示不限制
        /// </summary>
        public int? Limit { get; set; }
    }

    /// <summary>
    /// 商品库存
    /// </summary>
    public class StockDto
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品规格值
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public long Stock { get; set; }
    }

    /// <summary>
    /// 商品信息相关
    /// </summary>
    [DataContract]
    public class COrderConfirmProductSModel
    {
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
        /// 商户Id
        /// </summary>
        [DataMember(Name = "sid")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        [DataMember(Name = "sName")]
        public string ShopName { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        [DataMember(Name = "cid")]
        public long ChannelID { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        [DataMember(Name = "cName")]
        public string ChannelName { get; set; }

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
        /// 商品发货方式
        /// </summary>
        [DataMember(Name = "dtl")]
        public List<DeliverType> DeliverTypeList { get; set; }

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
        /// 是否支持用户预约配送时间（默认false：不开启）
        /// SBD:Support Booking Delivery
        /// </summary>
        [DataMember(Name = "isSBDTime")]
        public bool IsSBDTime { get; set; }

        /// <summary>
        /// 备用字段1
        /// </summary>
        [DataMember(Name = "backupfield1")]
        public string BackupField1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        [DataMember(Name = "backupfield2")]
        public string BackupField2 { get; set; }


        /// <summary>
        /// 选择属性1 属性值Id
        /// </summary>
        [DataMember(Name = "property1valueid")]
        public long Property1ValueID { get; set; }

        /// <summary>
        /// 选择属性1 名称
        /// </summary>
        [DataMember(Name = "property1name")]
        public string Property1Name { get; set; }

        /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        [DataMember(Name = "property2valueid")]
        public long Property2ValueID { get; set; }

        // /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        [DataMember(Name = "property2name")]
        public string Property2Name { get; set; }

        /// <summary>
        /// 酒标Id
        /// </summary>
        [DataMember(Name = "winelabelid")]
        public long WineLabelID { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        [DataMember(Name = "winelabelname")]
        public string WineLabelName { get; set; }

        /// <summary>
        /// 酒标背景Id
        /// </summary>
        [DataMember(Name = "winelabelbackid")]
        public long WineLabelBackID { get; set; }


        /// <summary>
        /// 寄语配置Id
        /// </summary>
        [DataMember(Name = "winewishid")]
        public long WineWishID { get; set; }

        /// <summary>
        /// 定制文字标题
        /// </summary>
        [DataMember(Name = "wishtitle")]
        public string WishTitle { get; set; }

        /// <summary>
        /// 定制文字标题 字体
        /// </summary>
        [DataMember(Name = "wtfont")]
        public string WTFont { get; set; }

        /// <summary>
        /// 定制文字 寄语文案
        /// </summary>
        [DataMember(Name = "wishcontent")]
        public string WishContent { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        [DataMember(Name = "wcfont")]
        public string WCFont { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        [DataMember(Name = "wcfontsize")]
        public string WCFontSize { get; set; }

        /// <summary>
        /// 定制文字 主题合成图片
        /// </summary>
        [DataMember(Name = "titleimg")]
        public string TitleImg { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        [DataMember(Name = "contentImg")]
        public string ContentImg { get; set; }

        /// <summary>
        /// 商品活动类型
        /// </summary>
        [DataMember(Name = "actType")]
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        [DataMember(Name = "titleId")]
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 主题模板ID
        /// </summary>
        [DataMember(Name = "titleTemplateId")]
        public long TitleTemplateID { get; set; }

        /// <summary>
        /// 寄语横向位置
        /// </summary>
        [DataMember(Name = "wcTextAlign")]
        public string WCTextAlign { get; set; }

        /// <summary>
        /// 寄语垂直位置
        /// </summary>
        [DataMember(Name = "wcVerticalAlign")]
        public string WCVerticalAlign { get; set; }
    }
}
