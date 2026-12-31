using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.Enum;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 兑换码自动生成任务表 - 异步仓储
    /// </summary>
    public class RedeemCodeGenerateTaskRepAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<RedeemCodeGenerateTask, string>
    {
        /// <summary>
        /// 获取指定条数激活状态的兑换码自动生成任务数据
        /// </summary>
        /// <param name="limit">指定条数</param>
        /// <returns></returns>
        public async Task<List<RedeemCodeGenerateTask>> GetListByActive(int limit)
        {
            return await base.GetListAsync(x => x.GenerateStatus ==GenerateStatus.Active, limit: limit);
        }

        /// <summary>
        ///  兑换码自动生成任务完成（状态更新为已完成）
        /// </summary>
        /// <param name="ids">兑换码自动生成任务ID集合</param>
        /// <returns></returns>
        public async Task TaskComplete(List<string> ids)
        {
            await base.UpdateManyAsync(x => ids.Contains(x.ID),
                x => x.Set(m => m.GenerateStatus, GenerateStatus.Completed));
        }
    }
}
