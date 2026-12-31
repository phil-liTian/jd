using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 商场配置表-异步仓储
    /// </summary>
    public class MallConfigRepo : MallSPBaseRepository_Mongo<MallConfig, long>
    {
        public async Task<MallConfig> GetByMallID(long mallID)
        {
            List<FilterDefinition<MallConfig>> filterList = new List<FilterDefinition<MallConfig>>();
            filterList.Add(Filter.Eq(nameof(MallConfig.MallID), mallID));

            return await base.GetAsync(Filter.And(filterList));
        }
    }
}
