
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mc.Mall.Entity;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallConfigRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.MallConfig, long>
    {
        public async Task<MallConfig> GetByID(long ID,long MallID)
        {

            List<FilterDefinition<MallConfig>> filterList = new List<FilterDefinition<MallConfig>>();
            filterList.Add(Filter.Eq(x => x.MallID, MallID));
            filterList.Add(Filter.Eq(x => x.ID, ID));
            var filter = Filter.And(filterList);
            var list=await GetListAsync(filter);
            return list.FirstOrDefault();
        }


    }
}
