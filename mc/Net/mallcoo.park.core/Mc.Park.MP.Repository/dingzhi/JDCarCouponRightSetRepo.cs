using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class JDCarCouponRightSetRepo : ParkBase_OPLog_Repository_Mongo<JDCarCouponRightSet, string>
    {
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="entity"></param>
        /// <param name="oldEntity"></param>
        /// <param name="isUpset"></param>
        /// <returns></returns>
        public async Task UpdateAsync(string id, Mc.Park.Entity.JDCarCouponRightSet entity, BsonDocument oldEntity)
        {
            await base.UpdateAsync(x => x.ID == id, entity, oldEntity);
        }
    }
}
