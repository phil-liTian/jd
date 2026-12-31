using Mallcoo.BzLog.AOP;
using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.Entity.Invite;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MP.Repository
{
    public class InvitingActivityRepository : CustomBaseRepository_Mongo<InvitingActivity, long>
    {

        /// <summary>
        /// 更新邀请活动
        /// </summary>
        /// <param name="id"></param>
        /// <param name="invite"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 42,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Invite.Entity.Invite.InvitingActivity")]
        public async Task<bool> UpdateInvitingActivityAsync(long id, InvitingActivity update)
        {
            return await base.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }
        /// <summary>
        /// 更新邀请活动状态
        /// </summary>
        /// <param name = "id" ></ param >
        /// < param name="invite"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 42,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Invite.Entity.Invite.InvitingActivity")]
        public async Task<bool> UpdateInvitingActivityAsync(long id, UpdateDefinition<InvitingActivity> update)
        {
            return await base.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }

    }
}
