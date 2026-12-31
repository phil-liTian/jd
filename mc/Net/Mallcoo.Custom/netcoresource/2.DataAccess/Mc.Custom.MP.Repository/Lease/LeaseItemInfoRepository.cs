using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Lease
{
    public class LeaseItemInfoRepository 
    {
        private static CustomBaseRepository_Mongo<LeaseItemInfo, long> leaseItemInfoRepo
                            = ServiceContainer.Resolve<CustomBaseRepository_Mongo<LeaseItemInfo, long>>();

        public CustomBaseRepository_Mongo<LeaseItemInfo, long> Repository()
        {
            return leaseItemInfoRepo;
        }
        public async Task<LeaseItemInfo> GetAsync(long mallId, long id)
        {
            return await leaseItemInfoRepo.GetAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == mallId && o.ID == id));
        }
        public async Task<bool> ExistsAsync(long mallId, long id)
        {
            return await leaseItemInfoRepo.ExistsAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == mallId && o.ID == id));
        }

        public async Task AddAsync(LeaseItemInfo entity)
        {
            entity.CreateTime = DateTime.Now;
            //默认已下架
            entity.Status = LeaseItemStatus.OutShelves;
            await leaseItemInfoRepo.InsertAsync(entity);
        }

        public async Task UpdateAsync(LeaseItemInfo entity)
        {
            await leaseItemInfoRepo.UpdateOneAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.Name, entity.Name)
                .Set(o => o.Inventory, entity.Inventory)
                .Set(o => o.IsShow, entity.IsShow)
                .Set(o => o.Amount, entity.Amount)
                .Set(o => o.CardLevelAmountList, entity.CardLevelAmountList)
                //.Set(o => o.LeaseLimit, entity.LeaseLimit)
                //.Set(o => o.LeaseDateLimit, entity.LeaseDateLimit)
                //.Set(o => o.LeaseTimeLimit, entity.LeaseTimeLimit)
                .Set(o => o.Rank, entity.Rank)
                .Set(o => o.Image, entity.Image)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.IsOpenMemberCardConfig, entity.IsOpenMemberCardConfig)
                .Set(o => o.IsOpenBonusExchange, entity.IsOpenBonusExchange)
                .Set(o => o.IsLossReturned, entity.IsLossReturned)
                .Set(o => o.OverTimeMoney, entity.OverTimeMoney)
                .Set(o => o.ServiceCharge, entity.ServiceCharge)
                .Set(o => o.StockAddressList, entity.StockAddressList)
                .Set(o => o.ItemRemark, entity.ItemRemark)
                .Set(o => o.OverTimeMoney, entity.OverTimeMoney)
                .Set(o => o.MemberCardConfigList, entity.MemberCardConfigList)
                .Set(o => o.UpgradeUrl, entity.UpgradeUrl)
                );
        }
        public async Task UpdateAddressListAsync(LeaseItemInfo entity)
        {
            await leaseItemInfoRepo.UpdateOneAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.StockAddressList, entity.StockAddressList)
                );
        }

        public async Task ChangeStatusAsync(LeaseItemInfo entity)
        {
            await leaseItemInfoRepo.UpdateOneAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                );
        }

        public async Task<Tuple<List<LeaseItemInfo>, long>> GetListAsync(long mallId, int pageIndex, int pageSize, string name, long? id, LeaseDateLimit? leaseDateLimit, LeaseItemStatus? leaseItemStatus, LeaseItemListSortType leaseItemListSortType = LeaseItemListSortType.IdDesc)
        {
            var where = Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == mallId);
            if (!string.IsNullOrEmpty(name))
            {
                where = Builders<LeaseItemInfo>.Filter.And(where, Builders<LeaseItemInfo>.Filter.Regex(o => o.Name, name));
            }
            if (id.HasValue)
            {
                where = Builders<LeaseItemInfo>.Filter.And(where, Builders<LeaseItemInfo>.Filter.Where(o => o.ID == id.Value));
            }
            if (leaseDateLimit.HasValue)
            {
                where = Builders<LeaseItemInfo>.Filter.And(where, Builders<LeaseItemInfo>.Filter.Where(o => o.LeaseDateLimit == leaseDateLimit.Value));
            }
            if (leaseItemStatus.HasValue)
            {
                where = Builders<LeaseItemInfo>.Filter.And(where, Builders<LeaseItemInfo>.Filter.Where(o => o.Status == leaseItemStatus.Value));
            }
            else
            {
                where = Builders<LeaseItemInfo>.Filter.And(where, Builders<LeaseItemInfo>.Filter.Where(o => o.Status != LeaseItemStatus.Delete));
            }
            var count = await leaseItemInfoRepo.CountAsync(where);
            var sort = Builders<LeaseItemInfo>.Sort.Descending(x => x.ID);
            switch (leaseItemListSortType)
            {
                case LeaseItemListSortType.IdAsc:
                    sort = Builders<LeaseItemInfo>.Sort.Ascending(x => x.ID);
                    break;
                case LeaseItemListSortType.IdDesc:
                    sort = Builders<LeaseItemInfo>.Sort.Descending(x => x.ID);
                    break;
                case LeaseItemListSortType.InventoryAsc:
                    sort = Builders<LeaseItemInfo>.Sort.Ascending(x => x.Inventory).Descending(o => o.ID);
                    break;
                case LeaseItemListSortType.InventoryDesc:
                    sort = Builders<LeaseItemInfo>.Sort.Descending(x => x.Inventory).Descending(o => o.ID);
                    break;
                case LeaseItemListSortType.RankAsc:
                    sort = Builders<LeaseItemInfo>.Sort.Ascending(x => x.Rank).Descending(o => o.ID);
                    break;
                case LeaseItemListSortType.RankDesc:
                    sort = Builders<LeaseItemInfo>.Sort.Descending(x => x.Rank).Descending(o => o.ID);
                    break;
            }
            var list = await leaseItemInfoRepo.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<LeaseItemInfo>, long>(list, count);
        }
        /// <summary>
        /// 后台调整权重
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public async Task ItemChangeRankAsync(LeaseItemInfo entity, int rank)
        {
            var _entity = await GetAsync(entity.MallID, entity.ID);
            await leaseItemInfoRepo.UpdateOneAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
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
        public async Task<bool> ItemChangeInventoryAsync(LeaseItemInfo entity, int num)
        {
            var _entity = await GetAsync(entity.MallID, entity.ID);
            if (_entity == null || (_entity.Inventory + num) < 0)
            {
                return false;
            }
            await leaseItemInfoRepo.FindOneAndUpdateAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Inc(o => o.Inventory, num)
                .Inc(o => o.InventoryCount, num)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
            );
            return true;
        }
        /// <summary>
        /// 后台调整库存
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> ItemChangeStockAddressInventoryAsync(LeaseItemInfo entity)
        {
            var _entity = await GetAsync(entity.MallID, entity.ID);
            if (_entity == null || entity.StockAddressList.Count < 0)
            {
                return false;
            }
            await leaseItemInfoRepo.FindOneAndUpdateAsync(Builders<LeaseItemInfo>.Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.Inventory, entity.Inventory)
                .Set(o => o.StockAddressList, entity.StockAddressList)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
            );
            return true;
        }

        /// <summary>
        /// 租借流程-恢复库存 - 使用原子操作避免并发竞态
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="count"></param>
        /// <param name="addressId"></param>
        /// <returns></returns>
        public async Task<LeaseItemInfo> IncInventory(long lid, int count, string addressId)
        {
            // 使用 positional $ 原子更新数组元素的 Count，避免 Read-Modify-Write 竞态
            var filter = Builders<LeaseItemInfo>.Filter.Where(e => e.ID == lid)
                & Builders<LeaseItemInfo>.Filter.ElemMatch(
                    e => e.StockAddressList,
                    s => s.AddressId == addressId);

            var update = Builders<LeaseItemInfo>.Update
                .Inc(e => e.Inventory, count)
                .Inc(e => e.ReservationCount, -count)
                .Inc("StockAddressList.$.Count", count);

            return await leaseItemInfoRepo.FindOneAndUpdateAsync(filter, update);
        }
    }
}
