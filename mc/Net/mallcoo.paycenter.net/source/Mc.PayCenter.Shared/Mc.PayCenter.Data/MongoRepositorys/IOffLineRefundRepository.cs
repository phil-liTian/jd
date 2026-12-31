using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IOffLineRefundRepository:IMongoRepository<OffLineRefundOrder,string>
    {
        Task<bool> ExistsedOutRefundId(string outRefundId);

        Task<Tuple<List<OffLineRefundOrder>, int>> GetList(string refundId, DateTime? searchStartTime,
            DateTime? searchEndTime, string returnId,
            string posId, string shopId, int statues, int pageSize, string minId);

        Task<List<OffLineRefundOrder>> GetList(OfflineRefundSearchModel model, int pageIndex, int pageSize);
    }
}
