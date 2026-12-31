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
    /// 付费会员通知任务表 - 异步仓储
    /// </summary>
    public class MemberPlusNotifyTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusNotifyTask, long>
    {
        /// <summary>
        /// 增加一条付费会员通知任务
        /// </summary>
        /// <param name="memberProNotifyTask">付费会员通知任务实体</param>
        /// <returns></returns>
        public async Task Add(MemberPlusNotifyTask memberProNotifyTask)
        {
            await base.InsertAsync(memberProNotifyTask);
        }
    }
}
