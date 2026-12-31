using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.MP.Repository.Base;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Community
{
    public class CommunityWatermarkRepository : MLong_CustomRepostory<CommunityWatermark>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateWatermark(long id, UpdateDefinition<CommunityWatermark> update)
        {
            return await base.FindOneAndUpdateAsync(x => x.ID == id, update) != null;
        }
    }
}
