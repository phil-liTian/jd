using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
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
    /// 退单申请表
    /// </summary>
    public class ReturnOrderRepository : EFRepository<ReturnOrder, long>
    {
        public ReturnOrderRepository(DbContext context)
            : base(context)
        {

        }

        /// <summary>
        /// 根据编号获取对应的退款订单
        /// </summary>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        public ReturnOrder GetByNo(string refundNo)
        {
            return Get(x => x.RefundNo == refundNo && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据订单Id集合获取对应的退单集合
        /// </summary>
        /// <param name="orderIds">订单Id集合</param>
        /// <returns></returns>
        public IQueryable<ReturnOrder> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            return base.GetList(x => orderIds.Contains(x.OrderID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 添加一条退单申请信息
        /// </summary>
        /// <param name="returnOrder">退单申请表实体</param>
        /// <returns></returns>
        public ReturnOrder Add(ReturnOrder returnOrder)
        {
            return base.Insert(returnOrder);
        }


        public void UpdateReturnType(long orderId, ReturnOrderType returnOrderType)
        {
            var updateSql = "update `order_return` set returnOrderType=@returnOrderType,updateTime=@updateTime where orderid=@orderid and  returnOrderType!=@returnOrderType";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderid",orderId),
                new MySqlParameter("@returnOrderType",(int)returnOrderType),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }
    }
}
