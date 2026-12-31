using EntityFramework.Repository;
using MongoDB.Driver.Builders;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Task.Repository.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 订单详情
    /// </summary>
    public class OrderDetailRepository : EFRepository<OrderDetail, long>
    {
        public OrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        { }

        public List<OrderDetailForSkuBoughtEventRepModel> GetOrderDetails(Expression<Func<OrderDetail, bool>> filterPredicate)
        {
            Expression<Func<OrderDetail, OrderDetailForSkuBoughtEventRepModel>> fieldPredicate = x => new OrderDetailForSkuBoughtEventRepModel
            {
                Id = x.ID,
                MallId = x.MallID,
                OrderNo = x.OrderNo,
                OrderId = x.OrderID,
                ProductId = x.ProductID,
                PropertyValueIds = x.PropertyValueIds,
                PropertyValueNames = x.PropertyValueNames,
                Quantity = x.Quantity,
                SubTotalPoints = x.SubTotalPoints,
                SubTotalPrice = x.SubTotalPrice,
                SubTotalPoints2 = x.SubTotalPoints2,
                SubTotalPrice2 = x.SubTotalPrice2
            };
            return GetList(filterPredicate, fieldPredicate: fieldPredicate).ToList();
        }

        /// <summary>
        /// 根据订单ID获取其对应的所有下单的订单明细集合
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public List<OrderDetail> GetOrderByOrderId(long orderId)
        {
            return GetList(x => x.OrderID == orderId && x.OrderMode == Enum.OrderMode.Order && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
        }

        /// <summary>
        /// 根据退单ID获取其对应的所有退单的退单明细集合
        /// </summary>
        /// <param name="returnOrderID">退单ID</param>
        /// <returns></returns>
        public List<OrderDetail> GetListByReturn(long orderId)
        {
            return GetList(x => x.OrderID == orderId && x.OrderMode == Enum.OrderMode.ReplenishOrder && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
        }


        /// <summary>
        /// 根据订单ID集合获取其对应的所有下单的订单明细集合
        /// </summary>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public List<OrderDetail> GetOrderByOrderIds(IEnumerable<long> orderIds)
        {
            return GetList(x => orderIds.Contains(x.OrderID) && x.OrderMode == Enum.OrderMode.Order && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
        }

        /// <summary>
        /// 更新成本价
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderDetailId"></param>
        /// <param name="price"></param>
        public void UpdateCostPrice(UnitOfWork work, long orderDetailId , decimal price)
        {
            var sql = "update order_detail set CostPrice =@costPrice  where id = @id";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",orderDetailId),
                new MySqlParameter("@costPrice",price),
           };
             work.context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
