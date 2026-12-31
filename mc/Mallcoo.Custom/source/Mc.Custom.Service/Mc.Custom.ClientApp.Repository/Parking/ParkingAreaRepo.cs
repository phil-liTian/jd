using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Parking;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Parking
{
    public class ParkingAreaRepo : CustomBaseRepository_Mongo<ParkingArea, long>
    {
        /// <summary>
        /// 获取配置的区域信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="parkAreaCode"></param>
        /// <returns></returns>
        public async Task<ParkingArea> GetAsync(long mallId, long id = 0, string parkAreaCode = "")
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            if (id != 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ID == id));
            }
            if (!string.IsNullOrWhiteSpace(parkAreaCode))
            {
                filter = Filter.And(filter, Filter.Where(o => o.ParkAreaCode == parkAreaCode));
            }
            return await GetAsync(filter);
        }
        /// <summary>
        /// 增减库存 - 第三方车位数据时则不变更库存(保险措施)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<ParkingArea> IncInventory(long id, int num)
        {
            var filter = Filter.Where(e => e.ID == id && !e.IsTrdInventory);
            var updator = Update.Inc(e => e.Inventory, num)
                                .Inc(e => e.ReservationCount, -num);
            return await FindOneAndUpdateAsync(filter, updator);
        }
    }
}
