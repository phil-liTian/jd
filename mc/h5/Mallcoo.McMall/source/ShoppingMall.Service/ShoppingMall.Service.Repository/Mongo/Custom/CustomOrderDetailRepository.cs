using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制单 明细 
    /// </summary>
    public class CustomOrderDetailRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderDetail, long>
    {

        /// <summary>
        /// 根据OrderId 获取订单明细列表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetListByOrderIds(List<long> orderIds)
        {
            var filter = Filter.Where(x => orderIds.Contains(x.COrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<CustomOrderDetail> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
