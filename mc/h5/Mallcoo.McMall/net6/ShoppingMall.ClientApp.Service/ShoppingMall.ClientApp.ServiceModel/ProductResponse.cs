using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class ProductResponse
    {
        /// <summary>
        /// 商品列表
        /// </summary>
        public List<ProductSModel> ProducList { get; set; }

        ///// <summary>
        ///// 商品详情
        ///// </summary>
        //public ProductSModel ProductDetail { get; set; }

        public int page = 0;
    }

    #region 商品信息 ProductSModel
    /// <summary>
    /// 商品信息
    /// </summary>
    public class ProductSModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public ProductPrepaidType ProductPrepaidType { get; set; }

        /// <summary>
        /// 第三方来源，用于标记是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 商品所属平台
        /// </summary>
        public ProductPlatformEnum ProductPlatform { get; set; }

        /// <summary>
        /// 平台限制 如 ProductPlatform 为1  则表示 1 限制下单人手机号  2 不限制
        /// </summary>
        public PlatformLimitTypeEnum PlatformLimitType { get; set; }

        /// <summary>
        ///集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品来源 商场ID
        /// </summary>
        public long SourceMallID { get; set; }

        /// <summary>
        /// 商品来源商户ID
        /// </summary>
        public long SourceShopID { get; set; }

        #region 商户相关信息

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商品上架数量
        /// </summary>
        public long OnSaleProductCount { get; set; }

        /// <summary>
        /// 补充名称
        /// </summary>
        public string ShopSecondaryName;

        /// <summary>
        /// 商户联系方式
        /// </summary>
        public string ShopPhone { get; set; }

        /// <summary>
        /// 商户地址
        /// </summary>
        public string ShopAddress { get; set; }

        /// <summary>
        /// 商户所在街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 商户所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 商户所在楼层
        /// </summary>
        public long FloorID { get; set; }

        /// <summary>
        /// 商户所在铺位号
        /// </summary>
        public string DoorNo { get; set; }

        #endregion

        /// <summary>
        /// 商品封面图片
        /// </summary>
        public string PhotoDefault { get; set; }

        /// <summary>
        /// 图片集合
        /// </summary>
        public List<PhotoSModel> PhotoList { get; set; }

        /// <summary>
        /// 商品详情是否全屏展示
        /// </summary>
        public bool IsFullScreen { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal? Bonus { get; set; }

        /// <summary>
        /// 商品卖点
        /// </summary>
        public string SellingPoints { get; set; }

        /// <summary>
        /// 库存数（ProductSpec.StoreCount 总和）
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 销售数（ProductSpec.SaleCount 总和）
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 是否 限制购买数量
        /// </summary>
        public bool HasQtyLimit { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int QtyLimit { get; set; }

        /// <summary>
        /// 限购描述
        /// </summary>
        public string QtyLimitDesc { get; set; }
        /// <summary>
        /// 是否 支持退款(Ture：支持，False：不支持)
        /// </summary>
        public bool IsAllowRefund { get; set; }

        /// <summary>
        /// 商品属性
        /// </summary>
        public List<PropertyValueSModel> PropertyValueList { get; set; }

        /// <summary>
        /// 评论的平均分
        /// </summary>
        public double AVGScore { get; set; }

        /// <summary>
        /// 商品规格 及 计费方式
        /// </summary>
        public List<SkuSModel> SkuList { get; set; }

        /// <summary>
        /// 运送方式（Enum.DeliverType）
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 运送方式（1：快递； 2：EMS； 3：平邮 ；4：京东速配; 5： 京东自营）
        /// </summary>
        public List<TransportFormType> TransportFormTypeList { get; set; }

        /// <summary>
        /// 运输模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// 运输发货时间配置
        /// </summary>
        public int SendTime { get; set; }

        /// <summary>
        /// 运输发货时间配置 描述
        /// </summary>
        public string SendDesc { get; set; }

        /// <summary>
        /// 上架状态
        /// </summary>
        public OnSaleStatus OnSaleStatus { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        public ExpensesType ExpensesType { get; set; }

        /// <summary>
        /// 有会员权限限制
        /// </summary>
        public bool HasAuthLimit { get; set; }

        /// <summary>
        /// 会员权限限制描述
        /// </summary>
        public string LimitDesc { get; set; }

        /// <summary>
        /// 商场会员卡权限
        /// </summary>
        public string MallCardLevels { get; set; }

        /// <summary>
        /// 付费会员权限
        /// </summary>
        public string VIPCardLevels { get; set; }

        /// <summary>
        /// 商品折扣信息
        /// </summary>
        public ProductDiscountRateModel ProductDiscountRateModel { get; set; }

        /// <summary>
        /// 商品的优惠 种类
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }

        #region 拼团相关
        /// <summary>
        /// 当前用户参团状态，一般指受邀请进来的用户参团状态判断
        /// </summary>
        public JoinType CurrentJoinType { get; set; }

        /// <summary>
        /// 交易单ID， 用于已参团后直接调整到订单详情页面使用
        /// </summary>
        public long OrderTradeID { get; set; }

        #endregion

        /// <summary>
        /// 商品视频
        /// </summary>
        public string VideoUrl { get; set; }


        /// <summary>
        /// 是否关闭分享
        /// </summary>
        public bool CloseShare { get; set; }

        /// <summary>
        /// 分享配置标题
        /// </summary>
        public string ShareTitle { get; set; }


        /// <summary>
        /// 分享配置图片
        /// </summary>
        public string SharePhoto { get; set; }

        #region 开售提醒相关

        /// <summary>
        /// 商品是否开启开售提醒
        /// </summary>
        public bool IsOpenSaleRemind { get; set; }

        /// <summary>
        /// 开售时间
        /// </summary>
        public DateTime? OnSaleTime { get; set; }

        /// <summary>
        /// 用户是否已开启通知 true表示已开启通知
        /// </summary>
        public bool IsUserSaleRemind { get; set; }
        #endregion

        /// <summary>
        /// 起购数量
        /// </summary>
        public int StartNum { get; set; }

        /// <summary>
        /// 预算相关信息
        /// </summary>
        public List<BudgetSModel> BudgetList { get; set; }

        /// <summary>
        /// 是否隐藏加入购物车 true 表示隐藏 false 不隐藏
        /// </summary>
        public bool HideShoppingCart { get; set; }


        /// <summary>
        /// 0 不打烊 不暂不营业 1 打烊 2 暂不营业
        /// </summary>
        public int CloseType { get; set; }

        /// <summary>
        /// 商品服务标签
        /// </summary>
        public List<ServiceLabel> ServiceLabelList { get; set; }

        /// <summary>
        /// 第三方商品iD
        /// </summary>
        public string ThirdProductID { get; set; }

        /// <summary>
        /// 须知 (抖音商品专属)
        /// </summary>
        public string ProductNotice { get; set; }

        /// <summary>
        /// 保障 (抖音商品专属)
        /// </summary>
        public string SafeguardDesc { get; set; }

        /// <summary>
        /// 抖音码适用商户
        /// </summary>
        public List<TiktokShopModel> TiktokShopList { get; set; }

        /// <summary>
        /// 是否不支持退款退货
        /// </summary>
        public bool NotReFund { get; set; }

        /// <summary>
        /// 不支持退款退货 说明
        /// </summary>
        public string NotReFundTips { get; set; }
    }
    #endregion

    public class TiktokShopModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        public TiktokShopModel()
        {
        }

        public TiktokShopModel(long shopID, string shopName)
        {
            ShopID = shopID;
            ShopName = shopName;
        }
    }

    public class ServiceLabel
    {

        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标签描述
        /// </summary>
        public string Desc { get; set; }

    }

    #region 商品属性 PropertyValueSModel
    /// <summary>
    /// 商品属性 PropertyValueSModel
    /// </summary>
    public class PropertyValueSModel
    {
        /// <summary>
        /// 自增长ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// sku属性编码，例如sku属性编码001，sku属性名称对应颜色，属性编号1001，属性名称白色，属性值#ffffff
        /// </summary>
        public string PropertyID { get; set; }

        /// <summary>
        /// sku属性名称
        /// </summary>
        public string PropertyName { get; set; }

        /// <summary>
        /// 属性名称
        /// </summary>
        public string PropertyValue { get; set; }

        /// <summary>
        /// 颜色属性值
        /// </summary>
        public string PropertyColorValue { get; set; }

        /// <summary>
        /// 是否为颜色
        /// </summary>
        public bool IsColor { get; set; }

        /// <summary>
        /// 属性对应图片地址
        /// </summary>
        public string PropertyImg { get; set; }
    }
    #endregion

    #region 商品规格 及 计费方式 SkuSModel
    /// <summary>
    /// 商品规格 及 计费方式 SkuSModel
    /// </summary>
    public class SkuSModel : ICurSeckill
    {
        public long ID { get; set; }

        /// <summary>
        /// SKU属性值ID，如果出现多种的话就采用英文，号进行分割存储和读取|"2,3" 存的需要排序下
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal SkuPrice { get; set; }


        /// <summary>
        /// 是否为默认规格（true：是默认规格）
        /// </summary>
        public bool isDefault { get; set; }

        /// <summary>
        /// 库存数
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public long QtyLimit { get; set; }

        /// <summary>
        /// 销售数
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 商品规格编码
        /// </summary>
        public string Code { get; set; }

        #region 秒杀相关
        /// <summary>
        /// 是否正在秒杀
        /// </summary>
        public bool IsInSeckill { get; set; }
        /// <summary>
        /// 当前秒杀id
        /// </summary>
        public long SeckillID { get; set; }
        /// <summary>
        /// 当前秒杀开始时间（IsInSeckill=true有效）
        /// </summary>
        public DateTime SeckillBeginTime { get; set; }
        /// <summary>
        /// 当前秒杀结束时间（IsInSeckill=true有效）
        /// </summary>
        public DateTime SeckillEndTime { get; set; }
        /// <summary>
        /// 优惠金额，即节省掉的金额 = MarketPrice - SeckillPrice
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 有没有预告(目前是有秒杀就没预告)
        /// </summary>
        public bool HasSeckillPreview { get; set; }
        /// <summary>
        /// 秒杀预告价
        /// </summary>
        public decimal SeckillPreviewPrice { get; set; }
        /// <summary>
        /// 秒杀预告价
        /// </summary>
        public decimal SeckillPreviewPoints { get; set; }
        /// <summary>
        /// 秒杀预告开始时间
        /// </summary>
        public DateTime SeckillPreviewBeginTime { get; set; }
        /// <summary>
        /// 秒杀预告结束时间
        /// </summary>
        public DateTime SeckillPreviewEndTime { get; set; }

        /// <summary>
        /// 秒杀开始或结束类型
        /// </summary>
        public SeckillTimeType TimeType { get; set; }
        #endregion

        #region 拼团相关
        /// <summary>
        /// 当前拼团类型（0| 当前无拼团(默认) 1|当前正在拼团 2| 当前正在预告 ）
        /// </summary>
        public int OnGroupingType { get; set; }

        /// <summary>
        /// 当前拼团id
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 是否可开团
        /// </summary>
        public bool CanCreateGroup { get; set; }

        /// <summary>
        /// 当前拼团开始时间（OnGroupingType=1或者2时有效）
        /// </summary>
        public DateTime GroupSTime { get; set; }

        /// <summary>
        /// 当前拼团结束时间（OnGroupingType=1或者2时有效）
        /// </summary>
        public DateTime GroupETime { get; set; }

        /// <summary>
        /// 拼团价格
        /// </summary>
        public decimal GroupSalePrice { get; set; }

        /// <summary>
        /// 拼团积分
        /// </summary>
        public decimal GroupPoint { get; set; }

        #endregion

        #region 电子券相关

        /// <summary>
        /// 券投放ID集合，用于电子券商品返回投放ID
        /// </summary>
        public List<long> PutInIDList { get; set; }

        #endregion

        #region 分销相关

        /// <summary>
        /// 当前分销类型（0| 当前无分销(默认) 1|当前正在分销 2| 当前正在预告 ）
        /// </summary>
        public int OnDisType { get; set; }

        /// <summary>
        /// 当前分销活动id
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 分销金额
        /// </summary>
        public decimal DItemAmount { get; set; }
        #endregion

    }
    #endregion

    #region 商品折扣信息 ProductDiscountRateModel
    /// <summary>
    /// 商品折扣信息 ProductDiscountRateModel
    /// </summary>
    public class ProductDiscountRateModel
    {
        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 会员等级折扣信息集合
        /// </summary>
        public List<CardLevelDRConfigModel> CardLevelDRConfigModelList { get; set; }
    }
    #endregion

    #region 会员卡级折扣率配置
    /// <summary>
    /// 会员卡级折扣率配置
    /// </summary>
    public class CardLevelDRConfigModel
    {
        /// <summary>
        /// 会员等级级标识ID
        /// </summary>
        public string CardLevelID { get; set; }

        /// <summary>
        /// 会员等级标识描述
        /// </summary>
        public string CardLevelDesc { get; set; }

        /// <summary>
        /// 折扣率【0.01 - 1，1表示不打折】
        /// </summary>
        public double DiscountRate { get; set; }

        /// <summary>
        /// 会员卡类别【商场基础会员、付费会员】
        /// </summary>
        public MembershipType MembershipType { get; set; }
    }
    #endregion

    #region 优惠类型
    public class PromotionInfo
    {
        public PromotionCatetory PromotionType { get; set; }

        public string PromotionName { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long RefId { get; set; }

        /// <summary>
        /// 适用的商品PropertyValueIds(sku)
        /// </summary>
        public PromotionExtent Extent { get; set; }

        /// <summary>
        /// 可叠加优惠类型-- 仅积分抵现
        /// </summary>
        public List<PromotionCatetory> FoldCatetoryList { get; set; }

    }

    /// <summary>
    /// 优惠适用范围 
    /// </summary>
    public class PromotionExtent
    {
        /// <summary>
        /// 代表所有都满足
        /// </summary>
        public bool IsAll { get; set; }
        /// <summary>
        /// 商品的PropertyValueIds (Sku)
        /// </summary>
        public List<string> PropertyValueIds { get; set; }

        public PromotionExtent()
        {
            IsAll = false;
            PropertyValueIds = new List<string>();
        }
    }
    #endregion

    /// <summary>
    ///满减优惠预算说明
    /// </summary>
    public class BudgetSModel
    {
        /// <summary>
        /// 1 满额立减 2 满件立减
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 预算说明
        /// </summary>
        public string Desc { get; set; }
    }
}
