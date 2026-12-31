using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.WeiXin;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class WeiXinMemberCardConfigRepository : CustomBaseRepository_Mongo<WeiXinMemberCardConfig, long>
    {
        public async Task<UpdateResult> UpdateMemberCardConfigAsync(Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfig weixinMemberCardConfig)
        {
            var filter = Filter.Where(o => o.ID == weixinMemberCardConfig.ID && o.MallID == weixinMemberCardConfig.MallID);

            return await UpdateOneAsync(filter, weixinMemberCardConfig);

        }

        public async Task InsertMemberCardConfigAsync(Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfig weixinMemberCardConfig)
        {
            await InsertAsync(weixinMemberCardConfig);
        }

        public async Task<List<WeiXinMemberCardConfig>> GetListAsync(long? mallID)
        {
            if (mallID.HasValue && mallID.Value > 0)
            {
                return await GetListAsync(Filter.Where(o => o.MallID == mallID.Value));
            }
            else
            {
                return await GetListAsync(Filter.Where(o => o.MallID > 0));
            }
        }
    }
}
