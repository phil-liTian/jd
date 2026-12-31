using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class TopicRepository : CustomBaseRepository_Mongo<Topic, long>
    {
        public async Task<Tuple<List<Topic>, long>> GetTopicListAsync(long? mallId, int pageIndex, int pageSize, LeaseItemListSortType sortType, string topicName = "")
        {
            var where = Filter.Where(o => o.MallID == mallId && o.IsDel == false);
            if (!string.IsNullOrWhiteSpace(topicName))
            {
                where = Filter.And(where, Filter.Where(o=> o.Name.Contains(topicName)));
            }
            var count = await base.CountAsync(where);
            var sort = Sort.Descending(x => x.CreateTime);
            switch (sortType)
            {
                case LeaseItemListSortType.DateAsc:
                    sort = Sort.Ascending(x => x.StartTime);
                    break;
                case LeaseItemListSortType.DateDesc:
                    sort = Sort.Descending(x => x.StartTime);
                    break;
                default:
                    break;
            }
            var list = await base.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<Topic>, long>(list, count);
        }

        public async Task<bool> UpdateOneAsync(Topic topic)
        {
           return await base.UpdateOneAsync(o => o.ID == topic.ID, topic) != null;
        }
        /// <summary>
        /// 更新券包规则
        /// </summary>
        /// <param name="id"></param>
        /// <param name="package"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
        BzType = 37,
        ConnName = "MongoDB_SP_Mall",
        DBName = "SP_Custom",
        EntityName = "Mc.Custom.Entity.Community.Circle")]
        public async Task<bool> UpdateTopicAsync(long id, UpdateDefinition<Topic> update)
        {
            return await base.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }
    }
}
