using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XMJZ;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class XMJZBusiness : BaseBusiness
    {

        private MLong_CustomRepostory<FreezeMembers> FreezeMembersRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<FreezeMembers>>();

        public async Task<Tuple<List<FreezeMembers>, long>> GetPageList(long mallid, DateTime? begin, DateTime? end, string UserName, string mobile, string CardNo, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<FreezeMembers>> filterList = new List<FilterDefinition<FreezeMembers>>();
            filterList.Add(MLong_CustomRepostory<FreezeMembers>.Filter.Eq(x => x.IsDel, false));
            filterList.Add(MLong_CustomRepostory<FreezeMembers>.Filter.Eq(x => x.MallID, mallid));

            if (begin.HasValue && end.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<FreezeMembers>.Filter.Gte(x => x.FreezeTime, begin));
                filterList.Add(MLong_CustomRepostory<FreezeMembers>.Filter.Lte(x => x.FreezeTime, end));
            }
            if (!string.IsNullOrEmpty(UserName))
            {
                filterList.Add(MLong_CustomRepostory<FreezeMembers>.Filter.Where(x => x.UserName.Contains(UserName)));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(MLong_CustomRepostory<FreezeMembers>.Filter.Where(x => x.Mobile.Contains(mobile)));
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                filterList.Add(MLong_CustomRepostory<FreezeMembers>.Filter.Where(x => x.CardNo.Contains(CardNo)));
            }
            var filter = MLong_CustomRepostory<FreezeMembers>.Filter.And(filterList);
            long count = await FreezeMembersRepostory.CountAsync(filter);
            var result = await FreezeMembersRepostory.GetListAsync(filter, null, MLong_CustomRepostory<FreezeMembers>.Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<FreezeMembers>, long>(result, count);
        }
    }
}
