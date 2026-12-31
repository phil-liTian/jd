using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.Util;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Lease
{
    /// <summary>
    /// 物品租借--物品  增减库存加锁
    /// </summary>
    public class LeaseItemInfoRepo 
    {

        private static CustomBaseRepository_Mongo<LeaseItemInfo, long> leaseItemInfoRepo 
            = ServiceContainer.Resolve<CustomBaseRepository_Mongo<LeaseItemInfo, long>>();


        public CustomBaseRepository_Mongo<LeaseItemInfo, long>  Repository()
        {
            return leaseItemInfoRepo;
        }

        /// <summary>
        /// 减库存
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> DecInventory(long lid, int count, string addressId)
        {
            var filter = Builders<LeaseItemInfo>.Filter.Where(e => e.ID == lid && e.Status == LeaseItemStatus.OnShelves);// && e.Inventory >= count
            var result = await leaseItemInfoRepo.GetAsync(filter);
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
            var updator = Builders<LeaseItemInfo>.Update.Inc(e => e.Inventory, -count)
                                                  .Inc(e => e.ReservationCount, count).Set(d => d.StockAddressList, result.StockAddressList);
            return await leaseItemInfoRepo.FindOneAndUpdateAsync(filter, updator);
        }

        /// <summary>
        /// 增库存
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> IncInventory(long lid, int count, StockAddress stockAddress)
        {
            var filter = Builders<LeaseItemInfo>.Filter.Where(e => e.ID == lid);
            var result = await leaseItemInfoRepo.GetAsync(filter);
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
            var updator = Builders<LeaseItemInfo>.Update.Inc(e => e.Inventory, count)
                                                  .Inc(e => e.ReservationCount, -count)
                                                  .Set(d => d.StockAddressList, result.StockAddressList);
            return await leaseItemInfoRepo.FindOneAndUpdateAsync(filter, updator);
        }

        public async Task<LeaseItemInfo> GetAsync(Expression<Func<LeaseItemInfo, bool>> filter)
        {
            return await leaseItemInfoRepo.GetAsync(filter);
        }


        /// <summary>
        /// 租借流程-恢复库存
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> IncInventory(long lid, int count, string addressId)
        {
            var filter = Builders<LeaseItemInfo>.Filter.Where(e => e.ID == lid);
            var result = await leaseItemInfoRepo.GetAsync(filter);
            var stock = result.StockAddressList.FirstOrDefault(d => d.AddressId == addressId);
            stock.Count = stock.Count + count;
            var updator = Builders<LeaseItemInfo>.Update.Inc(e => e.Inventory, count)
                                                  .Inc(e => e.ReservationCount, -count).Set(d => d.StockAddressList, result.StockAddressList);
            return await leaseItemInfoRepo.FindOneAndUpdateAsync(filter, updator);
        }
    }
}
