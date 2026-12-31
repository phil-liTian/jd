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
    public class ParkFeeInvoiceSetRepo : ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.ParkFeeInvoiceSet, string>
    {
        public async Task<Entity.ParkFeeInvoiceSet> GetModel(long mallId)
        {
            var filter = GetFilter(mallId);
            var Model = await GetAsync(filter, null, Sort.Descending(x => x.ID));
            return Model;
        }

        public FilterDefinition<Mc.Park.Entity.ParkFeeInvoiceSet> GetFilter(long mallId)
        {
            List<FilterDefinition<Entity.ParkFeeInvoiceSet>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeInvoiceSet>>();
            if (mallId > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallId));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.ParkFeeInvoiceSet", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateAsync(string id, Mc.Park.Entity.ParkFeeInvoiceSet entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }
    }
}
