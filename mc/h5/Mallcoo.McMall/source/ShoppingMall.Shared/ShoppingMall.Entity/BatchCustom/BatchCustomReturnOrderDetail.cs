using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量下单退单明细
    /// </summary>
    [Table("batch_custom_return_order_detail")]
    public class BatchCustomReturnOrderDetail : SqlBaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        [Column("refund_nbr")]
        public string RefundNo { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        [Column("bc_return_oid")]
        public long BCReturnOrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        [Column("bc_order_detail_id")]
        public long BCOrderDetailID { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        [Column("qty")]
        public int Quantity { get; set; }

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
        /// 
        /// </summary>
        public BatchCustomReturnOrderDetail()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="refundNo"></param>
        /// <param name="bCReturnOrderID"></param>
        /// <param name="bCOrderDetailID"></param>
        /// <param name="quantity"></param>
        /// <param name="returnAmount"></param>
        /// <param name="returnBonus"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        public BatchCustomReturnOrderDetail(string refundNo, long bCReturnOrderID, long bCOrderDetailID, int quantity, decimal returnAmount, decimal returnBonus,long uid,string userName)
        {
            RefundNo = refundNo;
            BCReturnOrderID = bCReturnOrderID;
            BCOrderDetailID = bCOrderDetailID;
            Quantity = quantity;
            ReturnAmount = returnAmount;
            ReturnBonus = returnBonus;
            Creator = userName;
            CreatorID = uid;
            Updator = userName;
            UpdatorID = uid;
        }
    }

}
