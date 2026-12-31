using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum.Community;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Community
{
    public class CommunityUserRespository : MLong_CustomRepostory<CommunityUser>
    {
        /// <summary>
        /// 获取list
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<CommunityUser>, long>> GetUserList(long mallid, string mobile, long? circleId, long? topicId, UserStatus? status, int pageSize, int pageIndex)
        {
            var filter = Builders<CommunityUser>.Filter.Where(x => x.MallID == mallid && !x.IsDel);
            if (!string.IsNullOrEmpty(mobile)) 
            {
                filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(x => x.Mobile== mobile));
            }
            if (circleId.HasValue)
            {
                filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(x => x.JoinCircles.Any(c=>c.ID== circleId)));
            }
            if (topicId.HasValue)
            {
                filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(x => x.JoinTopics.Any(c => c.ID == topicId)));
            }
            if (status.HasValue)
            {
                filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(x => x.Status== status));
            }
            var sort = Builders<CommunityUser>.Sort.Descending(x => x.UpdateTime);
            return await TupleList(filter, sort, pageIndex, pageSize);
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.Community.CommunityUser")]
        public async Task<bool> UpdateOwner(long id, UpdateDefinition<CommunityUser> update)
        {
            return await base.FindOneAndUpdateAsync(x => x.ID == id, update) != null;
        }
    }
}
