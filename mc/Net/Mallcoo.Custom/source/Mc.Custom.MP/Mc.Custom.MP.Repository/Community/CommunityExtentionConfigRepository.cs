using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Community
{
    /// <summary>
    /// 社群的研发配置
    /// </summary>
    public class CommunityExtentionConfigRepository: CustomBaseRepository_Mongo<CommunityExtentionConfig, long>
    {
        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.Community.CommunityExtentionConfig")]
        public async Task<bool> UpdateExtentionConfig(long id, UpdateDefinition<CommunityExtentionConfig> update)
        {
            return await base.FindOneAndUpdateAsync(x => x.ID == id, update) != null;
        }

        /// <summary>
        /// 根据mallid获取研发配置
        /// </summary>
        /// <returns></returns>
        public async Task<CommunityExtentionConfig> GetExtentionConfigByMallID(long MallID)
        {
            return await base.GetAsync(x => x.MallID==MallID);
        }
    }
}
