using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class AliPayVipMemberRepo: ClientUserBaseRepository_Mongo<AliPayVipMember,long>
    {
        public async Task<List<AliPayVipMember>> GetList(long? mallID, long? uid, string cardno, string mobile, string cardtypeid, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, uid, cardno, mobile, cardtypeid);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        public async Task<long> GetCount(long? mallID, long? uid, string cardno, string mobile, string cardtypeid)
        {
            var filter = GetFilter(mallID, uid, cardno, mobile, cardtypeid);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<AliPayVipMember> GetFilter(long? mallID, long? uid, string cardno, string mobile, string cardtypeid)
        {
            List<FilterDefinition<AliPayVipMember>> filterList = new List<FilterDefinition<AliPayVipMember>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UserID, uid.Value));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardno));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile.Contains(mobile)));
            }
            if (!string.IsNullOrEmpty(cardtypeid))
            {
                filterList.Add(Filter.Eq(x => x.TemplateID, cardtypeid));
            }
            filterList.Add(Filter.Eq(x=>x.Status,Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
