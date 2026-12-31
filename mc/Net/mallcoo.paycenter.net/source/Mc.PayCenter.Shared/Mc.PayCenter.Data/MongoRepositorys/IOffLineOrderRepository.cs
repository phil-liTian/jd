using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum.OffLine;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IOffLineOrderRepository:IMongoRepository<OffLineOrder,string>
    {
        Task<bool> ExistsOutOrderId(string outOrderId);
        Task<Tuple<List<OffLineOrder>,int>> GetList(string orderId, DateTime? searchStartTime, DateTime? searchEndTime,
            DateTime? payStartTime,DateTime? payEndTime,int payMethod,string serialNo,string developShopId,string posId,int status,int pageSize,string minId,int payType);

        Task UpdateStatus(string id, OrderState status);
        Task<List<OffLineOrder>> GetList(OfflineOrderSearchModel model, int pageIndex, int pageSize);
    }
}
