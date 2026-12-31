using Mallcoo.BzLog.AOP;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class DiscountMallRightsRepo : DiscountBaseRepository_Mongo<DiscountMallRights, long>
    {
        // <summary>
        /// 更新，接入BzLog
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <param name="isUpset"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.DiscountMallRights")]
        public async Task UpdateAsync(long id, Mc.Park.Entity.DiscountMallRights entity, bool isUpset = false)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, entity);
        }

    }
}
