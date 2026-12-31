using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 付费会员配置表 - 异步仓储
    /// </summary>
    public class MemberPlusConfigRepositoryAsync : MemberProBaseRepositoryAsync_Mongo<MemberPlusConfig, long>
    {
        /// <summary>
        /// 获取指定商场的付费会员配置实体
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MemberPlusConfig> GetByMallID(long mallID)
        {
            return await base.GetAsync(x => x.MallID == mallID && !x.Del && x.Status == 1, x => new { x.ID, x.MallID, x.Title,x.SubTitle,x.Label,x.AgreementName,x.Agreement });
        }
    }
}
