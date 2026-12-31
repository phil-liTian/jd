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
    /// 分销单与电商订单关联关系
    /// </summary>
    [Table("drp_shop_order")]
    public class DrpShopOrder : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///id
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        [Column("project_id")]
        public long ProjectID { get; set; }

        /// <summary>
        /// 分销订单ID
        /// </summary>
        [Column("out_order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 电商订单ID
        /// </summary>
        [Column("ref_order_id")]
        public long RefOrderID { get; set; }

        /// <summary>
        /// 下单用户ID
        /// </summary>
        [Column("ref_user_id")]
        public long RefUserID { get; set; }

        /// <summary>
        /// 电商订单单号
        /// </summary>
        [Column("ref_order_nbr")]
        public string RefOrderNbr { get; set; }

        /// <summary>
        /// 订单类型：1-物流订单 | 2-寄存订单
        /// </summary>
        [Column("ref_order_type")]
        public int RefOrderType { get; set; }

        /// <summary>
        /// 订单状态  1 待付款  11 待定制 12 开始定制  2 待发货 3 待收货 4 已完成 5 售后 6 取消 
        /// </summary>
        [Column("order_status")]
        public int OrderStatus { get; set; }

        /// <summary>
        /// 发票状态：0-无 | 1-待开票 | 2-已开票
        /// </summary>
        [Column("invoice_status")]
        public int InvoiceStatus { get; set; }

        /// <summary>
        /// 是否包含售后
        /// </summary>
        [Column("has_sale_service")]
        public bool HasSaleService { get; set; }

        /// <summary>
        /// 发票商户ID
        /// </summary>
        [Column("invoice_shop_id")]
        public long InvoiceShopID { get; set; }

        /// <summary>
        /// 返点时间
        /// </summary>
        [Column("rebate_time")]
        public DateTime RebateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Column("status")]
        public int Status { get; set; }

        /// <summary>
        /// 是否删除，0.未删除，1.已删除
        /// </summary>
        [Column("is_delete")]
        public bool IsDelete { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpShopOrder()
        {
            Status = 1;
            OrderStatus = 1;
        }

       /// <summary>
       /// 
       /// </summary>
       /// <param name="orderID"></param>
       /// <param name="refOrderID"></param>
       /// <param name="refUserID"></param>
       /// <param name="refOrderNbr"></param>
       /// <param name="refOrderType"></param>
       /// <param name="status"></param>
        public DrpShopOrder(long orderID, long refOrderID, long refUserID, string refOrderNbr, int refOrderType, int status)
        {
            OrderID = orderID;
            RefOrderID = refOrderID;
            RefUserID = refUserID;
            RefOrderNbr = refOrderNbr;
            RefOrderType = refOrderType;
            OrderStatus = status;
            Status = 1;
        }

       


    }
}
