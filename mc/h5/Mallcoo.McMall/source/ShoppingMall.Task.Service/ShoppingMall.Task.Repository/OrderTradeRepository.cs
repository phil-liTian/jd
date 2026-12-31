using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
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
        /// 根据ID获取对应数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public OrderTrade GetByID(long id)
        {
            return Get(x => x.ID == id);
        }

        /// <summary>
        /// 根据ID集合获取对应数据集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<OrderTrade> GetListByIDs(IEnumerable<long> ids)
        {
            return GetList(x => ids.Contains(x.ID)).ToList();
        }
    }
}
