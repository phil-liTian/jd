using EntityFramework.Repository;
using Mc.Mall.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 订单交易
    /// </summary>
    public class OrderTradeRepository : EFRepository<OrderTrade, long>
    {
        public OrderTradeRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 获取订单交易列表
        /// </summary>
        /// <param name="oid">OrderID</param>
        /// <returns></returns>
        public IEnumerable<OrderTrade> GetList(long id)
        {
            IEnumerable<OrderTrade> orderTradeList = base.GetList(x => x.ID == id && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));
            orderTradeList = orderTradeList.OrderBy(o => o.ID);

            return orderTradeList;
        }

        /// <summary>
        /// 根据订单交易ids获取订单交易集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IQueryable<OrderTrade> GetListOrderTradeByIds(IEnumerable<long> ids)
        {
            return base.GetList(x => ids.Contains(x.ID) && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));
        }

        /// <summary>
        /// 新增订单交易对象
        /// </summary>
        /// <param name="orderTrade">订单交易实体</param>
        /// <returns></returns>
        public OrderTrade Add(OrderTrade orderTrade)
        {
            return base.Insert(orderTrade);
        }

        /// <summary>
        /// 更新交易单的支付平台交易单ID
        /// </summary>
        /// <param name="id"></param>
        /// <param name="payOrderID"></param>
        /// <returns></returns>
        public int UpdatePayOrderID(long id, string payOrderID)
        {
            string sqlUpdate = string.Format(" update order_trade set PayOrderID = '{0}' where ID = {1} ", payOrderID, id);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 更新订单交易表数据状态
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="orderProcessState">处理状态</param>
        /// <param name="uid">用户ID</param>
        /// <param name="uName">用户名</param>
        /// <param name="payOrderID">支付中心的支付单ID</param>
        /// <returns></returns>
        public int UpdateOrderStatus(long id, long uid, string uName, OrderProcessState orderProcessState, string payOrderID)
        {

            //注：修改条件里有“Updator”列 会有注入的风险
            string sqlUpdate = string.Format(" update order_trade set OrderProcessState = {0},UpdateTime = '{1}',UpdatorID = {2},PayOrderID = '{3}' where ID = {4}   ", (int)orderProcessState, DateTime.Now, uid, payOrderID, id);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 根据Id查询订单交易对象
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public OrderTrade GetOrderTradeById(long id, long mid, long uid)
        {
            return base.Get(x => x.ID == id && x.MallID == mid && x.UID == uid && x.Status == Status.Normal);
        }

        /// <summary>
        /// 取消未支付订单交易
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int CancelOrderTrade(long id, long uid, string uName)
        {
            string sqlUpdate = string.Format(" update order_trade set Status = {0},UpdatorID = {1},Updator = '{2}',UpdateTime = '{3}' where ID = {4} and OrderPayStatus = {5} "
                , (int)Status.Deleted, uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now, id, (int)OrderPayStatus.Unpay);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }



        /// <summary>
        /// 修改订单交易的支付类型
        /// </summary>
        /// <param name="id"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public int UpdatePayType(long id, PayType payType)
        {
            string sqlUpdate = string.Format("update order_trade set PayType={0},UpdateTime='{1}' where ID={2}", (int)payType, DateTime.Now, id);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        ///// <summary>
        ///// 将订单交易表从未支付修改成已支付状态
        ///// </summary>
        ///// <param name="orderTradeNo"></param>
        ///// <param name="payPrice"></param>
        ///// <param name="pt"></param>
        ///// <param name="status"></param>
        ///// <param name="payTradeNo"></param>
        ///// <param name="payDateTime"></param>
        ///// <param name="payStatus"></param>
        ///// <returns></returns>
        //public int UpdateTradeStatus(string orderTradeNo, decimal payPrice, PayType pt, OrderPayStatus payStatus, string payTradeNo, DateTime payDateTime)
        //{
        //    string sql = string.Format("update order_trade set PayPrice={0},PayType={1},OrderPayStatus={2},UpdateTime='{3}',PaymentTradeNo='{4}',PayDateTime = '{5}' where OrderTradeNo='{6}' and OrderPayStatus = {7}",
        //        payPrice, (int)pt, (int)payStatus, DateTime.Now, payTradeNo, payDateTime, orderTradeNo, (int)OrderPayStatus.Unpay);
        //    return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        //}

        /// <summary>
        /// 积分支付
        /// </summary>
        /// <param name="orderTradeNo">订单交易单编号</param>
        /// <param name="payStatus">支付状态</param>
        /// <param name="payDateTime">支付成功时间</param>
        /// <returns></returns>
        public int MemberPayOrderTrade(string orderTradeNo, OrderPayStatus payStatus, DateTime payDateTime)
        {
            string sql = string.Format("update order_trade set MemberPay=true,OrderPayStatus={0},UpdateTime='{1}',PayDateTime = '{2}' " +
                "where OrderTradeNo='{3}' and OrderPayStatus = {4}", (int)payStatus, DateTime.Now, payDateTime, orderTradeNo, (int)OrderPayStatus.Unpay);
            return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }

        ///// <summary>
        ///// 订单交易表支付（会员积分支付）
        ///// </summary>
        ///// <param name="orderTrade"></param>
        ///// <returns></returns>
        //public int PayOrderTrade(OrderTrade orderTrade)
        //{
        //    string sql = string.Format(" update order_trade set PayType = {0},OrderPayStatus = {1},PayDateTime = '{2}',OrderProcessState = {3} where ID = {4} ", orderTrade.PayType, orderTrade.OrderPayStatus,
        //        orderTrade.PayDateTime, orderTrade.OrderProcessState, orderTrade.ID);
        //    return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        //}

    }
}
