using Mc.Park.BaseRepository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkDiscountSettingDicRepo : ParkBaseRepository_Mongo<Mc.Park.Entity.ParkDiscountSettingDic, long>
    {
        /// <summary>
        ///  根据层级优惠名称获取Dict
        /// </summary>
        /// <param name="discoutnName"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkDiscountSettingDic>> GetList(string discoutnName)
        {
            var filter = GetFilter(discoutnName);
            var list = await GetListAsync(filter);
            return list;
        }

        public FilterDefinition<Mc.Park.Entity.ParkDiscountSettingDic> GetFilter(string discoutnName)
        {
            List<FilterDefinition<Entity.ParkDiscountSettingDic>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkDiscountSettingDic>>();

            filterList.Add(Filter.Where(x => x.DiscountName == discoutnName));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
