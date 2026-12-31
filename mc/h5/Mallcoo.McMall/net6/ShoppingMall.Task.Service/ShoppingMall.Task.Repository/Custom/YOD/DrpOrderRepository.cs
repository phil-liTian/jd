using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 分销订单
    /// </summary>
    public class DrpOrderRepository : EFRepository<DrpOrder, long>
    {
        public DrpOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }

        public int UpdateStatus(UnitOfWork work, long orderID, DrpOrderStatus status, DrpOrderStatus condition)
        {
            string sqlStr = "  update  drp_customer_order,drp_shop_order set drp_customer_order.order_status= @orderStatus ,drp_customer_order.update_time= @now " +
                "where drp_customer_order.id = drp_shop_order.out_order_id and drp_shop_order.ref_order_id=@orderId " +
                "and drp_customer_order.order_status=@condition;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderStatus",(int)status),
                new MySqlParameter("@orderId",orderID),
                new MySqlParameter("@condition",(int)condition),
                new MySqlParameter("@now",DateTime.Now),
           };
            var count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
            return count;
        }

        public int UpdateManyStatus(UnitOfWork work, long orderTradeID, long mallID, DrpOrderStatus status, DrpOrderStatus condition)
        {
            string sqlStr = " update `drp_customer_order` set order_status = @orderStatus,update_time= @now  where trade_id = @orderTradeID and project_id=@mallID and order_status=@condition; ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderStatus",(int)status),
                new MySqlParameter("@orderTradeID",orderTradeID),
                new MySqlParameter("@mallID",mallID),
                new MySqlParameter("@condition",(int)condition),
                new MySqlParameter("@now",DateTime.Now),
           };
            int count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
            return count;
        }

        public int UpdateTrawStatus( UnitOfWork work, long orderTradeID, DrpOrderStatus status)
        {
            string sqlStr = "update  drp_customer_order set order_status= @orderStatus ,update_time= @now" +
                " where  drp_customer_order.trade_id =@orderTradeId and drp_customer_order.order_status!=6;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderStatus",(int)status),
                new MySqlParameter("@orderTradeId",orderTradeID),
                new MySqlParameter("@now",DateTime.Now),
           };
            var count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
            return count;
        }
    }
}
