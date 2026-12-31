using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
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
    /// 订单交易
    /// </summary>
    public class OrderTradeRepository : EFRepository<OrderTrade, long>
    {
        public OrderTradeRepository(DbContext context)
            : base(context)
        { }
        /// <summary>
        /// 现金支付
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="payPrice"></param>
        /// <param name="pt"></param>
        /// <param name="payStatus"></param>
        /// <param name="payTradeNo"></param>
        /// <param name="payDateTime"></param>
        /// <returns></returns>
        public int CashPayOrderTrade(string orderTradeNo, decimal payPrice, PayType pt, OrderPayStatus payStatus, string payTradeNo, DateTime payDateTime)
        {
            string sql = string.Format("update order_trade set PayPrice={0},PayType={1},OrderPayStatus={2},UpdateTime='{3}',PaymentTradeNo='{4}',PayDateTime = '{5}' " +
                "where OrderTradeNo='{6}' and OrderPayStatus = {7}", payPrice, (int)pt, (int)payStatus, DateTime.Now, payTradeNo, payDateTime, orderTradeNo
                , (int)OrderPayStatus.Unpay);
            return context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }

        public OrderTrade GetOrderTradeById(long id, long mid)
        {
            return base.Get(x => x.ID == id && x.MallID == mid  && x.Status == Status.Normal);
        }
    }
}
