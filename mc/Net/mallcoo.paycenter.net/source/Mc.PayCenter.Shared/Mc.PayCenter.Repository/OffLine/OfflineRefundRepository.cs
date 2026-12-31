using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.OffLine
{

    [DependencyIoc(typeof(OfflineRefundRepository))]
    public class OfflineRefundRepository:BaseRepositoryAsync<OffLineRefundOrder,String>
    {
        public async Task<Tuple<List<OffLineRefundOrder>, long>> GetOrders(OfflineRefundSearchModel model, int pageIndex,
          int pageSize)
        {
            var filter = Filter.Eq(nameof(OffLineRefundOrder.MallId), model.MallId);
            if (!string.IsNullOrWhiteSpace(model.RefundId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.ID), model.RefundId));
            if (!string.IsNullOrWhiteSpace(model.OrderId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.OrderId), model.OrderId));
            if (!string.IsNullOrWhiteSpace(model.PosRefundId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.OutRefundId), model.PosRefundId));
            if (model.RefundType > 0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.ReturnMethod), model.RefundType));
            if (model.Status > 0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.Status), model.Status));
            if (!string.IsNullOrWhiteSpace(model.PosId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.PosId), model.PosId));
            if (!string.IsNullOrWhiteSpace(model.ShopId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.DevelopShopId), model.ShopId));
            if (!string.IsNullOrWhiteSpace(model.RefundTranId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.ReturnId), model.RefundTranId));
            if (model.StartTime.HasValue)
                filter = Filter.And(filter, Filter.Gte(nameof(OffLineRefundOrder.CreateTime), model.StartTime.Value));
            if (model.EndTime.HasValue)
                filter = Filter.And(filter, Filter.Lte(nameof(OffLineRefundOrder.CreateTime), model.EndTime.Value));
            var sort = Sort.Descending(nameof(OffLineRefundOrder.CreateTime));
            var list = await GetListAsync(filter, null, sort, pageSize, pageSize * (pageIndex - 1));
            var count = await CountAsync(filter);
            return new Tuple<List<OffLineRefundOrder>, long>(list, count);
        }
    }
}
