using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Driver;

namespace Mc.Content.ClientApp.Repository.CM
{
    public class CMServiceItemRepo : ContentBaseRepository_Mongo<CMServiceItem, long>
    {
        public async Task<CMServiceItem> GetCMServiceItemDetial(long ID)
        {
            var filterList = new List<FilterDefinition<CMServiceItem>>() { Filter.Eq(t => t.ID, ID) };
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            var filter = Filter.And(filterList);
            var result = await GetAsync(filter);

            return result;
        }

        /// <summary>
        /// 服务事项列表
        /// </summary>
        /// <param name="CMServiceID"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<CMServiceItem>> GetCMServiceItemList(long CMServiceID,long mallId)
        {
            var filterList = new List<FilterDefinition<CMServiceItem>>() { Filter.Eq(t => t.MallID, mallId) };
            filterList.Add(Filter.Eq(t => t.ServiceID, CMServiceID));
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            var filter = Filter.And(filterList);
            SortDefinition<CMServiceItem> sort = Sort.Descending(t => t.ID);

            var result = await GetListAsync(filter, sort: sort);

            return result;
        }

        /// <summary>
        /// 服务事项中客户消费信息列表
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ItemConsume>> GetItemConsumeList(long userID, long mallId)
        {
            var filterList = new List<FilterDefinition<CMServiceItem>>() { Filter.Eq(t => t.MallID, mallId) };
            filterList.Add(Filter.Eq(t => t.UserID, userID));
            filterList.Add(Filter.Eq(t => t.ItemType, ItemType.Consume));
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            var filter = Filter.And(filterList);
            SortDefinition<CMServiceItem> sort = Sort.Descending(t => t.ID);

            var result = await GetListAsync(filter, sort: sort);
            var d =result.Select(x => new ItemConsume {
                TradeID =x.ItemConsume.TradeID,
                TradeNo =x.ItemConsume.TradeNo,
                ShopID=x.ItemConsume.ShopID,
                ShopName = x.ItemConsume.ShopName,
                Amount =x.ItemConsume.Amount,
                TradeTime =x.ItemConsume.TradeTime,
                Bonus= x.ItemConsume.Bonus
            }
            ).ToList();
            return d;
        }

        /// <summary>
        /// 新增服务事项
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertCMServiceItemAsync(CMServiceItem entity)
        {
            await InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
            {

                return false;
            }

        }

        /// <summary>
        /// 修改服务事项
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> ModifyCMServiceItem(CMServiceItem entity)
        {
            var filter = Filter.Eq(nameof(CMServiceItem.ID), entity.ID);

            var update = Update.Set(nameof(CMServiceItem.ServiceID), entity.ServiceID)
                               .Set(nameof(CMServiceItem.ItemType), entity.ItemType)
                               .Set(nameof(CMServiceItem.ItemConsume), entity.ItemConsume)
                               .Set(nameof(CMServiceItem.ItemPark), entity.ItemPark)
                               .Set(nameof(CMServiceItem.Remark), entity.Remark)
                               .Set(nameof(CMServiceItem.UpdateTime), entity.UpdateTime)
                               .Set(nameof(CMServiceItem.UpdatorID), entity.UpdatorID)
                               .Set(nameof(CMServiceItem.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }

        /// <summary>
        /// 删除服务事项
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="UpdatorID"></param>
        /// <param name="Updator"></param>
        /// <returns></returns>
        public async Task<bool> DeleteCMServiceItem(long ID, long UpdatorID, string Updator)
        {
            var filter = Filter.Eq(nameof(CMCustomer.ID), ID);
            var update = Update.Set(nameof(CMCustomer.UpdatorID), UpdatorID)
                               .Set(nameof(CMCustomer.Updator), Updator)
                               .Set(nameof(CMCustomer.UpdateTime), DateTime.Now);

            update = Update.Set(nameof(CMCustomer.IsDelete), true);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

    }
}
