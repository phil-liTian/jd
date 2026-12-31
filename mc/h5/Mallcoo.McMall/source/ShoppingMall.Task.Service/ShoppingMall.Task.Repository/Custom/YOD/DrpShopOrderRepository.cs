using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 电商订单与分销单的关系
    /// </summary>
    public class DrpShopOrderRepository : EFRepository<DrpShopOrder, long>
    {
        public DrpShopOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }

        public int UpdateManyStatus(UnitOfWork work, long orderTradeID, long mallID, int status, string condition)
        {
            string sqlStr = "update drp_customer_order,drp_shop_order set drp_shop_order.order_status= @orderStatus" +
                " where drp_customer_order.id = drp_shop_order.out_order_id and drp_customer_order.project_id=@mallID " +
                " and drp_customer_order.trade_id = @orderTradeID and (" + condition + ");  ";
            if (status == 5) {
                sqlStr = "update drp_customer_order,drp_shop_order set drp_shop_order.order_status= @orderStatus,drp_shop_order.has_sale_service= 5 " +
               " where drp_customer_order.id = drp_shop_order.out_order_id and drp_customer_order.project_id=@mallID " +
               " and drp_customer_order.trade_id = @orderTradeID and (" + condition + ");  ";
            }
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderStatus",status),
                new MySqlParameter("@orderTradeID",orderTradeID),
                new MySqlParameter("@mallID",mallID),
           };
            int count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
            return count;
        }

        public int UpdateStatus(UnitOfWork work, long orderID, int status, string condition)
        {
            string sqlStr = "update `drp_shop_order` set order_status = @orderStatus  where ref_order_id = @orderId and (" + condition + ");";
            if (status == 5) {
                sqlStr = "update `drp_shop_order` set order_status = @orderStatus ,has_sale_service=1  where ref_order_id = @orderId and (" + condition + ");";
            }
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderStatus",status),
                new MySqlParameter("@orderId",orderID),
           };
            var count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
            return count;
        }

        /// <summary>
        /// 更新订单的返点时间
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderID"></param>
        /// <param name="rebateTime"></param>
        public void UpdateRebateTime(UnitOfWork work, long orderID, DateTime rebateTime)
         {
            string sqlStr = "update `drp_shop_order` set rebate_time = @rebateTime  where ref_order_id = @orderId ;";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@rebateTime",rebateTime),
                new MySqlParameter("@orderId",orderID),
           };
            var count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
        }

        /// <summary>
        /// 更新分销订单发票状态
        /// </summary>
        /// <param name="work"></param>
        /// <param name="invoiceStatus"></param>
        /// <param name="invoiceShopID"></param>
        public void UpdateInvoice(UnitOfWork work, long orderID, int invoiceStatus, long invoiceShopID)
        {
            string sqlStr = "update `drp_shop_order` set invoice_status = @invoiceStatus, invoice_shop_id = @invoiceShopID  where ref_order_id = @orderID ;";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderID",orderID),
                new MySqlParameter("@invoiceStatus",invoiceStatus),
                new MySqlParameter("@invoiceShopID",invoiceShopID),
           };
            var count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
        }
    }
}
