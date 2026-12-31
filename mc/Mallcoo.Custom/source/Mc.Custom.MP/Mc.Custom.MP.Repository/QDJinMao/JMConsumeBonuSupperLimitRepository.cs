using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.QDJinMao;
using Mc.Custom.Enum.DataSync;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.QDJinMao
{
    public class JMConsumeBonuSupperLimitRepository : CustomBaseRepository_Mongo<JMConsumeBonuSupperLimit, long>
    {
        public async Task CreateBonuSupperLimit(JMConsumeBonuSupperLimit limit)
        {
            limit.CreateTime = DateTime.Now;
            limit.UpdateTime = DateTime.Now;
            await base.InsertAsync(limit);
        }

        public async Task<JMConsumeBonuSupperLimit> GetConsumeBonuSupperLimit(long Id)
        {
            return await base.GetAsync(s => s.ID == Id);
        }

        public async Task UpdateBonuSupperLimit(JMConsumeBonuSupperLimit limit)
        {
            limit.UpdateTime = DateTime.Now;
            await base.UpdateOneAsync(s => s.ID == limit.ID, limit);
        }

        public async Task<Tuple<List<JMConsumeBonuSupperLimit>, long>> GetJMConsumeBonuSupperLimit(long mallID, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.UpdateTime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<JMConsumeBonuSupperLimit>, long>(list, count);
        }

        private FilterDefinition<JMConsumeBonuSupperLimit> GetFilter(long mallID)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            return filter;
        }
    }
}
