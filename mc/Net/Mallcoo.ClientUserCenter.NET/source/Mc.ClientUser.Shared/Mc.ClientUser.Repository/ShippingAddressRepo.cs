using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ShippingAddressRepo: ClientUserBase_OPLog_Repository_Mongo<ShippingAddress,long>
    {

        public async Task<ShippingAddress> GetDefaultById(long? uid)
        {
            List<FilterDefinition<ShippingAddress>> filterList = new List<FilterDefinition<ShippingAddress>>();
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status,Status.Normal));
            filterList.Add(Filter.Eq(x => x.IsDefaultAddress,true));
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter,readPreference:ReadPreference.PrimaryPreferred);
            return list.ToList().FirstOrDefault();
        }
    }
}
