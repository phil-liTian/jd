using Mc.Content.BaseRepository.Mongo;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.Repository
{
    /// <summary>
    /// 商场配置
    /// </summary>
    public class SPMallConfigRepo : MallSPBaseRepository_Mongo<MallConfig, long>
    {
        /// <summary>
        /// 查询商场配置【返回是否开启遮罩广告、浮动广告】
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallConfig> GetConfigAsync(long mallID)
        {
            var result = await base.GetAsync(x => x.MallID == mallID, includeFieldExp: x => new { x.ID, x.IsOpenAdsMask, x.IsOpenAdsFloat });
            return result;
        }
    }
}
