using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using EntityFramework.Repository;
using System.Data.Entity;
using ShoppingMall.Enum;
using Mc.Mall.Enum;
using System.Linq.Expressions;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderRepository : EFRepository<Order, long>
    {
        public OrderRepository(DbContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 根据订单编号获取对应订单信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public Order GetByNo(string orderNo)
        {
            return base.Get(x => x.OrderNo == orderNo && x.Status == Status.Normal);
        }

        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public IQueryable<Order> GetListPage(Expression<Func<Order, bool>> expression, int pi, int ps)
        {
            return base.GetList(expression).OrderByDescending(x => x.ID).Skip((pi - 1) * ps).Take(ps);
        }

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
        /// 申请退款（订单）
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderId"></param>
        /// <param name="backTotalPoints">退还总积分</param>
        /// <param name="backTotalPrice">退还总金额</param>
        /// <param name="TotalPoints2">order.TotalPoints2</param>
        /// <returns></returns>
        public int ApplyRefundOrder(long uid, string uName, long orderId, decimal backTotalPoints, decimal backTotalPrice, decimal totalPoints2, decimal backParkingFee, bool isAllProgress = false)
        {
            string sqlUpdate = string.Format(@"  update `order` set BackTotalPoints = {0},BackTotalPrice = {1},
            TotalPoints2 = {2},UpdatorID = {3},Updator = '{4}',UpdateTime = '{5}',backParkingFee='{6}'
            where UID = {7} and ID = {8} and (OrderStatus = {9} or OrderStatus = {10} Or {11}) ",
            backTotalPoints, backTotalPrice, totalPoints2, uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now, backParkingFee, uid, orderId, (int)OrderStatus.Payed, (int)OrderStatus.Accomplished, isAllProgress);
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
            string sqlUpdate = "  update `order` set OrderStatus = @OrderStatus,UpdatorID = @uid,Updator = @updator,UpdateTime = @updateTime where OrderTradeID = @orderTradeID ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@OrderStatus",(int)OrderStatus.SystemClose),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderTradeID",orderTradeId)
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        public void UpdateAddress(long id, string receiver, string receiverPhone, int provinceID, string province, int cityID, string city, int districtID, string district, int townID, string town, string receiveAddress, long updateID, string updateName)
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

        /// <summary>
        /// 更新第三方订单状态
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderTradeId"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        /// <param name="uName"></param>
        /// <param name="uid"></param>
        public void UpdateThirdOrderNo(UnitOfWork work, long orderTradeId, ThirdPartyOrderStatus thirdPartyOrderStatus, string uName, long uid)
        {
            string sqlUpdate = "  update `order` set ThirdPartyOrderStatus = @thirdPartyOrderStatus,UpdatorID = @uid,Updator = @updator,UpdateTime = @updateTime where OrderTradeID = @orderTradeID and ThirdPartyOrderStatus != @thirdPartyOrderStatus";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@thirdPartyOrderStatus",(int)thirdPartyOrderStatus),
                new MySqlParameter("@updator",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderTradeID",orderTradeId)
           };
            work.context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 更新订单 订单状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        public void OrderSend(long orderId, long uid, string userName, OrderStatus orderStatus, LogisticsStatus logisticsStatus, DateTime shipTime, string expressComCode, string expressComName, string expressNumber)
        {
            string sqlUpdate = "  update `order` set orderStatus=@orderStatus,logisticsStatus=@logisticsStatus,orderStatus=@orderStatus,ShipTime=@shipTime,UpdatorID = @uid," +
                "ExpressComCode=@expressComCode,ExpressComName=@expressComName,ExpressNumber=@expressNumber" +
                ",Updator = @updator,UpdateTime = @updateTime where id = @orderid and ( orderStatus=3 or orderStatus=4) ";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderStatus",(int)orderStatus),
                new MySqlParameter("@shipTime",shipTime),
                new MySqlParameter("@expressComCode",expressComCode),
                new MySqlParameter("@expressComName",expressComName),
                new MySqlParameter("@expressNumber",expressNumber),
                new MySqlParameter("@logisticsStatus",(int)logisticsStatus),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@orderid",orderId)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        public async Task UpdateOrderTime(long orderID, string updator, long updatorId)
        {
            var sql = @"update `order` set Updator=@Updator,UpdatorID=@UpdatorID,UpdateTime=@UpdateTime where ID = @orderId;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@Updator",updator),
                new MySqlParameter("@updatorId",updatorId),
                new MySqlParameter("@orderId",orderID)

            };
            await context.Database.ExecuteSqlCommandAsync(sql, parms);
        }

        public async Task UpdateOrderReceiptTime(long orderID, OrderStatus orderStatus, LogisticsStatus logisticsStatus, string updator, long updatorId)
        {
            var sql = @"update `order` set OrderStatus=@OrderStatus,LogisticsStatus=@LogisticsStatus,ReceiptTime=@now,Updator=@Updator,UpdatorID=@UpdatorID,UpdateTime=@now where ID = @orderId;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@now",DateTime.Now),
                new MySqlParameter("@OrderStatus",(int)orderStatus),
                new MySqlParameter("@LogisticsStatus",(int)logisticsStatus),
                new MySqlParameter("@Updator",updator),
                new MySqlParameter("@updatorId",updatorId),
                new MySqlParameter("@orderId",orderID)

            };
           await context.Database.ExecuteSqlCommandAsync(sql, parms);
        }
    }
}
