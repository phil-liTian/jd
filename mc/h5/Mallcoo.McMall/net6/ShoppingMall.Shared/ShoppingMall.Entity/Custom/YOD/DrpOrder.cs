using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 分销订单信息
    /// </summary>
    [Table("drp_customer_order")]
    public class DrpOrder: DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///id
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("project_id")]
        public long MallID { get; set; }


        /// <summary>
        /// 电商交易ID
        /// </summary>
        [Column("trade_id")]
        public long TradeID { get; set; }

        /// <summary>
        /// 分享人ID
        /// </summary>
        [Column("sharer_id")]
        public long ShareID { get; set; }

        /// <summary>
        /// 上级分销员ID
        /// </summary>
        [Column("superior_id")]
        public long SuperiorID { get; set; }

        /// <summary>
        /// 分销员ID
        /// </summary>
        [Column("distributor_id")]
        public long DistributorID { get; set; }

        /// <summary>
        /// 分享人用户类型 
        /// </summary>
        [Column("sharer_type")]
        public int SharerType { get; set; }


        /// <summary>
        /// 类型：1-订货单 | 2-库存返点单 | 3-分销订单 | 4-自提订单 | 7-员工代下单
        /// </summary>
        [Column("order_type")]
        public int OrderType { get; set; }

        /// <summary>
        /// 订货量
        /// </summary>
        [Column("quantity")]
        public int Quantity { get; set; }

        /// <summary>
        /// 分销单单号
        /// </summary>
        [Column("order_nbr")]
        public string OrderNbr { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        [Column("bonus")]
        public decimal Bonus { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Column("order_status")]
        public DrpOrderStatus OrderStatus { get; set; }


        /// <summary>
        ///数据状态
        /// </summary>
        [Column("status")]
        public int Status { get; set; }

        /// <summary>
        /// 订货总金额
        /// </summary>
        [Column("amount")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpOrder()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tradeID"></param>
        /// <param name="shareID"></param>
        /// <param name="superiorID"></param>
        /// <param name="distributorID"></param>
        /// <param name="sharerType"></param>
        /// <param name="orderType"></param>
        public DrpOrder(long mallID, long tradeID, long shareID, long superiorID, long distributorID, int sharerType,int orderType)
        {
            MallID = mallID;
            TradeID = tradeID;
            ShareID = shareID;
            SuperiorID = superiorID;
            DistributorID = distributorID;
            SharerType = sharerType;
            OrderStatus = DrpOrderStatus.Created;
            OrderType = orderType;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = 1;
        }
    }
}
