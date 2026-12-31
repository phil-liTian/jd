

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MallCardUpDeQueueRepo : ClientUserBaseRepository_Mongo<MallCardUpDeQueue, long>
    {
        public async Task AddAndUpdateUpDeQueue(long mallID, long userID,long currentMemberCardConfigID)
        {
            var mcud = await GetAsync(t => t.MallID == mallID && t.UserID == userID);
            if (mcud == null)
            {
                //等级降级处理，由服务定时计算降级
                var mallCardUpDeQueue = new MallCardUpDeQueue()
                {
                    MallID = mallID,
                    UserID = userID,
                     CurrentMemberCardConfigID= currentMemberCardConfigID
                };
                await InsertAsync(mallCardUpDeQueue);
            }
            else
            {
                mcud.UpdateTime = DateTime.Now;
                await UpdateOneAsync(t => t.ID == mcud.ID, mcud);
            }
        }

    }
}
