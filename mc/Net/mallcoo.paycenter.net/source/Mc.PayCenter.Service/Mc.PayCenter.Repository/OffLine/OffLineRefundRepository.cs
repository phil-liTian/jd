using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.OffLine
{
    [DependencyIoc(typeof(IOffLineRefundRepository))]
    public class OffLineRefundRepository: PayCenterBaseRepository<OffLineRefundOrder,string>,IOffLineRefundRepository
    {
        public Task<bool> ExistsedOutRefundId(string outRefundId)
        {
            var filter = Filter.Eq(nameof(OffLineRefundOrder.OutRefundId), outRefundId);
            return ExistsAsync(filter);
        }

        public async Task<Tuple<List<OffLineRefundOrder>, int>> GetList(string refundId, DateTime? searchStartTime, DateTime? searchEndTime, string returnId, string posId,
            string shopId, int statues, int pageSize, string minId)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrWhiteSpace(refundId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.ID), refundId));
            }
            if (searchStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(OffLineRefundOrder.CreateTime), searchStartTime.Value));
            }
            if (searchEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(OffLineRefundOrder.CreateTime), searchEndTime.Value));
            }
            if (statues > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.Status), statues));
            }
            if (!string.IsNullOrWhiteSpace(returnId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.ReturnId), returnId));
            }
            if (!string.IsNullOrWhiteSpace(posId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.PosId), posId));
            }
            if (!string.IsNullOrWhiteSpace(shopId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineRefundOrder.DevelopShopId), shopId));
            }
            if (!string.IsNullOrWhiteSpace(minId))
            {
                filter = Filter.And(filter, Filter.Lt(nameof(OffLineRefundOrder.ID), minId));
            }
            var sort = Sort.Descending(nameof(OffLineOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<OffLineRefundOrder>, int>(list, (int)count);
        }

        public Task<List<OffLineRefundOrder>> GetList(OfflineRefundSearchModel model, int pageIndex, int pageSize)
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
           return  GetListAsync(filter, null, sort, pageSize, pageSize * (pageIndex - 1));
        }
    }
}
