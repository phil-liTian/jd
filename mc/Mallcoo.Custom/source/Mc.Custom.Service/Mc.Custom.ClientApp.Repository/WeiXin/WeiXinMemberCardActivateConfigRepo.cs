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
    public class WeiXinMemberCardActivateConfigRepo : CustomBaseRepository_Mongo<WeiXinMemberCardActivateConfig, long>
    {
        public async Task<WeiXinMemberCardActivateConfig> GetOneAsync(long mallID)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            return await GetAsync(filter);
        }
    }
}
