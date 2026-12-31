using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    public class OrderRepository : EFRepository<Order, long>
    {
        public OrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }


        ///// <summary>
        ///// 根据订单编号获取订单信息
        ///// </summary>
        ///// <param name="orderNo"></param>
        ///// <returns></returns>
        //public Order GetByOrderNo(string orderNo)
        //{
        //    return Get(x => x.OrderNo == orderNo);
        //}

        /// <summary>
        /// 根据分账交易单编号获取其对应的订单（适用于单交易单订单的情况）
        /// </summary>
        /// <param name="tradeRebateNo"></param>
        /// <returns></returns>
        public Order GetByOrderTradeID(string tradeRebateNo)
        {
            return Get(x => x.TradeRebateNo == tradeRebateNo);
        }

        /// <summary>
        /// 根据订单号获取订单信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public Order GetByOrderNo(string orderNo) {
            return Get(x => x.OrderNo == orderNo);
        }

        /// <summary>
        /// 更新指定订单的第三方订单状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tpOrderStatus"></param>
        /// <returns></returns>
        public int UpdateTpOrderStatus(long id, ThirdPartyOrderStatus tpOrderStatus)
        {
            string sqlUpdate = "  update `order` set ThirdPartyOrderStatus = @ThirdPartyOrderStatus,Updator = @updator,UpdateTime = @updateTime where id = @id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@ThirdPartyOrderStatus",(int)tpOrderStatus),
                new MySqlParameter("@updator","回调自动更新"),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",id)
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }
    }
}
