using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository.Model;
using System.Data.Entity;
using System.Linq.Expressions;

namespace ShoppingMall.Task.Repository
{
    public class OrderRepository : EFRepository<Order, long>
    {
        public OrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 获取OrderForSkuBoughtEventRepModel 列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderTradeId"></param>
        /// <returns></returns>
        public List<OrderForSkuBoughtEventRepModel> GetOrders(Expression<Func<Order, bool>> filterPredicate)
        {
            Expression<Func<Order, OrderForSkuBoughtEventRepModel>> fieldPredicate = x => new OrderForSkuBoughtEventRepModel
            {
                Id = x.ID,
                MallId = x.MallID,
                OrderNo = x.OrderNo,
                PayTime = x.PayTime,
                ShopId = x.ShopID,
                CreateTime = x.CreateTime
            };
            return GetList(filterPredicate, fieldPredicate: fieldPredicate).ToList();
        }

        /// <summary>
        /// 更新订单状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderStatus"></param>
        /// <param name="tpOrderStatus"></param>
        /// <param name="tpOrderStatusMsg"></param>
        public void UpdateOrder(long orderId, OrderStatus orderStatus, ThirdPartyOrderStatus tpOrderStatus, string tpOrderStatusMsg, string updator = "系统")
        {
            var updateSql = "update `order` set OrderStatus=@orderStatus, ThirdPartyOrderStatus=@tpOrderStatus,ThirdPartyOrderStatusMsg=@tpOrderStatusMsg,updatorId=@uid,updateTime=@updateTime,updator=@updator where id=@orderId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",orderId),
                new MySqlParameter("@OrderStatus",(int)orderStatus),
                new MySqlParameter("@tpOrderStatus",(int)tpOrderStatus),
                new MySqlParameter("@tpOrderStatusMsg",tpOrderStatusMsg),
                new MySqlParameter("@uid",0),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }

        /// <summary>
        /// 更新订单 第三方订单状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        public void UpdateOrderForThirdStatus(long orderId, long uid, string userName, ThirdPartyOrderStatus thirdPartyOrderStatus, string condition, string thirdOrderStatusMsg = "")
        {
            string sqlUpdate = "  update `order` set thirdPartyOrderStatus = @thirdPartyOrderStatus,UpdatorID = @uid,Updator = @updator,UpdateTime = @updateTime ";
            if (!string.IsNullOrEmpty(condition))
            {
                sqlUpdate += condition;
            }
            if (!string.IsNullOrWhiteSpace(thirdOrderStatusMsg))
            {
                sqlUpdate += ",ThirdPartyOrderStatusMsg='" + thirdOrderStatusMsg + "'";
            }
            sqlUpdate += " where id = @orderid;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@thirdPartyOrderStatus",(int)thirdPartyOrderStatus),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderid",orderId)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }
        /// <summary>
        /// 更新订单 订单状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        public void UpdateOrderStatus(long orderId, long uid, string userName, ThirdPartyOrderStatus thirdPartyOrderStatus, OrderStatus orderStatus, LogisticsStatus logisticsStatus)
        {
            string sqlUpdate = "  update `order` set orderStatus=@orderStatus,logisticsStatus=@logisticsStatus,thirdPartyOrderStatus = @thirdPartyOrderStatus,orderStatus=@orderStatus,UpdatorID = @uid,Updator = @updator,UpdateTime = @updateTime where id = @orderid  ";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@thirdPartyOrderStatus",(int)thirdPartyOrderStatus),
                new MySqlParameter("@orderStatus",(int)orderStatus),
                new MySqlParameter("@logisticsStatus",(int)logisticsStatus),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderid",orderId)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 订单交易完成
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        public void UpdateOrderComplete(long orderId, long uid, string userName, ThirdPartyOrderStatus thirdPartyOrderStatus, OrderStatus orderStatus, LogisticsStatus logisticsStatus, DateTime receiptTime)
        {
            string sqlUpdate = "  update `order` set orderStatus=@orderStatus,logisticsStatus=@logisticsStatus,thirdPartyOrderStatus = @thirdPartyOrderStatus,orderStatus=@orderStatus,receiptTime=@receiptTime,UpdatorID = @uid,Updator = @updator,UpdateTime = @updateTime where id = @orderid  ";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@thirdPartyOrderStatus",(int)thirdPartyOrderStatus),
                new MySqlParameter("@orderStatus",(int)orderStatus),
                new MySqlParameter("@receiptTime",receiptTime),
                new MySqlParameter("@logisticsStatus",(int)logisticsStatus),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderid",orderId)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }


        /// <summary>
        /// 根据ID获取指定订单信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Order GetByID(long id)
        {
            return Get(x => x.ID == id);
        }

        /// <summary>
        /// 根据编号获取指定订单
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public Order GetByOrderNo(string orderNo)
        {
            return Get(x => x.OrderNo == orderNo);
        }

        /// <summary>
        /// 根据订单ID集合获取指定一批订单集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<Order> GetListByIds(IEnumerable<long> ids)
        {
            return GetList(x => ids.Contains(x.ID)).ToList();
        }

        /// <summary>
        /// 订单受理
        /// </summary>
        /// <param name="order"></param>
        public int OrderAccept(Order order, OrderStatus orderStatus)
        {
            var updateSql = "update `order` set OrderStatus=@orderStatus, updatorId=@uid,updateTime=@updateTime,updator=@updator where id=@orderId and OrderStatus=2";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",order.ID),
                new MySqlParameter("@OrderStatus",(int)orderStatus),
                new MySqlParameter("@uid",0),
                new MySqlParameter("@updator","系统任务"),
                new MySqlParameter("@updateTime",DateTime.Now) };
            return context.Database.ExecuteSqlCommand(updateSql, parms);
        }

        public void OrderSend(Order order)
        {
            var updateSql = "update `order` set OrderStatus=@orderStatus" +
                ",ExpressComCode=@expressComCode,ExpressComName=@expressComName,ExpressNumber=@expressNumber" +
                ",ShipTime=@shipTime,LogisticsStatus=@LogisticsStatus, updatorId=@uid,updateTime=@updateTime,updator=@updator where id=@orderId;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",order.ID),
                new MySqlParameter("@shipTime",order.ShipTime),
                new MySqlParameter("@expressComCode",order.ExpressComCode),
                new MySqlParameter("@expressComName",order.ExpressComName),
                new MySqlParameter("@expressNumber",order.ExpressNumber),
                new MySqlParameter("@OrderStatus",(int)order.OrderStatus),
                new MySqlParameter("@LogisticsStatus",(int)order.LogisticsStatus),
                new MySqlParameter("@uid",order.UpdatorID),
                new MySqlParameter("@updator",order.Updator),
                new MySqlParameter("@updateTime",order.UpdateTime) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }


        /// <summary>
        /// 订单清关
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人</param>
        public void OrderClearance(long orderID, long updateID, string updateName)
        {
            var updateSql = "update `order` set thirdPartyOrderStatus=@thirdPartyOrderStatus, updatorId=@uid,updateTime=@updateTime,updator=@updator where id=@orderId and OrderStatus=2";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",orderID),
                new MySqlParameter("@thirdPartyOrderStatus",(int)ThirdPartyOrderStatus.HKECM_CustomDeliveryInt),
                new MySqlParameter("@uid",updateID),
                new MySqlParameter("@updator",updateName),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }

        /// <summary>
        /// 更新订单IsPayRemaind字段
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="isUnPayRemind"></param>
        public void UpdPayRemaind(long orderId, bool isUnPayRemind)
        {
            var updateSql = "update `order` set IsUnPayRemind=@isUnPayRemind, updatorId=0,updateTime=@updateTime,updator='task-任务' where id=@orderId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",orderId),
                new MySqlParameter("@isUnPayRemind",isUnPayRemind),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }



        /// <summary>
        /// 更新订单收货人明细信息相关字段
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="receiver"></param>
        /// <param name="receiverPhone"></param>
        /// <param name="receiveAddress"></param>
        public void UpdReceiveInfo(long orderId, string receiver, string receiverPhone, string receiveAddress)
        {
            var updateSql = "update `order` set Receiver=@receiver,ReceiverPhone=@receiverPhone,ReceiveAddress=@receiveAddress, updateTime=@updateTime where id=@orderId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",orderId),
                new MySqlParameter("@receiver",receiver),
                new MySqlParameter("@receiverPhone",receiverPhone),
                new MySqlParameter("@receiveAddress",receiveAddress),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }


        /// <summary>
        /// 更新订单上的第三方物流运费
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="receiver"></param>
        /// <param name="receiverPhone"></param>
        /// <param name="receiveAddress"></param>
        public void UpdJdSendPostFee(long orderId, decimal jdSendPostFee)
        {
            var updateSql = "update `order` set JDSendPostFee=@jdSendPostFee, updateTime=@updateTime where id=@orderId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",orderId),
                new MySqlParameter("@jdSendPostFee",jdSendPostFee),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }
    }
}
