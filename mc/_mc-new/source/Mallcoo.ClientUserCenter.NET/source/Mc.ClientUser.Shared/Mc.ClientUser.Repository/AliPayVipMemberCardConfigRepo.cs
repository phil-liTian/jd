using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class AliPayVipMemberCardConfigRepo: ClientUserBaseRepository_Mongo<AliPayVipMemberCardConfig, long>
    {
        public async Task<List<AliPayVipMemberCardConfig>> GetList(long? mallID)
        {
            List<FilterDefinition<AliPayVipMemberCardConfig>> filterList = new List<FilterDefinition<AliPayVipMemberCardConfig>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CardType));

            var rlis = list.ToList();
            return rlis;
        }
    }
}
