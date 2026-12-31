using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Park.BaseRepository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkOfflineDeductionTypesRepo : ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.ParkOfflineDeductionTypes, string>
    {
        public async Task<Entity.ParkOfflineDeductionTypes> GetByMallID(long mallId)
        {
            var filter = GetFilter(mallId);
            var list = await GetAsync(filter, null, Sort.Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<Mc.Park.Entity.ParkOfflineDeductionTypes> GetFilter(long mallId)
        {
            List<FilterDefinition<Entity.ParkOfflineDeductionTypes>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkOfflineDeductionTypes>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));

            var filter = Filter.And(filterList);
            return filter;
        }

        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.ParkOfflineDeductionTypes", IDFieldName = "_id", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateAsync(string id, Mc.Park.Entity.ParkOfflineDeductionTypes entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }

    }
}
