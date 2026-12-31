using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum.OffLine;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.OffLine
{
    [DependencyIoc(typeof(IOffLineOrderRepository))]
    public class OffLineOrderRepository:PayCenterBaseRepository<OffLineOrder,string>,IOffLineOrderRepository
    {
        public Task<bool> ExistsOutOrderId(string outOrderId)
        {
            var filter = Filter.Eq(nameof(OffLineOrder.PosOrderId), outOrderId);
            return ExistsAsync(filter);
        }

        public async Task<Tuple<List<OffLineOrder>, int>> GetList(string orderId, DateTime? searchStartTime, DateTime? searchEndTime, DateTime? payStartTime,
            DateTime? payEndTime, int payMethod, string serialNo, string developShopId, string posId, int status, int pageSize,
            string minId,int payType)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrWhiteSpace(orderId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.ID), orderId));
            }
            if (searchStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(OffLineOrder.CreateTime), searchStartTime.Value));
            }
            if (searchEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(OffLineOrder.CreateTime), searchEndTime.Value));
            }
            if (payStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(OffLineOrder.PayTime), payStartTime.Value));
            }
            if (payEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(OffLineOrder.PayTime), payEndTime.Value));
            }
            if (payMethod > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PayMethod), payMethod));
            }
            if (status > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.Status), status));
            }
            if (!string.IsNullOrWhiteSpace(serialNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.TradeSerialNo), serialNo));
            }
            if (!string.IsNullOrWhiteSpace(developShopId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.DevelopShopId), developShopId));
            }
            if (!string.IsNullOrWhiteSpace(posId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PosId), posId));
            }
            if (!string.IsNullOrWhiteSpace(minId))
            {
                filter = Filter.And(filter, Filter.Lt(nameof(OffLineOrder.ID), minId));
            }
            if (payType > 0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PayType), payType));
            var sort = Sort.Descending(nameof(OffLineOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<OffLineOrder>, int>(list, (int)count);
        }

        public Task UpdateStatus(string id, OrderState status)
        {
            var filter = Filter.Eq(nameof(OffLineOrder.ID),id);
            var update = Update.Set(nameof(OffLineOrder.Status), status);
            return FindOneAndUpdateAsync(filter, update);
        }

        public  Task<List<OffLineOrder>> GetList(OfflineOrderSearchModel model, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(OffLineOrder.MallId), model.MallId);
            if (!string.IsNullOrWhiteSpace(model.OrderNo))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.ID), model.OrderNo));
            if (!string.IsNullOrWhiteSpace(model.DevShopId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.DevelopShopId), model.DevShopId));
            if (!string.IsNullOrWhiteSpace(model.TransactionId))
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.TradeSerialNo), model.TransactionId));
            if (model.PayMethod > 0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PayMethod), model.PayMethod));
            if (model.PayType > 0)
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineOrder.PayType), model.PayType));
            if (model.Status > 0)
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
            return GetListAsync(filter, null, sort, pageSize, pageSize * (pageIndex - 1));
        }
    }
}
