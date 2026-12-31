using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.OffLineModels;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAliOffLineRepository:IMongoRepository<AliOffLineOrder,string>
    {
        Task<bool> ExistOrder(string tradeNo);
        Task<List<AliOffLineOrder>> GetAliOffLineOrderList(string tradeNo);
    }
}
