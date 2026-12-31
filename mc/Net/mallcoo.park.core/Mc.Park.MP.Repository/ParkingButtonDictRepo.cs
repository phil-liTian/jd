using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkingButtonDictRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.ParkingButtonDict, long>
    {
        /// <summary>
        /// 根据层级id获取Dict
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkingButtonDict>> GetList(int id)
        {
            var filter = GetFilter(id);
            var list = await GetListAsync(filter);
            return list;
        }

        public FilterDefinition<Mc.Park.Entity.ParkingButtonDict> GetFilter(int id)
        {
            List<FilterDefinition<Entity.ParkingButtonDict>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkingButtonDict>>();

            filterList.Add(Filter.Where(x => x.ParentID == id));
            filterList.Add(Filter.Where(x => x.Status == Enum.Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
