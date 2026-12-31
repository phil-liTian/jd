using Elasticsearch.Net.Specification.XPackApi;
using Mc.Park.Entity;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class PlateNoAndUserLimitRightRepo : BaseRepository.Mongo.ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.PlateNoAndUserLimitRight, string>
    {
        /// <summary>
        /// 获取实体
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PlateNoAndUserLimitRight> GetModel(string id)
        {
            return await GetAsync(x => x.ID == id);
        }

        public async Task<PlateNoAndUserLimitRight> GetModel(long MallID, long ParkID)
        {
            return await GetAsync(x => x.MallID == MallID && x.ParkID == ParkID);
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
        public async Task UpdateAsync(string id, Mc.Park.Entity.PlateNoAndUserLimitRight entity, BsonDocument oldEntity)
        {
            await base.UpdateAsync(x => x.ID == id, entity, oldEntity);
        }


    }
}
