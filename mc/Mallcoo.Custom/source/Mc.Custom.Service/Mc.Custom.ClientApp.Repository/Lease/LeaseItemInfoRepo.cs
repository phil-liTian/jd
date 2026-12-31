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
        /// 减库存
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> DecInventory(long lid, int count, string addressId)
        {
            var filter = Filter.Where(e => e.ID == lid && e.Status == LeaseItemStatus.OnShelves);// && e.Inventory >= count
            var result = await GetAsync(filter);
            if (result == null)
            {
                return null;
            }
            var stock = result.StockAddressList.FirstOrDefault(d => d.AddressId == addressId);
            if (stock == null || stock.Count < count)
            {
                return null;
            }

            stock.Count = stock.Count - count;
            var updator = Update.Inc(e => e.Inventory, -count)
                                                  .Inc(e => e.ReservationCount, count).Set(d => d.StockAddressList, result.StockAddressList);
            return await FindOneAndUpdateAsync(filter, updator);
        }

        /// <summary>
        /// 增库存
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> IncInventory(long lid, int count, StockAddress stockAddress)
        {
            var filter = Filter.Where(e => e.ID == lid);
            var result = await GetAsync(filter);
            var stock = result.StockAddressList.FirstOrDefault(d => d.AddressId == stockAddress.AddressId);
            if (stock == null)
            {
                stockAddress.Count = 1;
                result.StockAddressList.Add(stockAddress);
            }
            else
            {
                stock.Count = stock.Count + count;

            }
            var updator = Update.Inc(e => e.Inventory, count)
                                                  .Inc(e => e.ReservationCount, -count)
                                                  .Set(d => d.StockAddressList, result.StockAddressList);
            return await FindOneAndUpdateAsync(filter, updator);
        }
    }
}
