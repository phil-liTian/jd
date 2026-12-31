using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using EntityFramework.Repository;
using System.Data.Entity;
using ShoppingMall.Enum;
using Mallcoo.Lib.Enum;
using System.Linq.Expressions;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using ShoppingMall.ClientApp.Repository.DTO;
using System.Threading.Tasks;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.ClientApp.Repository.BatchCustom
{
    /// <summary>
    /// 订单
    /// </summary>
    public class BatchCustomOrderRepository : EFRepository<BatchCustomOrder, long>
    {
        public BatchCustomOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 新增订单
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns>新增后的订单实体</returns>
        public BatchCustomOrder Add(BatchCustomOrder order)
        {
            return base.Insert(order);
        }

        /// <summary>
        /// 更新订单数据状态（批量且一条一条更新）
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <param name="orderProcessState">订单处理状态</param>
        public int UpdateRemitStatus(long mallId, long orderTradeId,long uid, string uName, RemitStatusEnum remitStatus)
        {
            string sqlUpdate = "  update `batch_custom_order` set remit_status = @remitStatus, updator_id = @uid,updator = @updator,update_time = @updateTime" +
                " where mall_id=@mallId and user_id = @uid and order_trade_id = @orderTradeID ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@remitStatus",(int)remitStatus),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",uName),
                new MySqlParameter("@mallId",mallId),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderTradeID",orderTradeId)
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 更新订单数据关联的combine_trade_no数据
        /// </summary>
        /// <param name="orderTupList"></param>
        /// <returns></returns>
        public int UpdateCombineTradeNo(List<Tuple<long, string>> orderTupList)
        {
            int excuteCount = 0;
            foreach (var tup in orderTupList)
            {
                string sqlUpdate = string.Format("update `batch_custom_order` set combine_trade_no='{0}' where id = {1} ", tup.Item2, tup.Item1);
                var resCount = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
                excuteCount += resCount;
            }
            return excuteCount;
        }

        /// <summary>
        /// 更新订单数据状态（批量且一条一条更新）
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <param name="orderProcessState">订单处理状态</param>
        public int UpdateOrderStatus(long orderId, OrderProcessState orderProcessState, PayType payType)
        {
            string sqlUpdate = string.Format("update `batch_custom_order` set order_process_state = {0} where id = {1} ", orderProcessState, orderId);
            if (payType == PayType.OfflineRemit)
            {
                sqlUpdate = string.Format("update `batch_custom_order` set order_process_state = {0}, remit_status=1 where id = {1} ", orderProcessState, orderId);
            }

            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }


        /// <summary>
        /// 将订单从未支付变更为已支付
        /// </summary>
        /// <param name="payTime"></param>
        /// <param name="orderId"></param>
        /// <param name="orderStatus"></param>
        /// <returns></returns>
        public int PayOrder(DateTime payTime, long orderId, BCOrderStatus orderStatus)
        {
            string sql = string.Format(" update `batch_custom_order` set bc_order_status = {0},pay_time='{1}' where id={2}"
                ,(int)orderStatus, payTime, orderId);
            return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }

        /// <summary>
        /// 我的订单列表
        /// </summary>
        /// <param name="expression">查询条件</param>
        /// <param name="pi">当前页码</param>
        /// <param name="ps">每页显示条数</param>
        /// <returns></returns>
        public IQueryable<BatchCustomOrder> GetListPage(Expression<Func<BatchCustomOrder, bool>> expression, int pi, int ps)
        {
            return base.GetList(expression, readPreference: ReadPreference.Secondary).OrderByDescending(x => x.ID).Skip((pi - 1) * ps).Take(ps);
        }

        /// <summary>
        /// 取消未支付订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public int CancelOrder(long uid, string uName, long orderTradeId)
        {
            string sqlUpdate = "  update `batch_custom_order` set bc_order_status = @BCOrderStatus, updator_id = @uid,updator = @updator,update_time = @updateTime where user_id = @uid and order_trade_id = @orderTradeID ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@BCOrderStatus",(int)BCOrderStatus.CancelByUser),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderTradeID",orderTradeId)
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

    }
}
