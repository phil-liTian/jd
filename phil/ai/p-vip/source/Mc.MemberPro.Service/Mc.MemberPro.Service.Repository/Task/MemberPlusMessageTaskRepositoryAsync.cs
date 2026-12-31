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
    /// 付费会员发送消息任务表 - 异步仓储
    /// </summary>
    public class MemberPlusMessageTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusMessageTask, string>
    {
        /// <summary>
        /// 增加一条等待处理的任务
        /// </summary>
        /// <param name="memberPlusMessageTask"></param>
        /// <returns></returns>
        public async Task Add(MemberPlusMessageTask memberPlusMessageTask)
        {
            await base.InsertAsync(memberPlusMessageTask);
        }
    }
}
