using Mc.PayCenter.Entity.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IOverseaShopConfigRepository : IMongoRepository<OverseaShopConfig, long>
    {
        Task<OverseaShopConfig> GetConfigByMchId(long mchId);
    }
}
