using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.Incentive.ClientApp.Repository.SP_Mall
{
    public class MallRepository : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Mall, long>
    {
        public async Task<long> GetGroupID(long mallID)
        {
            if (mallID <= 0)
            {
                return 0;
            }

            var mallInfo = await GetAsync(x => x.ID == mallID);
            return mallInfo.GroupID ?? 0;
        }

        public async Task<List<Mall.Entity.Mall>> GetIDAndSubGroupID(long groupID)
        {
            var result = new List<Mall.Entity.Mall>();
            if (groupID <= 0)
            {
                return result;
            }
            var filter = Filter.Where(x => x.GroupID == groupID);
            var projection = Projection.Include(x => x.ID).Include(x => x.GroupID).Include(x => x.SubGroupID);


            return await GetListAsync(filter: filter, projection: projection);
        }
    }
}