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

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderRepository : EFRepository<Order, long>
    {

        private readonly Expression<Func<Order, OrderRepModel>> fieldPredicate = t => new OrderRepModel
        {
            ID = t.ID,
            OrderNo=t.OrderNo,
            OrderTradeID=t.OrderTradeID,
            OrderTradeNo=t.OrderTradeNo,
            TradeRebateNo=t.TradeRebateNo,
            IsAllRefund=t.IsAllRefund,
            IsRefund=t.IsRefund,
            IsRefunding=t.IsRefunding,
            ShopID=t.ShopID,
            MallID=t.MallID,
            CreateTime=t.CreateTime,
            OrderStatus=t.OrderStatus
        };

        public OrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        #region 获取用户订单列表
        /// <summary>
        /// 获取用户订单列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="orderType">查询状态：(0:全部，1：待付款，2：待发货，3：待收货，4：已收货, 5：待评价，6：退款，7：已完成)</param>
        /// <param name="orderPayStatus">支付状态</param>
        /// <param name="logisticsStatus">物流状态</param>
        /// <param name="orderStatus">订单状态</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public IEnumerable<Order> GetList(long? uid, long? mid, OrderPayStatus? orderPayStatus,
            LogisticsStatus? logisticsStatus, OrderStatus? orderStatus, int pi = 0, int ps = 10)
        {
            IEnumerable<Order> orderListMogoCursor = base.GetList(x => x.MallID == mid && x.UID == uid && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Succes | OrderProcessState.Processed));
            if (orderPayStatus.HasValue)
            {
                orderListMogoCursor = orderListMogoCursor.Where(x => x.OrderPayStatus == orderPayStatus.Value);
            }
            if (logisticsStatus.HasValue)
            {
                orderListMogoCursor = orderListMogoCursor.Where(x => x.LogisticsStatus == logisticsStatus.Value);
            }
            if (orderStatus.HasValue)
            {
                orderListMogoCursor = orderListMogoCursor.Where(x => x.OrderStatus == orderStatus.Value);
            }

            orderListMogoCursor = orderListMogoCursor.OrderByDescending(o => o.ID);
            return orderListMogoCursor.Skip(ps * pi).Take(ps).ToList();
        }

        /// <summary>
        /// 订单Id获取订单实体
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public Order GetOrderById(long mallID, long uid, long orderId)
        {
            return base.Get(x => x.ID == orderId && x.MallID == mallID && x.UID == uid);
        }

        /// <summary>
        /// 根据订单交易Id集合获取对应的订单集合
        /// </summary>
        /// <param name="orderTradeIds">订单交易Id集合</param>
        /// <returns></returns>
        public IQueryable<Order> GetListOrderByOrderTradeIds(IEnumerable<long> orderTradeIds)
        {
            return base.GetList(x => orderTradeIds.Contains(x.OrderTradeID));
        }

        /// <summary>
        /// 我的订单列表
        /// </summary>
        /// <param name="expression">查询条件</param>
        /// <param name="pi">当前页码</param>
        /// <param name="ps">每页显示条数</param>
        /// <returns></returns>
        public IQueryable<Order> GetListPage(Expression<Func<Order, bool>> expression, int pi, int ps)
        {
            return base.GetList(expression, readPreference: ReadPreference.Secondary).OrderByDescending(x => x.ID).Skip((pi - 1) * ps).Take(ps);
        }

        /// <summary>
        /// 根据订单Id集合获取对应的订单集合
        /// </summary>
        /// <param name="orderIds">订单ids</param>
        /// <returns></returns>
        public IQueryable<Order> GetListOrderByIds(IEnumerable<long> orderIds)
        {
            return base.GetList(x => orderIds.Contains(x.ID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据订单交易Id获取对应的订单集合
        /// </summary>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public IQueryable<Order> GetListOrderByOrderTradeId(long orderTradeId)
        {
            return base.GetList(x => x.OrderTradeID == orderTradeId && x.Status == Status.Normal);
        }



        #endregion

        /// <summary>
        /// 根据订单Id来修改该订单是否已评价
        /// </summary>
        /// <param name="orderID">订单Id</param>
        /// <param name="isComment">是否评价</param>
        public void UpdateForIsCommentById(long orderID, bool isComment)
        {
            //string sqlUpdate = "update order set IsComment = "+isComment+" where ID = "+orderID;
            string sqlUpdate = string.Format(" update `order` set IsComment = {0} where ID = {1} ", isComment, orderID);
            //SqlParameter[] parames = new SqlParameter[2];
            //SqlParameter parames1 = new SqlParameter("@isComment", isComment);
            //SqlParameter parames2 = new SqlParameter("@orderID", orderID);
            //parames[0] = parames1;
            //parames[1] = parames2;
            //context.Database.ExecuteSqlCommand(sqlUpdate, parames);
            context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 新增订单
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns>新增后的订单实体</returns>
        public Order Add(Order order)
        {
            return base.Insert(order);
        }

        /// <summary>
        /// 更新订单数据状态（批量更新）
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <param name="orderProcessState">订单处理状态</param>
        public int UpdateOrderStatus(string idsStr, OrderProcessState orderProcessState)
        {
            //string sqlUpdate = "update `order` set OrderProcessState = "+(int)orderProcessState+" where ID in ("+idsStr+")";
            string sqlUpdate = string.Format("update `order` set OrderProcessState = {0} where ID in ({1}) ", (int)orderProcessState, idsStr);
            //SqlParameter[] parames = new SqlParameter[2];
            //SqlParameter parames1 = new SqlParameter("@orderProcessState", orderProcessState);
            //SqlParameter parames2 = new SqlParameter("@idsStr", idsStr);
            //parames[0] = parames1;
            //parames[1] = parames2;
            //return context.Database.ExecuteSqlCommand(sqlUpdate, parames);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 更新订单数据状态（批量且一条一条更新）
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <param name="orderProcessState">订单处理状态</param>
        public int UpdateOrderStatus(List<Tuple<long, OrderProcessState>> orderTupList)
        {
            int excuteCount = 0;
            foreach (var tup in orderTupList)
            {
                string sqlUpdate = string.Format("update `order` set OrderProcessState = {0} where ID = {1} ", tup.Item2, tup.Item1);
                var resCount = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
                excuteCount += resCount;
            }
            return excuteCount;
        }

        /// <summary>
        /// 更新订单数据关联的tradeRebate数据
        /// </summary>
        /// <param name="orderTupList"></param>
        /// <returns></returns>
        public int UpdateOrderTradeRebateRef(List<Tuple<long, string>> orderTupList)
        {
            int excuteCount = 0;
            foreach (var tup in orderTupList)
            {
                string sqlUpdate = string.Format("update `order` set TradeRebateNo='{0}' where ID = {1} ", tup.Item2, tup.Item1);
                var resCount = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
                excuteCount += resCount;
            }
            return excuteCount;
        }

        /// <summary>
        /// 确认收货
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="orderId">订单Id</param>
        /// <returns>1为成功，0为失败</returns>
        public int ConfirmReceive(long uid, string uName, long orderId)
        {
            string sqlUpdate = string.Format(" update `order` set OrderStatus = {0},LogisticsStatus = {1},ReceiptTime = '{4}',UpdatorID = {2},Updator = '{3}',UpdateTime = '{4}' where UID = {2} and ID = {5} and OrderStatus = {6} and LogisticsStatus = {7} and OrderPayStatus = {8} "
                , (int)OrderStatus.Accomplished, (int)LogisticsStatus.Received, uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now, orderId
                , (int)OrderStatus.Send, (int)LogisticsStatus.Sent, (int)OrderPayStatus.Payed);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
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
            string sqlUpdate = "  update `order` set OrderStatus = @OrderStatus,UpdatorID = @uid,Updator = @updator,UpdateTime = @updateTime where UID = @uid and OrderTradeID = @orderTradeID ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@OrderStatus",(int)OrderStatus.SystemClose),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderTradeID",orderTradeId)
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 申请退款（订单） 自提订单备货后也支持退款
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderId"></param>
        /// <param name="backTotalPoints">退还总积分</param>
        /// <param name="backTotalPrice">退还总金额</param>
        /// <param name="TotalPoints2">order.TotalPoints2</param>
        /// <returns></returns>
        public int ApplyRefundOrder(long uid, string uName, long orderId, decimal backTotalPoints, decimal backTotalPrice, decimal totalPoints2, decimal backServiceFee, decimal backParkingFee)
        {
            string sqlUpdate = @"  update `order` set BackTotalPoints = @BackTotalPoints,BackTotalPrice = @BackTotalPrice,
            backParkingFee=@backParkingFee,
            backServiceFee=@backServiceFee,TotalPoints2 = @TotalPoints2,UpdatorID = @UID,Updator = @UName,UpdateTime = @NowTime where UID = @UID and ID = @OrderId 
            and (OrderStatus = @OrderStatus1 or OrderStatus = @OrderStatus2 or (OrderStatus=@OrderStatus3 AND (DeliverType=1 or DeliveryMethod=1))); ";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@BackTotalPoints",backTotalPoints),
                new MySqlParameter("@BackTotalPrice",backTotalPrice),
                new MySqlParameter("@TotalPoints2",totalPoints2),
                new MySqlParameter("@UID",uid),
                new MySqlParameter("@UName",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@NowTime",DateTime.Now),
                new MySqlParameter("@OrderId",orderId),
                new MySqlParameter("@backServiceFee",backServiceFee),
                new MySqlParameter("@backParkingFee",backParkingFee),
                new MySqlParameter("@OrderStatus1",(int)OrderStatus.Payed),
                new MySqlParameter("@OrderStatus2",(int)OrderStatus.Accomplished),
                new MySqlParameter("@OrderStatus3",(int)OrderStatus.Accepted)
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        #region 修改订单状态
        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public int UpdateStatus(Order order)
        {
            string sql = string.Format(" update `order` set OrderPayStatus = {0},OrderStatus = {1},PayType={2},PayTime='{3}' where ID={4}",
                (int)order.OrderPayStatus, (int)order.OrderStatus, (int)order.PayType, order.PayTime, order.ID);
            return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }

        /// <summary>
        /// 将订单从未支付变更为已支付
        /// 如果是京东商品的订单，则变更为已受理
        /// </summary>
        /// <param name="payTime">支付时间</param>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public int PayOrder(DateTime payTime, long orderId, OrderStatus orderStatus)
        {
            string sql = string.Format(" update `order` set OrderPayStatus = {0},OrderStatus = {1},PayTime='{2}' where ID={3}"
                , (int)OrderPayStatus.Payed, (int)orderStatus, payTime, orderId);
            return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }

        #endregion



        /// <summary>
        /// 获取订单详情并返回指定字段
        /// </summary>
        /// <param name="filterPredicate"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public async Task<OrderRepModel> GetOrderAsync(Expression<Func<Order, bool>> filterPredicate, ReadPreference readPreference = null)
        {
            return await GetAsync(filterPredicate, fieldPredicate, readPreference: readPreference);
        }


        /// <summary>
        /// 变更订单物流信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="receiver"></param>
        /// <param name="receiverPhone"></param>
        /// <param name="provinceID"></param>
        /// <param name="province"></param>
        /// <param name="cityID"></param>
        /// <param name="city"></param>
        /// <param name="districtID"></param>
        /// <param name="district"></param>
        /// <param name="townID"></param>
        /// <param name="town"></param>
        /// <param name="receiveAddress"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateAddress(long id, string receiver, string receiverPhone, int provinceID, string province, int cityID, string city
            , int districtID, string district, int townID, string town, string receiveAddress, long updateID, string updateName)
        {
            var sql = @"update `order` set Receiver = @receiver,ReceiverPhone = @receiverPhone,ProvinceID = @provinceID,Province = @province,CityID = @cityID,City = @city
            ,DistrictID = @districtID,District = @district,TownID = @townID,Town = @town,ReceiveAddress = @receiveAddress,UpdatorID = @updatorID,Updator = @updator,UpdateTime = @updateTime where ID = @id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@receiver", receiver),
                new MySqlParameter("@receiverPhone", receiverPhone),
                new MySqlParameter("@provinceID", provinceID),
                new MySqlParameter("@province", province),
                new MySqlParameter("@cityID", cityID),
                new MySqlParameter("@city", city),
                new MySqlParameter("@districtID", districtID),
                new MySqlParameter("@district", district),
                new MySqlParameter("@townID", townID),
                new MySqlParameter("@town", town),
                new MySqlParameter("@receiveAddress", receiveAddress),
                new MySqlParameter("@updatorID", updateID),
                new MySqlParameter("@updator", updateName),
                new MySqlParameter("@updateTime", DateTime.Now),
                new MySqlParameter("@id", id),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

    }
}
