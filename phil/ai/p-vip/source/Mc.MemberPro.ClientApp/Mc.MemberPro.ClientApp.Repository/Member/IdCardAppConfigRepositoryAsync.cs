using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 实名认证配置
    /// </summary>
    public class IdCardAppConfigRepositoryAsync : MemberProBaseRepositoryAsync_Mongo<IdCardAppConfig, long>
    {
        /// <summary>
        /// 获取是否需要实名认证
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IdCardAppConfig> GetCheckCard(long mallID)
        {
            return await GetAsync(x => x.MallID == mallID && !x.Del && x.Status == 1, x => new { x.IsCheckIdCard, x.CheckIdCardType, x.IncomeVisible });
        }
    }
}
