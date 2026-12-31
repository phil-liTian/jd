using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Repository
{
    public class MemberLoginOffHistoryRepo : ClientUserBaseRepository_Mongo<MemberLoginOffHistory, long>
    {
        #region 注销会员日志查询
        public async Task<Tuple<List<MemberLoginOffHistory>, long>> GetTupleList(List<long> mallids, long? uid, string mobile, string cardNo, DateTime? loginOffTimeStart,
            DateTime? loginOffTimeEnd, UserLoginOffWays? loginOffWays, string cardTitle, long? cardTypeID, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallids, uid, mobile, cardNo, loginOffTimeStart, loginOffTimeEnd, loginOffWays, cardTitle, cardTypeID);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);
            return new Tuple<List<MemberLoginOffHistory>, long>(list, count);
        }

        private FilterDefinition<MemberLoginOffHistory> GetFilter(List<long> mallids, long? uid, string mobile, string cardNo, DateTime? loginOffTimeStart,
            DateTime? loginOffTimeEnd, UserLoginOffWays? loginOffWays,string cardTitle, long? cardTypeID)
        {
            List<FilterDefinition<MemberLoginOffHistory>> filterList = new List<FilterDefinition<MemberLoginOffHistory>>();

            if (mallids != null && mallids.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallids));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UserID, uid.Value));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filterList.Add(Filter.Eq(x => x.MallCardNo, cardNo));
            }
            if (loginOffTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, loginOffTimeStart.Value));
            }
            if (loginOffTimeEnd.HasValue)
            {
                var endtime = loginOffTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (loginOffWays.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.LoginOffWays, loginOffWays.Value));
            }
            if (!string.IsNullOrEmpty(cardTitle))
            {
                filterList.Add(Filter.Eq(x => x.CardTitle, cardTitle));
            }
            if (cardTypeID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CardTypeID, cardTypeID.Value));
            }

            var filter = Filter.And(filterList);

            return filter;
        }
        #endregion
    }
}
