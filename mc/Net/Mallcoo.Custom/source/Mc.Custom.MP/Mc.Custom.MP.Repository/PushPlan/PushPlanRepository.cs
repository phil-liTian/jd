using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons.Package;
using Mc.Custom.Entity.PushPlan;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class PushPlanRepository : CustomBaseRepository_Mongo<PushPlan, long>
    {
        /// <summary>
        /// 更新券包规则
        /// </summary>
        /// <param name="id"></param>
        /// <param name="package"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.PushPlan")]
        public async Task<bool> UpdatePushPlanAsync(long id, PushPlan update)
        {
            return await base.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }
    }
}
