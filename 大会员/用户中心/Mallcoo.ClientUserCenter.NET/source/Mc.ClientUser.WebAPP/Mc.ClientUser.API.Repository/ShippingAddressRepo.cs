using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.API.BaseRepository;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.API.Repository
{
    public class ShippingAddressRepo : ClientUserBaseRepository_Mongo<ShippingAddress, long>
    {
        public async Task<ShippingAddress> GetById(long? id, long? uid)
        {
            List<FilterDefinition<ShippingAddress>> filterList = new List<FilterDefinition<ShippingAddress>>();
            if (id.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, id.Value));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter);
            return list.ToList().FirstOrDefault();
        }
        public async Task<List<ShippingAddress>> GetList(long? uid)
        {
            var filter = GetFilter(uid);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.IsDefaultAddress).Descending(x=>x.UpdateTime));

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        private FilterDefinition<ShippingAddress> GetFilter(long? uid)
        {
            List<FilterDefinition<ShippingAddress>> filterList = new List<FilterDefinition<ShippingAddress>>();
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            var filter = Filter.And(filterList);

            return filter;
        }

    }
}
