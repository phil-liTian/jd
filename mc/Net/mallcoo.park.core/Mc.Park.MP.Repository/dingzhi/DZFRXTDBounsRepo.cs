using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class DZFRXTDBounsRepo: BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.DZFRXTDBouns, string>
    {
        public async Task<List<DZFRXTDBouns>> GetDZFRXTDBounsList(long mallId, long ParkID, int type = 0)
        {
            var filter = GetFilter(mallId, ParkID, type);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.MallID));
            return list;
        }

        public async Task<DZFRXTDBouns> GetDycData(long mallId, long ParkID, int type = 0)
        {
            var filter = GetFilter(mallId, ParkID, type);
            var entity = await GetAsync(filter, null, Sort.Descending(x => x.MallID));
            return entity;
        }

        public FilterDefinition<DZFRXTDBouns> GetFilter(long mallId, long ParkID, int type = 0)
        {
            List<FilterDefinition<DZFRXTDBouns>> filterList = new List<FilterDefinition<DZFRXTDBouns>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));
            filterList.Add(Filter.Where(x => x.ParkID == ParkID));
            filterList.Add(Filter.Where(x => x.Type == type));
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
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.DZFRXTDBouns", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateAsync(string id, Mc.Park.Entity.DZFRXTDBouns entity, bool isUpset = false)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <param name="isUpset"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.DZFRXTDBouns", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateOneAsync(string id, Mc.Park.Entity.DZFRXTDBouns entity, bool isUpset = false)
        {
            await base.UpdateOneAsync(x => x.ID == id, entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.DZFRXTDBouns", IDFieldType = IDFieldType.ObjectId)]
        public async Task InsertOneAsync(Mc.Park.Entity.DZFRXTDBouns entity)
        {
            await base.InsertAsync(entity);
        }
    }
}
