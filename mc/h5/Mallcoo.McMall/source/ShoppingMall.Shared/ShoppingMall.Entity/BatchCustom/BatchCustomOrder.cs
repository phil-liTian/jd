using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量定制单 订单信息
    /// </summary>
    [Table("batch_custom_order")]
    public class BatchCustomOrder : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("mall_id")]
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 批量订单单号， bco开头
        /// </summary>
        [Column("bc_nbr")]
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        [Column("order_trade_id")]
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 交易单No
        /// </summary>
        [Column("order_trade_no")]
        public string OrderTradeNo { get; set; }

        /// <summary>
        ///下单人ID
        /// </summary>
        [Column("user_id")]
        public long UID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [Column("user_name")]
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        [Column("mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        [Column("card_no")]
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        [Column("card_level")]
        public int CardLevel { get; set; }

        /// <summary>
        /// 会员卡等级名称
        /// </summary>
        [Column("card_title")]
        public string CardTitle { get; set; }

        #region 金额、积分信息

        /// <summary>
        /// 商品总销售金额(由orderDetail.SubTotalPrice汇总)
        /// </summary>
        [Column("total_price")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 总抵扣积分(由orderDetail.SubTotalPoints汇总)
        /// </summary>
        [Column("total_points")]
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 总优惠金额（由orderDetail.DiscountPrice * orderDetail.Quantity汇总）
        /// </summary>
        [Column("total_discount_price")]
        public decimal TotalDiscountPrice { get; set; }

        /// <summary>
        /// 总优惠积分（由orderDetail.DiscountPoints * orderDetail.Quantity汇总）
        /// </summary>
        [Column("total_discount_points")]
        public decimal TotalDiscountPoints { get; set; }

        /// <summary>
        /// 商品总销售金额((商品总销售金额(TotalPrice) - 退款金额(BackTotalPrice))
        /// </summary>
        [Column("total_price2")]
        public decimal TotalPrice2 { get; set; }

        /// <summary>
        /// 退单金额(由orderDetail.BackPrice汇总)
        /// </summary>
        [Column("back_total_price")]
        public decimal BackTotalPrice { get; set; }

        /// <summary>
        /// 总抵扣积分2(总抵扣积分(TotalPoints) - 总退还积分(BackTotalPoints))
        /// </summary>
        [Column("total_points2")]
        public decimal TotalPoints2 { get; set; }

        /// <summary>
        /// 商品退还积分(由orderDetail.BackPoints汇总)
        /// </summary>
        [Column("back_total_points")]
        public decimal BackTotalPoints { get; set; }

        #endregion

        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// 999|线下打款
        /// </summary>
        [Column("pay_type")]
        public PayType PayType { get; set; }

        /// <summary>
        /// 积分抵扣（true：使用了积分抵扣，false：没使用）
        /// </summary>
        [Column("member_pay")]
        public bool MemberPay { get; set; }

        /// <summary>
        /// 批量定制单状态 1| 待支付  2|已支付 3|暂存 4|生成中 5| 已生成订单  97| 生成订单失败 98| 已取消(用户取消)  99 已取消(超时系统取消)
        /// </summary>
        [Column("bc_order_status")]
        public BCOrderStatus BCOrderStatus { get; set; }

        /// <summary>
        /// 线下汇款状态
        /// </summary>
        [Column("remit_status")]
        public RemitStatusEnum RemitStatus { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        [Column("order_process_state")]
        public OrderProcessState OrderProcessState { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [Column("pay_time")]
        public DateTime PayTime { get; set; }

        /// <summary>
        /// 完成时间
        /// </summary>
        [Column("complete_time")]
        public DateTime CompleteTime { get; set; }

        /// <summary>
        /// 合单支付号，是以商户维度合单支付时的单号
        /// </summary>
        [Column("combine_trade_no")]
        public string CombineTradeNo { get; set; }

        /// <summary>
        /// 是否退款中    
        /// true： 退款中
        /// false: 不在退款中
        /// </summary>
        [Column("has_refunding")]
        public bool HasRefunding { get; set; }

        /// <summary>
        /// 是否全额退款 true 已全退款 false 未全部退款
        /// </summary>
        [Column("all_refund")]
        public bool AllRefund { get; set; }

        /// <summary>
        /// 是否消费积分  true 已消费积分 false 未消费积分
        /// </summary>
        [Column("had_consume")]
        public bool HadConsume { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Column("status")]
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [Column("creator_id")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Column("creator")]
        public string Creator { get; set; }
        /// <summary>
        /// 更新者ID
        /// </summary>
        [Column("updator_id")]
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        [Column("updator")]
        public string Updator { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public BatchCustomOrder()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            PayTime = default(DateTime);
            CompleteTime = default(DateTime);
            Status = Mallcoo.Lib.Enum.Status.Normal;

            BCOrderStatus = BCOrderStatus.UnPay;
        }

    }
}
