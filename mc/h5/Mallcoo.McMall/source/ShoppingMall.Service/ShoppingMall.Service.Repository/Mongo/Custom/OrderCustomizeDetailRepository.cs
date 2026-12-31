using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制单定制明细
    /// </summary>
    public class OrderCustomizeDetailRepository : ShoppingMallCustomBaseRep_Mongo<OrderCustomizeDetail, long>
    {

        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<OrderCustomizeDetail> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }

        /// <summary>
        /// 获取指定订单集合对应的所有定制单明细集合
        /// </summary>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            var filter = Filter.Where(x => orderIds.Contains(x.COrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }
    }
}
