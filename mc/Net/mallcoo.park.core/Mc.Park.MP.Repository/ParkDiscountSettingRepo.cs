using Mallcoo.BzLog.AOP;
using Mc.Park.BaseRepository.Mongo;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkDiscountSettingRepo : ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.ParkDiscountSetting, long>//BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.ParkDiscountSetting, long>
    {
        public async Task<List<Entity.ParkDiscountSetting>> GetSortList(long mallID, long parkID)
        {
            var filter = GetFilterSort(mallID, parkID);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.SortWeight).Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<Mc.Park.Entity.ParkDiscountSetting> GetFilterSort(long mallID, long parkID)
        {
            List<FilterDefinition<Entity.ParkDiscountSetting>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkDiscountSetting>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.PID == parkID && !x.IsStandard));

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<Entity.ParkDiscountSetting>> GetList(string discoutnName, bool? isOpen = null, long parkID = 0)
        {
            var filter = GetFilter(discoutnName, isOpen, parkID);
            var list = await GetListAsync(filter);
            return list;
        }

        public FilterDefinition<Mc.Park.Entity.ParkDiscountSetting> GetFilter(string discoutnName, bool? isOpen = null, long parkID = 0)
        {
            List<FilterDefinition<Entity.ParkDiscountSetting>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkDiscountSetting>>();
            if (parkID > 0)
            {
                filterList.Add(Filter.Where(x => x.PID == parkID));
            }
            filterList.Add(Filter.Where(x => x.DiscountName == discoutnName));
            if (isOpen.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IsOpen == isOpen.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.ParkDiscountSetting")]
        public async Task UpdateAsync(long id, Mc.Park.Entity.ParkDiscountSetting entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }
    }
}
