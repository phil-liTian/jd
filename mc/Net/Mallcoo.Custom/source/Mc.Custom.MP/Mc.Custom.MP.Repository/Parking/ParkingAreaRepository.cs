using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Parking;
using Mc.Custom.Enum.Parking;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Parking
{
    public class ParkingAreaRepository : CustomBaseRepository_Mongo<ParkingArea, long>
    {
        public async Task<ParkingArea> GetAsync(long mallId, long id)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallId && o.ID == id));
        }
        public async Task<ParkingArea> GetFirstAsync(long mallId)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallId));
        }
        public async Task<bool> ExistsAsync(long mallId, long id)
        {
            return await ExistsAsync(Filter.Where(o => o.MallID == mallId && o.ID == id));
        }

        public async Task AddAsync(ParkingArea entity)
        {
            entity.CreateTime = DateTime.Now;
            await InsertAsync(entity);
        }

        public async Task UpdateAsync(ParkingArea entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<ParkingArea>.Update
                .Set(o => o.Name, entity.Name)
                .Set(o => o.ParkAreaCode, entity.ParkAreaCode)
                .Set(o => o.TrdParkId, entity.TrdParkId)
                .Set(o => o.TrdAreaId, entity.TrdAreaId)
                .Set(o => o.MallCardTypes, entity.MallCardTypes)
                .Set(o => o.IsGranted, entity.IsGranted)
                .Set(o => o.Address, entity.Address)
                .Set(o => o.RenewConfig, entity.RenewConfig)
                .Set(o => o.ReservationTimeConfig, entity.ReservationTimeConfig)
                .Set(o => o.IsTrdInventory, entity.IsTrdInventory)
                .Set(o => o.TrdParkingType, entity.TrdParkingType)
                .Set(o => o.InventoryCount, entity.InventoryCount)
                .Set(o => o.Inventory, entity.InventoryCount - entity.ReservationCount)
                //.Set(o => o.Inventory, entity.Inventory)
                //.Set(o => o.IsShow, entity.IsShow)
                //.Set(o => o.Amount, entity.Amount)
                //.Set(o => o.LeaseLimit, entity.LeaseLimit)
                //.Set(o => o.LeaseDateLimit, entity.LeaseDateLimit)
                //.Set(o => o.LeaseTimeLimit, entity.LeaseTimeLimit)
                .Set(o => o.ReservationTimeLimitNear, entity.ReservationTimeLimitNear)
                .Set(o => o.Rank, entity.Rank)
                .Set(o => o.RuleLink, entity.RuleLink)
                .Set(o => o.Image, entity.Image)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.Logs, entity.Logs)
                );
        }

        public async Task ChangeStatusAsync(ParkingArea entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<ParkingArea>.Update
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                );
        }

        public async Task<Tuple<List<ParkingArea>, long>> GetListAsync(long mallId, int pageIndex, int pageSize, string name, long? id, ParkingReservationDateLimit? leaseDateLimit)
        {
            var where = Filter.Where(o => o.MallID == mallId);
            if (!string.IsNullOrEmpty(name))
            {
                where = Filter.And(where, Filter.Regex(o => o.Name, name));
            }
            if (id.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.ID == id.Value));
            }
            //if (leaseDateLimit.HasValue)
            //{
            //    where = Filter.And(where, Filter.Where(o => o.LeaseDateLimit == leaseDateLimit.Value));
            //}
            var count = await base.CountAsync(where);
            var sort = Sort.Descending(x => x.ID);
            var list = await base.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<ParkingArea>, long>(list, count);
        }
        /// <summary>
        /// 后台调整权重
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public async Task ChangeRankAsync(ParkingArea entity, int rank)
        {
            var _entity = await GetAsync(entity.MallID, entity.ID);
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<ParkingArea>.Update
                .Set(o => o.Rank, rank)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                );
        }
        /// <summary>
        /// 后台调整库存
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<bool> ChangeInventoryAsync(ParkingArea entity, int num)
        {
            var _entity = await GetAsync(entity.MallID, entity.ID);
            if (_entity == null || (_entity.Inventory + num) < 0)
            {
                return false;
            }
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<ParkingArea>.Update
                .Set(o => o.Inventory, _entity.Inventory + num)
                .Set(o => o.InventoryCount, _entity.InventoryCount + num)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
            );
            return true;
        }

        /// <summary>
        /// 车位预约-恢复库存
        /// </summary>
        /// <param name="parkAreaId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<ParkingArea> IncInventory(long parkAreaId, int count)
        {
            var filter = Filter.Where(e => e.ID == parkAreaId);
            var updator = Update.Inc(e => e.Inventory, count)
                                                  .Inc(e => e.ReservationCount, -count);
            return await FindOneAndUpdateAsync(filter, updator);
        }
    }
}
