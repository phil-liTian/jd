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
    /// <summary>
    /// 主理人仓储
    /// </summary>
    public class CommunityOwnerRepository : MLong_CustomRepostory<CommunityOwner>
    {
        /// <summary>
        /// 获取list
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<CommunityOwner>,long>> GetOwnerList(long mallid,UserStatus? status,string mobile,int pageSize,int  pageIndex) 
        {
            var filter = Builders<CommunityOwner>.Filter.Where(x => x.MallID == mallid&&!x.IsDel);
            if (status.HasValue) {
                filter = Builders<CommunityOwner>.Filter.And(filter, Builders<CommunityOwner>.Filter.Where(x => x.Status == status));
            }
            if (!string.IsNullOrEmpty(mobile)) {
                filter = Builders<CommunityOwner>.Filter.And(filter, Builders<CommunityOwner>.Filter.Where(x => x.Mobile == mobile));
            }
            var sort = Builders<CommunityOwner>.Sort.Descending(x => x.UpdateTime);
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
            EntityName = "Mc.Custom.Entity.Community.CommunityOwner")]
        public async Task<bool> UpdateOwner(long id, UpdateDefinition<CommunityOwner> update)
        {
            return await base.FindOneAndUpdateAsync(x => x.ID == id, update) !=null;
        }
    }
}
