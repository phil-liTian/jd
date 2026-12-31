using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.Incentive.MP.Repository
{
    public class MallRepository : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Mall, long>
    {
        public async Task<List<MallLookupEntry>> GetLookupAsync(long groupID)
        {
            var filter = Filter.Where(x => x.GroupID == groupID);
            var projection = Projection
                .Include(x => x.ID)
                .Include(x => x.Name)
                .Include(x => x.Logo);
            var sort = Sort.Descending(x => x.ID).Descending(x => x.CreateTime);

            var entities = await GetListAsync(filter, projection, sort);
            return entities.Select(x => MallLookupEntry.Of(x.ID, x.Name, x.Logo)).ToList();
        }
    }
}