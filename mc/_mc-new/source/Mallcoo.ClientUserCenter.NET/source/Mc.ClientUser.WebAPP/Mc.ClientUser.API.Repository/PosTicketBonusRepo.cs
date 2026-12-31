using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.API.BaseRepository;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.API.Repository
{
    public class PosTicketBonusRepo : ClientUserConsumeBaseRepository_Mongo<PosTicketBonus, long>
    {

         
        public async Task<PosTicketBonus> GetById(long? id, long? uid)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            if (id.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, id.Value));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            filterList.Add(Filter.Ne(x => x.DelStatus, Status.Deleted));
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter);
            return list.ToList().FirstOrDefault();
        }
        public async Task<List<PosTicketBonus>> GetList(long? mallID, long? uid, PosTicketBonusStatus? posTicketBonusStatus, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, uid, posTicketBonusStatus);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        private FilterDefinition<PosTicketBonus> GetFilter(long? mallID, long? uid, PosTicketBonusStatus? posTicketBonusStatus)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            if (posTicketBonusStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, posTicketBonusStatus.Value));
            }
            filterList.Add(Filter.Ne(x => x.DelStatus, Status.Deleted));
            var filter = Filter.And(filterList);

            return filter;
        }

    }
}
