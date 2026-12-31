using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 电子商城 商品信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Product : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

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
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 商品来源,用户标记是公共商品库商品，还是商场自建商品
        /// </summary>
        public ProductSource ProductSource { get; set; }

        /// <summary>
        /// 第三方来源，用于标记是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 商品品类ID
        /// </summary>
        public long ProductTypeID { get; set; }

        /// <summary>
        /// 品牌ID 不使用
        /// </summary>
        public long BrandID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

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

        ///// <summary>
        ///// 折扣（八折 => 80）
        ///// </summary>
        //public double Discount { get; set; }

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
        /// 销量（ProductSpec.SaleCount 总和）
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
        /// 周期性限购类型
        /// </summary>
        public PeriodLimitTypeEnum PeriodLimitType { get; set; }

        /// <summary>
        /// 限购类型
        /// </summary>
        public QtyLimitTypeEnum QtyLimitType {get;set;}

        /// <summary>
        /// 运输模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// 是否 需要预约
        /// </summary>
        public bool IsNeedBooking { get; set; }

        /// <summary>
        /// 是否 支持退款(Ture：支持，False：不支持)
        /// </summary>
        public bool IsAllowRefund { get; set; }

        /// <summary>
        /// 退款有效期（天数）
        /// </summary>
        public long? RefundDays { get; set; }

        /// <summary>
        /// 提货券有效期
        /// </summary>
        public long? CouponValidityDays { get; set; }

        /// <summary>
        /// 运送方式（Enum.DeliverType）
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 商品上架时间
        /// </summary>
        public DateTime? OnSaleTime { get; set; }

        /// <summary>
        /// 商品上架申请驳回时间
        /// </summary>
        public DateTime? RejctOnSaleTime { get; set; }


        /// <summary>
        /// 上架状态
        /// </summary>
        public OnSaleStatus OnSaleStatus { get; set; }

        ///// <summary>
        ///// 推荐权重
        ///// </summary>
        //public int SortWeight { get; set; }

        /// <summary>
        /// 备用字段1
        /// </summary>
        public string Remark1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public string Remark2 { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 商场排序
        /// </summary>
        public int RankByMall { get; set; }
        
        /// <summary>
        ///  商品类型
        /// </summary>
        public ProductPrepaidType ProductPrepaidType { get; set; }

        /// <summary>
        /// 商品所属平台
        /// </summary>
        public ProductPlatformEnum ProductPlatform { get; set; }

        /// <summary>
        /// 平台限制 如 ProductPlatform 为1  则表示 1 限制下单人手机号  2 不限制
        /// </summary>
        public PlatformLimitTypeEnum PlatformLimitType { get; set; }

        #region 自动开售时间设置
        /// <summary>
        /// 销售开始时间
        /// </summary>
        public DateTime? PutawayStartTime { get; set; }

        /// <summary>
        /// 销售时间开始前是否隐藏C端展示
        /// </summary>
        public bool BeforeStartTimeHide { get; set; }

        /// <summary>
        ///销售结束时间
        /// </summary>
        public DateTime? PutawayEndTime { get; set; }

        /// <summary>
        /// 销售时间结束后是否隐藏C端展示
        /// </summary>
        public bool OverEndTimeHide { get; set; }
        #endregion

        /// <summary>
        /// 计费方式
        /// </summary>
        public ExpensesType ExpensesType { get; set; }

        /// <summary>
        /// 是否需要填写清关信息
        /// </summary>
        public bool HasCustomClear { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 是否支持用户预约配送时间（默认false：不开启）
        /// SBD:Support Booking Delivery
        /// </summary>
        public bool IsSBDTime { get; set; }

        /// <summary>
        /// 仓库编码（目前是京东国际（海库）在用）
        /// </summary>
        public string WarehouseCode { get; set; } = "";

        /// <summary>
        /// 打包费 （如果用户购买多件，则按件累计包装费，为空或输入0元则不计包装费）
        /// </summary>
        public decimal ParkingFee { get; set; } = 0;

        /// <summary>
        ///  成本价格、历史字段无意义
        /// </summary>
        public decimal CostPrice { get;set; } = 0;

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public Product()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mc.Mall.Enum.Status.Normal;

            IsNeedBooking = false;
            IsAllowRefund = false;
            OnSaleStatus = OnSaleStatus.Offline;
            DeliverTemplateID = 0;//支持后期运费模板可以不选择的情况        
            ExpensesType = Enum.ExpensesType.Cash;
        }
    }
}
