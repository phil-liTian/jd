using Mallcoo.Lib.Enum;
using ShoppingMall.Enum.BatchCustom;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量下单退单
    /// </summary>
    [Table("batch_custom_return_order")]
    public class BatchCustomReturnOrder : SqlBaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 退款单号
        /// </summary>
        [Column("refund_nbr")]
        public string RefundNo { get; set; }

        /// <summary>
        /// 支付中心退款单号
        /// </summary>
        [Column("pay_refund_id")]
        public string PayRefundID { get; set; } = "";

        /// <summary>
        /// 第三方退款单号
        /// </summary>
        [Column("transaction_id")]
        public string TransactionId { get; set; } = "";

        /// <summary>
        /// 用户ID
        /// </summary>
        [Column("uid")]
        public long UID { get; set; }

        /// <summary>
        ///批量定制单ID
        /// </summary>
        [Column("bc_oid")]
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量订单单号， bco开头
        /// </summary>
        [Column("bc_nbr")]
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 退款总金额
        /// </summary>
        [Column("return_amount")]
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 退款总积分
        /// </summary>
        [Column("return_bonus")]
        public decimal ReturnBonus { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        [Column("return_reason")]
        public string ReturnReason { get; set; } = "";

        /// <summary>
        /// 退款说明
        /// </summary>
        [Column("return_note")]
        public string ReturnNote { get; set; } = "";

        /// <summary>
        /// 驳回原因
        /// </summary>
        [Column("reject_reason")]
        public string RejectReason { get; set; } = "";

        /// <summary>
        /// 申请时间
        /// </summary>
        [Column("apply_time")]
        public DateTime ApplyTime { get; set; }


        /// <summary>
        /// 审核时间
        /// </summary>
        [Column("check_time")]
        public DateTime? CheckTime { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        [Column("return_status")]
        public BCReturnStatus ReturnStatus { get; set; }

        /// <summary>
        /// 退款完成时间
        /// </summary>
        [Column("complete_time")]
        public DateTime? CompleteTime { get; set; }

        /// <summary>
        /// 取消时间
        /// </summary>
        [Column("cancel_time")]
        public DateTime? CancelTime { get; set; }

        /// <summary>
        /// 驳回时间
        /// </summary>
        [Column("reject_time")]
        public DateTime? RejectTime { get; set; }

        /// <summary>
        /// 支付方式 关联批量订单PayType
        /// </summary>
        [Column("pay_type")]
        public PayType PayType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BatchCustomReturnOrder()
        {
            ApplyTime = DateTime.Now;
            ReturnStatus = BCReturnStatus.Apply;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="uID"></param>
        /// <param name="bCOrderID"></param>
        /// <param name="bCOrderNo"></param>
        public BatchCustomReturnOrder(long mallID, long shopID, long uID, long bCOrderID, string bCOrderNo, long uid, string userName)
        {
            MallID = mallID;
            ShopID = shopID;
            UID = uID;
            BCOrderID = bCOrderID;
            BCOrderNo = bCOrderNo;
            ApplyTime = DateTime.Now;
            ReturnStatus = BCReturnStatus.Apply;
            Creator = userName;
            CreatorID = uid;
            Updator = userName;
            UpdatorID = uid;
        }


    }
}
