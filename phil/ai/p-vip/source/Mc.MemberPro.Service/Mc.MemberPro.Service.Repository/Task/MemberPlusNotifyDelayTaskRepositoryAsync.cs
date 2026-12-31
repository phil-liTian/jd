using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity.Taskz;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 付费会员延迟通知任务表 - 异步仓储
    /// </summary>
    public class MemberPlusNotifyDelayTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusNotifyDelayTask, long>
    {
        /// <summary>
        /// 增加一条任务
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <returns></returns>
        public async Task Add(MemberPlusNotifyDelayTask task)
        {
            await base.InsertAsync(task);
        }
    }
}
