using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Tiktok;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品拓展表 存储非核心字段 mongodb
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductExpand : Repository.IEntity.IAutoIncr<long>
    {
        public ProductExpand()
        {
            this.ServiceLabelIdList = new List<long>();
        }

        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 是否开启预设商品销量
        /// </summary>
        public bool OpenedPreSaleCount { get; set; }

        /// <summary>
        /// 预设商品销量
        /// </summary>
        public long PreSaleCount { get; set; }

        /// <summary>
        /// 起购数量
        /// </summary>
        public int StartNum { get; set; }

        /// <summary>
        /// 税率
        /// </summary>
        public decimal Tax { get; set; }

        /// <summary>
        /// 增值税税率
        /// </summary>
        public decimal VATTax { get; set; }

        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string TaxCategoryCode { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string TaxProductCode { get; set; }

        /// <summary>
        /// 是否不开票 true 表示不开票 false 表示开票
        /// </summary>
        public bool BanTax { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReson { get; set; }


        /// <summary>
        /// 商品描述是否全屏展示
        /// </summary>
        public bool IsFullScreen { get; set; }

        /// <summary>
        /// 关联第三方sku  卓悦
        /// </summary>
        public List<ThirdSku> ThirdSkuList { get; set; }

        /// <summary>
        /// 是否开启商品服务标签
        /// </summary>
        public bool OpenServiceLabel { get; set; }

        /// <summary>
        /// 关联商品服务标签ID集合
        /// </summary>
        public List<long> ServiceLabelIdList { get; set; }

        /// <summary>
        /// 第三方商品模板Id
        /// </summary>
        public string ThirdProductTemplateID { get; set; }

        /// <summary>
        /// 第三方商品类型
        /// </summary>
        public string ThirdProductType { get; set; }

        /// <summary>
        /// 是否关闭分享，true表示关闭
        /// </summary>
        public bool CloseShare { get; set; }

        /// <summary>
        /// 仅直播间展示（抖音小程序）
        /// </summary>
        public bool OnlyLiveBroadcast { get; set; }

        /// <summary>
        /// 抖音商品类型 1 团购套餐  11 代金券 ，历史数据为0 则默认 1 
        /// </summary>
        public TiktokProductTypeEnum TiktokProductType { get; set; }

        /// <summary>
        /// 抖音订单结算方式 默认总部结算
        /// </summary>
        public TiktokSettleTypeEnum TiktokSettleType { get; set; } = TiktokSettleTypeEnum.HeadQuarter;

        /// <summary>
        /// 橙券商品充值账号类型
        /// </summary>
        public List<RechargeAccountType> RechargeAccountTypeList { get; set; }

        /// <summary>
        /// 抖音码 可核销商户
        /// </summary>
        public List<long> TiktokShopIdList { get; set; }


        /// <summary>
        /// 抖音码 可核销商户信息
        /// </summary>
        public List<TiktokShop> TiktokShopList { get; set; }

        /// <summary>
        /// 抖音码时效类型 1 固定时段 2 发券后有效期
        /// </summary>
        public int TiktokCodeTimeType { get; set; }

        /// <summary>
        /// 固定时段 起始时间 xxxx-xx-xx 00:00:00
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TiktokCodeSTime { get; set; }

        /// <summary>
        /// 固定时段 结束时间  xxxx-xx-xx 23:59:59
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TiktokCodeETime { get; set; }

        /// <summary>
        /// 发券后有效期 天数，到23:59:59
        /// </summary>
        public int TiktokCodeValidDay { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }

    /// <summary>
    /// 关联第三方sku
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdSku
    {
        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// sku 价格
        /// </summary>
        public decimal SkuPrice { get; set; }

    }


    /// <summary>
    /// 抖音码商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TiktokShop { 
    
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get;set; }
    
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get;set; }

        /// <summary>
        /// 商户logo 
        /// </summary>
        public string Logo { get; set; }

        public TiktokShop()
        {
        }

        public TiktokShop(long shopID, string shopName,string logo)
        {
            ShopID = shopID;
            ShopName = shopName;
            Logo = logo;
        }
    }
}
