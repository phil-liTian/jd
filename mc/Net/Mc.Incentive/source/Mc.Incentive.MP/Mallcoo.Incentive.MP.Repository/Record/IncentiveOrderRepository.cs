using Mc.Incentive.Entity;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;

namespace Mc.Incentive.MP.Repository.Record
{
    /// <summary>
    /// 满赠订单
    /// </summary>
    public class IncentiveOrderRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrder, long>
    {
        /// <summary>
        /// 查询所有
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Tuple<List<IncentiveOrder>, long>> GetList_Async(SelOrderParam param)
        {
            var filter = GetListFilter(param);
            var _skip = (param.PageIndex - 1) * param.PageSize;

            var count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(IncentiveOrder.ID)), limit: param.PageSize, skip: _skip);
            return new Tuple<List<IncentiveOrder>, long>(list, count);
        }

        /// <summary>
        /// 获取列表搜索条件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public FilterDefinition<IncentiveOrder> GetListFilter(SelOrderParam param)
        {
            var filter = Filter.Eq(nameof(IncentiveOrder.IBRID), param.IBIRID);

            if (param.MGroupID > 0)
            {
                filter = filter & Filter.Eq(nameof(IncentiveOrder.GroupID), param.MGroupID);
            }
            if (param.MallID > 0)
            {
                filter = filter & Filter.Eq(nameof(IncentiveOrder.MallID), param.MallID);
            }
            if (!string.IsNullOrEmpty(param.Name))
            {
                filter = filter & Filter.Eq(nameof(IncentiveOrder.IARName), param.Name);
            }
            if (!string.IsNullOrEmpty(param.UserCard))
            {
                filter = filter & Filter.Eq(nameof(IncentiveOrder.CardNo), param.UserCard);
            }
            if (!string.IsNullOrEmpty(param.UserPhone))
            {
                filter = filter & Filter.Eq(nameof(IncentiveOrder.Mobile), param.UserPhone);
            }
            if (param.StartTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(IncentiveOrder.CreateTime), param.StartTime.Value);
            }
            if (param.EndTime.HasValue)
            {
                filter = filter & Filter.Lt(nameof(IncentiveOrder.CreateTime), param.EndTime.Value.AddSeconds(1));
            }
            if (param.SendState.HasValue && ((int)param.SendState.Value) > 0)
            {
                filter = filter & Filter.Eq(nameof(IncentiveOrder.SendState), param.SendState.Value);
            }

            return filter;
        }


        /// <summary>
        /// Renders the filter to a MongoDB.Bson.BsonDocument.
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public BsonDocument Render(FilterDefinition<IncentiveOrder> filter)
        {
            var collection = GetCollection();
            return filter.Render(collection.DocumentSerializer, collection.Settings.SerializerRegistry);
        }

    }
}
