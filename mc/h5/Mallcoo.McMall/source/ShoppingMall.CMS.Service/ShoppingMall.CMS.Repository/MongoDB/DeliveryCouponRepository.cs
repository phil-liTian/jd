using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 提货卷仓储
    /// </summary>
    public class DeliveryCouponRepository : ShoppingMallBaseRepository_Mongo<DeliveryCoupon, long>
    {
        public DeliveryCouponRepository()
        {
        }

        public List<DeliveryCoupon> GetListByMallIDs(List<long> mallIds, int pageIndex, int pageSize) {
            Expression<Func<DeliveryCoupon, bool>> filterExp = null;
            filterExp = o => mallIds.Contains(o.MallID);
            SortDefinition<DeliveryCoupon> sort = Sort.Ascending(o=>o.ID);
            return base.GetList(filterExp, sort: sort, limit: pageSize, skip: pageIndex * pageSize);
        }
    }
}
