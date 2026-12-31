using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class DistributionOrderDetailRepository : ShoppingMallBaseRepository_Mongo<DistributionOrderDetail, long>
    {
        /// <summary>
        /// 获取DTradeNo集合
        /// </summary>
        /// <param name="filterExp"></param>
        /// <returns></returns>
        public List<DistributionOrderDetail> GetDTradeNos(Expression<Func<DistributionOrderDetail, bool>> filterExp)
        {
            var project = Projection.Include(t => t.DTradeNo)
                .Include(t => t.OrderDetailID);
            return this.GetList(filterExp, project).ToList();
        }
    }
}
