using Mc.Park.Entity;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class HengLongLimitRightRepo : BaseRepository.Mongo.ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.HengLongLimitRight, string>
    {
        /// <summary>
        /// 获取实体
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<HengLongLimitRight> GetModel(string id)
        {
            return await GetAsync(x => x.ID == id);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="entity"></param>
        /// <param name="oldEntity"></param>
        /// <param name="isUpset"></param>
        /// <returns></returns>
        public async Task UpdateAsync(string id, Mc.Park.Entity.HengLongLimitRight entity, BsonDocument oldEntity)
        {
            await base.UpdateAsync(x => x.ID == id, entity, oldEntity);
        }


    }

    public class HengLongMallSetRepo : BaseRepository.Mongo.ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.HengLongMallSet, string>
    {
        public async Task<HengLongMallSet> GetModel(string id)
        {
            return await GetAsync(x => x.ID == id);
        }

        public async Task UpdateAsync(string id, Mc.Park.Entity.HengLongMallSet entity, BsonDocument oldEntity)
        {
            await base.UpdateAsync(x => x.ID == id, entity, oldEntity);
        }


    }


}
