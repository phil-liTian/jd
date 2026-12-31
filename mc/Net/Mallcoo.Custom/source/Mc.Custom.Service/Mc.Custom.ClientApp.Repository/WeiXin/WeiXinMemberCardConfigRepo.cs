using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.WeiXin;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.WeiXin
{
    public class WeiXinMemberCardConfigRepo : CustomBaseRepository_Mongo<WeiXinMemberCardConfig, long>
    {
        public async Task<WeiXinMemberCardConfig> GetOneAsync(long mallID, string card_id = null)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (!string.IsNullOrEmpty(card_id))
            {
                filter = Filter.And(filter, Filter.Where(o => o.card_id == card_id));
            }
            return await GetAsync(filter);
        }
    }
}
