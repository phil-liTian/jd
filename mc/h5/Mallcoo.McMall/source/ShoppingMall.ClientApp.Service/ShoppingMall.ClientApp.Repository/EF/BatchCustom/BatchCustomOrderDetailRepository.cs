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

namespace ShoppingMall.ClientApp.Repository.BatchCustom
{
    /// <summary>
    /// 订单明细
    /// </summary>
    public class BatchCustomOrderDetailRepository : EFRepository<BatchCustomOrderDetail, long>
    {
        public BatchCustomOrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 新增订单
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns>新增后的订单实体</returns>
        public BatchCustomOrderDetail Add(BatchCustomOrderDetail orderDetail)
        {
            return base.Insert(orderDetail);
        }

        /// <summary>
        /// 根据主订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds">主订单id集合</param>
        /// <returns></returns>
        public IQueryable<BatchCustomOrderDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            return base.GetList(x => orderIds.Contains(x.BCOrderID) && x.Status == Status.Normal);
        }


        /// <summary>
        /// 根据主订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds">主订单id集合</param>
        /// <returns></returns>
        public IQueryable<BatchCustomOrderDetail> GetListByOrderId(long orderId)
        {
            return base.GetList(x => x.BCOrderID== orderId && x.Status == Status.Normal);
        }

    }
}
