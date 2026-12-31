using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.OffLine
{
    [DependencyIoc(typeof(OfflineOrderRepository))]
    public class OfflineOrderRepository:BaseRepositoryAsync<OffLineOrder,String>
    {
        public async Task<Tuple<List<OffLineOrder>, long>> GetOrders(OfflineOrderSearchModel model, int pageIndex,
            int pageSize)
        {
            var filter = Filter.Eq(nameof(OffLineOrder.MallId),model.MallId);
            if (!string.IsNullOrWhiteSpace(model.OrderNo))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.ID), model.OrderNo));
            if (!string.IsNullOrWhiteSpace(model.DevShopId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.DevelopShopId), model.DevShopId));
            if (!string.IsNullOrWhiteSpace(model.TransactionId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.TradeSerialNo), model.TransactionId));
            if (model.PayMethod>0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PayMethod), model.PayMethod));
            if (model.PayType>0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PayType), model.PayType));
            if (model.Status>0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.Status), model.Status));
            if (!string.IsNullOrWhiteSpace(model.PosId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PosId), model.PosId));
            if (!string.IsNullOrWhiteSpace(model.PosOrderId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PosOrderId), model.PosOrderId));
            if (model.StartTime.HasValue)
                filter = Filter.And(filter, Filter.Gte(nameof(OffLineOrder.PayTime), model.StartTime.Value));
            if (model.EndTime.HasValue)
                filter = Filter.And(filter, Filter.Lte(nameof(OffLineOrder.PayTime), model.EndTime.Value));
            var sort = Sort.Descending(nameof(OffLineOrder.CreateTime));
            var list = await GetListAsync(filter, null, sort, pageSize, pageSize*(pageIndex - 1));
            var count = await CountAsync(filter);
            return new Tuple<List<OffLineOrder>, long>(list, count);
        }
    }
}
