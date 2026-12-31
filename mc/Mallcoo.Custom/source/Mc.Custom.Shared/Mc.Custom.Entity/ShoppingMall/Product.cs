using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ShoppingMall
{
    public class Product
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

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
        /// 商品来源
        /// </summary>
        public int ProductSource { get; set; }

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
        /// 是否 限制购买数量
        /// </summary>
        public bool HasQtyLimit { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int QtyLimit { get; set; }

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
        public int DeliverType { get; set; }

        /// <summary>
        /// 商品上架时间
        /// </summary>
        public DateTime? OnSaleTime { get; set; }

        /// <summary>
        /// 上架状态
        /// </summary>
        public int OnSaleStatus { get; set; }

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
        ///  商品类型
        /// </summary>
        public int ProductPrepaidType { get; set; }

        #region 商品上下架时间设置
        /// <summary>
        /// 商品上架开始时间
        /// </summary>
        public DateTime? PutawayStartTime { get; set; }


        /// <summary>
        /// 商品上架结束时间
        /// </summary>
        public DateTime? PutawayEndTime { get; set; }
        #endregion

        /// <summary>
        /// 计费方式
        /// </summary>
        public int? ExpensesType { get; set; }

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

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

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

    }
}
