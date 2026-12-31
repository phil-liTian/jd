using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 商品实体
    /// </summary>
    public class ProductBModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public ProductPrepaidType ProductPrepaidType { get; set; }

        /// <summary>
        /// 第三方来源，用于标记是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        ///集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        ///商品来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }

        /// <summary>
        /// 商品来源商户ID
        /// </summary>
        public long SourceShopID { get; set; }

        /// <summary>
        /// 商品类型ID
        /// </summary>
        public long ProductTypeID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品详情是否全屏展示
        /// </summary>
        public bool IsFullScreen { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string Code { get; set; }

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
        public decimal? Bonus { get; set; }
         
        /// <summary>
        /// 单位（包、件、袋等）
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 商品卖点
        /// </summary>
        public string SellingPoints { get; set; }

        /// <summary>
        /// 库存数（ProductSpec.StoreCount 总和）
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 销量
        /// </summary>
        public long SaleCount { get; set; }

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
        /// 限购类型
        /// </summary>
        public QtyLimitTypeEnum QtyLimitType { get; set; }

        /// <summary>
        /// 起购数量
        /// </summary>
        public int StartNum { get; set; }

        /// <summary>
        /// 周期性限购类型
        /// </summary>
        public PeriodLimitTypeEnum PeriodLimitType { get; set; }

        /// <summary>
        /// 商品所属平台
        /// </summary>
        public ProductPlatformEnum ProductPlatform { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 运送方式（Enum.DeliverType）
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 运输模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// 上架状态
        /// </summary>
        public OnSaleStatus OnSaleStatus { get; set; }

        #region 商品上下架时间设置
        /// <summary>
        /// 商品上架开始时间
        /// </summary>
        public DateTime? PutawayStartTime { get; set; }
        /// <summary>
        /// 销售时间开始前是否隐藏C端展示
        /// </summary>
        public bool BeforeStartTimeHide { get; set; }

        /// <summary>
        /// 商品上架结束时间
        /// </summary>
        public DateTime? PutawayEndTime { get; set; }

        /// <summary>
        /// 销售时间结束后是否隐藏C端展示
        /// </summary>
        public bool OverEndTimeHide { get; set; }


        #endregion

        /// <summary>
        /// 商品属性
        /// </summary>
        public List<PropertyValueBModel> PropertyValueList { get; set; }

        /// <summary>
        /// 商品规格 及 计费方式
        /// </summary>
        public List<SkuBModel> SkuList { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        public ExpensesType? ExpensesType { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 是否关闭分享
        /// </summary>
        public bool CloseShare { get; set; }

        /// <summary>
        /// 分享配置标题
        /// </summary>
        public string ShareTitle { get; set; }


        /// <summary>
        /// 是否开启商品服务标签
        /// </summary>
        public bool OpenServiceLabel { get; set; }

        /// <summary>
        /// 关联商品服务标签ID集合
        /// </summary>
        public List<long> ServiceLabelIdList { get; set; }

        /// <summary>
        /// 抖音码适用商户
        /// </summary>
        public List<TiktokShopBModel> TiktokShopList { get; set; }
    }

    public class TiktokShopBModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        public TiktokShopBModel()
        {
        }

        public TiktokShopBModel(long shopID, string shopName)
        {
            ShopID = shopID;
            ShopName = shopName;
        }
    }

    #region 商品属性
    /// <summary>
    /// 商品属性
    /// </summary>
    public class PropertyValueBModel
    {
        /// <summary>
        /// 自增长ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// sku属性编码，例如sku属性编码001，sku属性名称对应颜色，属性编号1001，属性名称白色，属性值#ffffff
        /// </summary>
        public string PropertyID { get; set; }

        public long _PropertyID { get; set; }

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

    #region 商品规格 及 计费方式
    /// <summary>
    /// 商品规格 及 计费方式 SkuBModel
    /// </summary>
    public class SkuBModel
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

    }
    #endregion
}
