using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Park.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class XFCMemberRightSetRepo : BaseRepository.Mongo.ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.XFCMemberRightRightSet, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public async Task<XFCMemberRightRightSet> GetModel(long mallId, long parkId)
        {
            return await GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        public async Task<List<XFCMemberRightRightSet>> GetDZFRXTDBounsList(long mallId, long ParkID, int type = 0)
        {
            var filter = GetFilter(mallId, ParkID, type);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.MallID));
            return list;
        }

        public async Task<XFCMemberRightRightSet> GetDycData(long mallId, long ParkID, int type = 0)
        {
            var filter = GetFilter(mallId, ParkID, type);
            var entity = await GetAsync(filter, null, Sort.Descending(x => x.MallID));
            return entity;
        }

        public FilterDefinition<XFCMemberRightRightSet> GetFilter(long mallId, long ParkID, int type = 0)
        {
            List<FilterDefinition<XFCMemberRightRightSet>> filterList = new List<FilterDefinition<XFCMemberRightRightSet>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));
            filterList.Add(Filter.Where(x => x.ParkID == ParkID));
            var filter = Filter.And(filterList);
            return filter;
        }

        // <summary>
        /// 更新，接入BzLog
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <param name="isUpset"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.XFCMemberRightRightSet", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateAsync(string id, long mallId, Mc.Park.Entity.XFCMemberRightRightSet entity, BsonDocument oldEntity, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id && x.MallID == mallId, entity, oldEntity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <param name="isUpset"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.XFCMemberRightRightSet", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateOneAsync(string id, Mc.Park.Entity.XFCMemberRightRightSet entity, bool isUpset = false)
        {
            await base.UpdateOneAsync(x => x.ID == id, entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.XFCMemberRightRightSet", IDFieldType = IDFieldType.ObjectId)]
        public async Task InsertOneAsync(Mc.Park.Entity.XFCMemberRightRightSet entity)
        {
            await base.InsertAsync(entity);
        }
    }
}
