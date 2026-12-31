using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 批量定制订单详情
    /// </summary>
    public class BatchCustomOrderRepository : EFRepository<BatchCustomOrder, long>
    {
        public BatchCustomOrderRepository(DbContext context) : base(context)
        { }

        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public int UpdateStatus(BatchCustomOrder order)
        {
            string sql = string.Format(" update `batch_custom_order` set bc_order_status = {0},pay_type={1},pay_time='{2}' where id={3}",
                (int)order.BCOrderStatus, (int)order.PayType, order.PayTime, order.ID);
            return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }

        /// <summary>
        /// 取消未支付订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public int CancelOrder(long uid, string uName, long orderTradeId,int bCOrderStatus)
        {
            string sqlUpdate = "  update `batch_custom_order` set bc_order_status = @BCOrderStatus, updator_id = @uid,updator = @updator,update_time = @updateTime where order_trade_id = @orderTradeID ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@BCOrderStatus",bCOrderStatus),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderTradeID",orderTradeId)
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }
    }
}
