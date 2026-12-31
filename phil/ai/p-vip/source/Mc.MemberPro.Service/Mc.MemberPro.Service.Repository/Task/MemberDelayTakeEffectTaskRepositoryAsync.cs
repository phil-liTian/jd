using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 付费会员延迟生效任务表 仓储
    /// </summary>
    public class MemberDelayTakeEffectTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberDelayTakeEffectTask, string>
    {
        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task Add(MemberDelayTakeEffectTask task)
        {
            await InsertAsync(task);
        }

        /// <summary>
        /// 批量完成指定付费会员对应的延迟任务
        /// </summary>
        /// <param name="memberPlusID"></param>
        /// <returns></returns>
        public async Task FinishByMemberPlus(long memberPlusID)
        {
            var filter = Filter.Where(x => x.MemberPlusID == memberPlusID && !x.Finish);
            var update = Update.Set(x => x.Finish, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Desc, "作废历史未完成任务");

            await UpdateManyAsync(filter, update);
        }
    }
}
