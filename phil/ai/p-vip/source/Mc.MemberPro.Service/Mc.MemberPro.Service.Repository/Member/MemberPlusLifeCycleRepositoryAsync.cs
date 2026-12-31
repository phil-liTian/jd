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
    /// 付费会员生命周期 - 异步仓储
    /// </summary>
    public class MemberPlusLifeCycleRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusLifeCycle, string>
    {
        /// <summary>
        /// 新增一条付费会员生命周期
        /// </summary>
        /// <param name="memberPlusLifeCycle"></param>
        /// <returns></returns>
        public async Task Add(MemberPlusLifeCycle memberPlusLifeCycle)
        {
            await base.InsertAsync(memberPlusLifeCycle);
        }
    }
}
