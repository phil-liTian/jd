using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Lease
{
    public class LeaseItemInfoRepository : CustomBaseRepository_Mongo<LeaseItemInfo, long>
    {
        public async Task<LeaseItemInfo> GetAsync(long mallId, long id)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallId && o.ID == id));
        }
        public async Task<bool> ExistsAsync(long mallId, long id)
        {
            return await ExistsAsync(Filter.Where(o => o.MallID == mallId && o.ID == id));
        }

        public async Task AddAsync(LeaseItemInfo entity)
        {
            entity.CreateTime = DateTime.Now;
            //默认已下架
            entity.Status = LeaseItemStatus.OutShelves;
            await InsertAsync(entity);
        }

        [BzLogAdviceAsync(
             BzType = 37,
             ConnName = "MongoDB_SP_Mall",
             DBName = "SP_Custom",
             EntityName = "Mc.Custom.Entity.Lease.LeaseItemInfo")]
        public async Task UpdateAsync(LeaseItemInfo entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.Name, entity.Name)
                .Set(o => o.Inventory, entity.Inventory)
                .Set(o => o.IsShow, entity.IsShow)
                .Set(o => o.Amount, entity.Amount)
                .Set(o => o.CardLevelAmountList, entity.CardLevelAmountList)
                .Set(o => o.LeaseLimit, entity.LeaseLimit)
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
                .Set(o => o.OverTimeMoneyLimit, entity.OverTimeMoneyLimit)
                .Set(o => o.ServiceCharge, entity.ServiceCharge)
                .Set(o => o.StockAddressList, entity.StockAddressList)
                .Set(o => o.ItemRemark, entity.ItemRemark)
                .Set(o => o.MemberCardConfigList, entity.MemberCardConfigList)
                .Set(o => o.UpgradeUrl, entity.UpgradeUrl)
                );
        }
        public async Task UpdateAddressListAsync(LeaseItemInfo entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.StockAddressList, entity.StockAddressList)
                );
        }

        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.Lease.LeaseItemInfo")]
        public async Task ChangeStatusAsync(LeaseItemInfo entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                );
        }

        public async Task<Tuple<List<LeaseItemInfo>, long>> GetListAsync(long mallId, int pageIndex, int pageSize, string name, long? id, LeaseDateLimit? leaseDateLimit, LeaseItemStatus? leaseItemStatus, LeaseItemListSortType leaseItemListSortType = LeaseItemListSortType.IdDesc)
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
            if (leaseDateLimit.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.LeaseDateLimit == leaseDateLimit.Value));
            }
            if (leaseItemStatus.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.Status == leaseItemStatus.Value));
            }
            else
            {
                where = Filter.And(where, Filter.Where(o => o.Status != LeaseItemStatus.Delete));
            }
            var count = await base.CountAsync(where);
            var sort = Sort.Descending(x => x.ID);
            switch (leaseItemListSortType)
            {
                case LeaseItemListSortType.IdAsc:
                    sort = Sort.Ascending(x => x.ID);
                    break;
                case LeaseItemListSortType.IdDesc:
                    sort = Sort.Descending(x => x.ID);
                    break;
                case LeaseItemListSortType.InventoryAsc:
                    sort = Sort.Ascending(x => x.Inventory).Descending(o => o.ID);
                    break;
                case LeaseItemListSortType.InventoryDesc:
                    sort = Sort.Descending(x => x.Inventory).Descending(o => o.ID);
                    break;
                case LeaseItemListSortType.RankAsc:
                    sort = Sort.Ascending(x => x.Rank).Descending(o => o.ID);
                    break;
                case LeaseItemListSortType.RankDesc:
                    sort = Sort.Descending(x => x.Rank).Descending(o => o.ID);
                    break;
            }
            var list = await base.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<LeaseItemInfo>, long>(list, count);
        }
        /// <summary>
        /// 后台调整权重
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.Lease.LeaseItemInfo")]
        public async Task ItemChangeRankAsync(LeaseItemInfo entity, int rank)
        {
            var _entity = await GetAsync(entity.MallID, entity.ID);
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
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
            await FindOneAndUpdateAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
                .Set(o => o.Inventory, _entity.Inventory + num)
                .Set(o => o.InventoryCount, _entity.InventoryCount + num)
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
        [BzLogAdviceAsync(
              BzType = 37,
              ConnName = "MongoDB_SP_Mall",
              DBName = "SP_Custom",
              EntityName = "Mc.Custom.Entity.Lease.LeaseItemInfo")]
        public async Task<bool> ItemChangeStockAddressInventoryAsync(LeaseItemInfo entity)
        {
            var _entity = await GetAsync(entity.MallID, entity.ID);
            if (_entity == null || entity.StockAddressList.Count < 0)
            {
                return false;
            }
            await FindOneAndUpdateAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<LeaseItemInfo>.Update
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
            var filter = Filter.Where(e => e.ID == lid)
                & Builders<LeaseItemInfo>.Filter.ElemMatch(
                    e => e.StockAddressList,
                    s => s.AddressId == addressId);

            var update = Builders<LeaseItemInfo>.Update
                .Inc(e => e.Inventory, count)
                .Inc(e => e.ReservationCount, -count)
                .Inc("StockAddressList.$.Count", count);

            return await FindOneAndUpdateAsync(filter, update);
        }
    }
}
