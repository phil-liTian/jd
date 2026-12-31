using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 付费会员生命周期 - 异步仓储
    /// </summary>
    public class MemberPlusLifeCycleRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusLifeCycle, string>
    {
        /// <summary>
        /// 批量新增付费会员生命周期数据
        /// </summary>
        /// <param name="memberPlusLifeCycleList">付费会员生命周期实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<MemberPlusLifeCycle> memberPlusLifeCycleList)
        {
            await base.InsertBatchAsync(memberPlusLifeCycleList);
        }

        /// <summary>
        /// 新增付费会员生命周期数据
        /// </summary>
        /// <param name="entity">付费会员生命周期实体</param>
        /// <returns></returns>
        public async Task Add(MemberPlusLifeCycle entity)
        {
            await InsertAsync(entity);
        }
    }
}
