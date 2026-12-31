using Mc.Content.BaseRepository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    public class SPMallConfigRepo : MallSPBaseRepository_Mongo<MallConfig, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<MallConfig> GetConfigAsync(long mallID)
        {
            var result = await base.GetAsync(x => x.MallID == mallID, includeFieldExp: x => new { x.ID, x.IsOpenAdsMask, x.IsOpenAdsFloat });
            return result;
        }


        public async Task<MallConfig> GetByMallId(long mallId)
        {
            var d = await GetAsync(x => x.MallID == mallId);
            return d;
        }


    }
}
