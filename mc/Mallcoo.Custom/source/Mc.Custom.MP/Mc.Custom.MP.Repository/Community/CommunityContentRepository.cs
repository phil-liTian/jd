using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum.Community;
using Mc.Custom.Enum.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class CommunityContentRepository : CustomBaseRepository_Mongo<CommunityContent, long>
    {
        public async Task<Tuple<List<CommunityContent>, long>> GetListAsync(long? mallId, int pageIndex, int pageSize, string sortType, string sortName, string contentName = "", string mobile = "", string circleName = "", string topicName="", AuditStatus? auditStatus = null)
        {
            var where = Filter.Where(o => o.MallID == mallId && o.IsDel == false);
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Filter.And(where, Filter.Where(o => o.Mobile== mobile));
            }
            if (!string.IsNullOrEmpty(circleName))
            {
                where = Filter.And(where, Filter.Where(o => o.CircleName.Contains(circleName)));
            }
            if (!string.IsNullOrEmpty(topicName))
            {
                where = Filter.And(where, Filter.Where(o => o.TopicName.Contains(topicName)));
            }
            if (!string.IsNullOrWhiteSpace(contentName))
            {
                where = Filter.And(where,Filter.Where(o => o.Content.Contains(contentName)));
            }
            if (auditStatus.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.AuditStatus== auditStatus));
            }
            var count = await base.CountAsync(where);
            SortDefinition<CommunityContent> sort;
            if (!string.IsNullOrEmpty(sortName) && !string.IsNullOrEmpty(sortType))
            {

                if (sortType == "desc")
                {
                    sort = Sort.Descending(sortName);
                }
                else
                {
                    sort = Sort.Ascending(sortName);
                }
                if (sortName!= "CreateTime") 
                {
                    sort = sort.Descending(x => x.CreateTime);
                }
              
            }
            else {
                sort = Sort.Descending(x=>x.CreateTime);
            }
            var list = new List<CommunityContent>();
            if (pageSize == 0)
            {
                list = await base.GetListAsync(where, null, sort);
            }
            else {
                list = await base.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            }
            return new Tuple<List<CommunityContent>, long>(list, count);
        }


        public async Task<bool> UpdateOneAsync(CommunityContent community)
        {
           return await base.UpdateOneAsync(o => o.ID == community.ID, community) !=null;
        }
    }
}
