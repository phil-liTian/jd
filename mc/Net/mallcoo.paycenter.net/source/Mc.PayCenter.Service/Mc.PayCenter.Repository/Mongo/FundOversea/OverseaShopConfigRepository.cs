using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.FundOversea
{

    [DependencyIoc(typeof(IOverseaShopConfigRepository))]
    public class OverseaShopConfigRepository : PayCenterBaseRepository<OverseaShopConfig, long>, IOverseaShopConfigRepository
    {


        public async Task<OverseaShopConfig> GetConfigByMchId(long mchId)
        {
            var filter = Filter.Where(x => x.MchId == mchId);
            return await GetAsync(filter);
        }

    }
}
