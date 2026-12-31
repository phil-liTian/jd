using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Lease
{
    /// <summary>
    /// 物品租借--物品  增减库存加锁
    /// </summary>
    public class LeaseItemInfoRepo : CustomBaseRepository_Mongo<LeaseItemInfo, long>
    {
        /// <summary>
        /// 减库存 - 使用原子操作避免并发竞态
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <param name="addressId"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> DecInventory(long lid, int count, string addressId)
        {
            // 先校验库存是否充足
            var checkFilter = Filter.Where(e => e.ID == lid && e.Status == LeaseItemStatus.OnShelves);
            var result = await GetAsync(checkFilter);
            if (result == null)
            {
                return null;
            }
            var stock = result.StockAddressList.FirstOrDefault(d => d.AddressId == addressId);
            if (stock == null || stock.Count < count)
            {
                return null;
            }

            // 使用 MongoDB 数组过滤器原子更新，避免 Read-Modify-Write 竞态
            var filter = Filter.Where(e => e.ID == lid && e.Status == LeaseItemStatus.OnShelves)
                & Builders<LeaseItemInfo>.Filter.ElemMatch(
                    e => e.StockAddressList,
                    s => s.AddressId == addressId && s.Count >= count);

            var update = Builders<LeaseItemInfo>.Update
                .Inc(e => e.Inventory, -count)
                .Inc(e => e.ReservationCount, count)
                .Inc("StockAddressList.$.Count", -count);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 增库存 - 使用原子操作避免并发竞态
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <param name="stockAddress"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> IncInventory(long lid, int count, StockAddress stockAddress)
        {
            // 先检查该地址是否已存在
            var checkFilter = Filter.Where(e => e.ID == lid);
            var result = await GetAsync(checkFilter);
            if (result == null)
            {
                return null;
            }
            var existingStock = result.StockAddressList.FirstOrDefault(d => d.AddressId == stockAddress.AddressId);

            if (existingStock == null)
            {
                // 地址不存在，需要 Push 新元素（低频操作，竞态风险极小）
                stockAddress.Count = count;
                var pushUpdate = Builders<LeaseItemInfo>.Update
                    .Inc(e => e.Inventory, count)
                    .Inc(e => e.ReservationCount, -count)
                    .Push(e => e.StockAddressList, stockAddress);
                return await FindOneAndUpdateAsync(checkFilter, pushUpdate);
            }
            else
            {
                // 地址已存在，使用 positional $ 原子更新数组元素的 Count
                var filter = Filter.Where(e => e.ID == lid)
                    & Builders<LeaseItemInfo>.Filter.ElemMatch(
                        e => e.StockAddressList,
                        s => s.AddressId == stockAddress.AddressId);

                var update = Builders<LeaseItemInfo>.Update
                    .Inc(e => e.Inventory, count)
                    .Inc(e => e.ReservationCount, -count)
                    .Inc("StockAddressList.$.Count", count);

                return await FindOneAndUpdateAsync(filter, update);
            }
        }
    }
}
