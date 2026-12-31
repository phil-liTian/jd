using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账流水仓储
    /// </summary>
    public interface ISharingProfitFlowRepository : IMongoRepository<SharingProfitFlow, string>
    {

    }
}
