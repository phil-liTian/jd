using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum.SCActivity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 电商电子券订单明细 仓储
    /// </summary>
    public class CouponOrderDetailRepository : ShoppingMallBaseRepository_Mongo<CouponOrderDetail, long>
    {


        public List<CouponOrderDetail> GetListByFilter(FilterDefinition<CouponOrderDetail> filter) {
            var project = Projection.Include(x => x.OrderID);
            return this.GetList(filter: filter, projection: project);
        }
    }
}
