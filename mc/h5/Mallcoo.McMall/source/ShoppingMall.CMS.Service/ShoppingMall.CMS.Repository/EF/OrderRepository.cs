using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Entity;
using EntityFramework.Repository;
using System.Data.Entity;
using MySql.Data.MySqlClient;
using ShoppingMall.Enum;
using MongoDB.Driver.Builders;

namespace ShoppingMall.CMS.Repository
{
    public class OrderRepository : EFRepository<Order, long>
    {
        public OrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 性能测试
        /// </summary>
        /// <returns></returns>
        public Order GetTestOrder()
        {
            var id = new Random().Next(13, 135201);
            var sql = string.Format("select  * from `order` where id={0}", id);
            var t = context.Database.SqlQuery<Order>(sql, new System.Data.SqlClient.SqlParameter[0]);
            return t.FirstOrDefault();
        }

        /// <summary>
        /// 京东速配单 转成普通物流订单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public bool JDSendToOrdinary(Order order)
        {
            string sql = "  update `order` set " +
                "ExpressComName = @expressComName,ExpressComCode = @expressComCode," +
                "ShipTime = @shipTime,LogisticsStatus = @logisticsStatus,OrderStatus = @orderStatus," +
                "TransportFormType = @transportFormType," +
                "UpdatorID = @updatorId,Updator = @updator,UpdateTime = @updateTime " +
                "where id = @orderId ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderId",order.ID),
                new MySqlParameter("@expressComName",order.ExpressComName),
                new MySqlParameter("@expressComCode",order.ExpressComCode),
                new MySqlParameter("@orderStatus",order.OrderStatus),
                new MySqlParameter("@transportFormType",order.ID),
                new MySqlParameter("@logisticsStatus",order.LogisticsStatus),
                new MySqlParameter("@shipTime",DateTime.Now),
                new MySqlParameter("@updator",order.Updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updatorId",order.UpdatorID),
           };
            return context.Database.ExecuteSqlCommand(sql, parms) >= 1;
        }

        /// <summary>
        /// 订单受理
        /// </summary>
        /// <returns></returns>
        public bool UpdateOrderAccept(long orderId, long uid, string userName)
        {
            var sql = @"update `order` set OrderStatus=@orderStatus1,updateTime=@nowTime,Updator=@userName,UpdatorID=@UID where ID = @orderId and OrderStatus=@orderStatus2;";
            MySqlParameter[] parms = new MySqlParameter[] {
            new MySqlParameter("@orderStatus1",OrderStatus.Accepted),
            new MySqlParameter("@nowTime",DateTime.Now),
            new MySqlParameter("@userName",userName),
            new MySqlParameter("@UID",uid),
            new MySqlParameter("@orderId",orderId),
            new MySqlParameter("@orderStatus2",OrderStatus.Accepted),
            };
            return context.Database.ExecuteSqlCommand(sql, parms) >= 1;
        }

        public void UpdateOrderStatus(List<long> orderIds, OrderStatus orderStatus)
        {
            foreach (var orderId in orderIds)
            {
                var sql = @"update `order` set OrderStatus=@orderStatus1 where ID = @orderId;";
                MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderStatus1",(int)orderStatus),
                new MySqlParameter("@orderId",orderId)
            };
                context.Database.ExecuteSqlCommand(sql, parms);
            }
        }

        public void UpdateExpressNumber(long orderId, string expressNumber)
        {
            var sql = @"update `order` set ExpressNumber=@expressNumber where ID = @orderId;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@expressNumber",expressNumber),
                new MySqlParameter("@orderId",orderId)
            };
            context.Database.ExecuteSqlCommand(sql, parms);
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


        public void UpdateOrderTime(long orderID, string updator, long updatorId)
        {
            var sql = @"update `order` set Updator=@Updator,UpdatorID=@UpdatorID,UpdateTime=@UpdateTime where ID = @orderId;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@Updator",updator),
                new MySqlParameter("@updatorId",updatorId),
                new MySqlParameter("@orderId",orderID)

            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        public void UpdateOrderReceiptTime(long orderID, OrderStatus orderStatus, LogisticsStatus logisticsStatus, string updator, long updatorId)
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
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        public void UpdateDeliveryMethod(UnitOfWork work, long orderID, DeliveryMethodEnum deliveryMethod, string updator, long updatorId)
        {
            var sql = @"update `order` set deliveryMethod=@deliveryMethod,Updator=@Updator,UpdatorID=@UpdatorID,UpdateTime=@now where ID = @orderId and deliveryMethod !=@deliveryMethod;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@now",DateTime.Now),
                new MySqlParameter("@deliveryMethod",(int)deliveryMethod),
                new MySqlParameter("@Updator",updator),
                new MySqlParameter("@updatorId",updatorId),
                new MySqlParameter("@orderId",orderID)

            };
            work.ExecuteMySqlCommand(sql, parms);
        }

        public void UpdateOrderIsConsumed(long orderId,bool isCousumed)
        {
            var sql = @"update `order` set IsConsumed=@IsConsumed where ID = @orderId;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@IsConsumed",isCousumed),
                new MySqlParameter("@orderId",orderId)
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
