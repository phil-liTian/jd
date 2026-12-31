using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ShopCateringConfigRepo : MallBase_OPLog_Repository_Mongo<ShopCateringConfig, long>
    {
        /// <summary>
        /// 获取列表 Count
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopname"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, string shopName, long? categoryID = null, bool? isBindThirdParty = null, bool? isqueueUp = null, int queueUpqulification = 0, bool? hasQueueUpBonusSetting = null, bool? isVipQueueUp = null, int vipQueueUpqulification = 0, bool? hasVipQueueUpBonusSetting = null, bool? isbook = null, int bookqulification = 0, bool? hasBookBonusSetting = null, bool? isOrderDishes=null)
        {
            var filter = GetFilter(mallID, shopName, categoryID, isBindThirdParty, isqueueUp, queueUpqulification, hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpqulification, hasVipQueueUpBonusSetting, isbook, bookqulification, hasBookBonusSetting, isOrderDishes);
            long count = await CountAsync(filter);
            return count;
        }


        public FilterDefinition<ShopCateringConfig> GetFilter(long? mallID, string shopName, long? categoryID = null, bool? isBindThirdParty = null, bool? isqueueUp = null, int queueUpqulification = 0, bool? hasQueueUpBonusSetting = null, bool? isVipQueueUp = null, int vipQueueUpqulification = 0, bool? hasVipQueueUpBonusSetting = null, bool? isbook = null, int bookqulification = 0, bool? hasBookBonusSetting = null, bool? isOrderDishes = null)
        {
            List<FilterDefinition<ShopCateringConfig>> filterList = new List<FilterDefinition<ShopCateringConfig>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq("MallID", mallID.Value));
            }

            if (!string.IsNullOrEmpty(shopName))
            {
                filterList.Add(Filter.Where(t => t.ShopName.Contains(shopName)));
            }

            if (categoryID.HasValue)
            {
                filterList.Add(Filter.Where(t => t.CategoryID == categoryID));
            }

            if (isBindThirdParty.HasValue)
            {
                if (isBindThirdParty.Value)
                {
                    filterList.Add(Filter.Where(t => t.ThirdPartyShopID != null && t.ThirdPartyShopID != ""));
                }
                else
                {
                    filterList.Add(Filter.Where(t => t.ThirdPartyShopID == null || t.ThirdPartyShopID == ""));
                }
            }

            //排号
            if (isqueueUp.HasValue)
            {
                filterList.Add(Filter.Where(m => m.IsQueueUp == isqueueUp.Value));
            }

            if (queueUpqulification == 1)
            {
                filterList.Add(Filter.Where(m => m.QueueUpQualification.HasMobile));
            }
            else if (queueUpqulification == 2)
            {
                filterList.Add(Filter.Where(m => m.QueueUpQualification.CardQualification.Count > 0));
            }

            if (hasQueueUpBonusSetting.HasValue)
            {
                filterList.Add(Filter.Where(m => m.QueueUpBonusSetting.IsNeedBonus == hasQueueUpBonusSetting.Value));
            }
            //vip排号
            if (isVipQueueUp.HasValue)
            {
                filterList.Add(Filter.Where(m => m.IsVIPQueueUp == isVipQueueUp.Value));
            }

            if (vipQueueUpqulification == 1)
            {
                filterList.Add(Filter.Where(m => m.VIPQueueUpQualification.HasMobile));
            }
            else if (vipQueueUpqulification == 2)
            {
                filterList.Add(Filter.Where(m => m.VIPQueueUpQualification.CardQualification.Count > 0));
            }

            if (hasVipQueueUpBonusSetting.HasValue)
            {
                filterList.Add(Filter.Where(m => m.VIPQueueUpBonusSetting.IsNeedBonus== hasVipQueueUpBonusSetting.Value));
            }
            //订座
            if (isbook.HasValue)
            {
                filterList.Add(Filter.Where(m => m.IsBook == isbook.Value));
            }

            if (bookqulification == 1)
            {
                filterList.Add(Filter.Where(m => m.BookQualification.HasMobile));
            }
            else if (bookqulification == 2)
            {
                filterList.Add(Filter.Where(m => m.BookQualification.CardQualification.Count > 0));
            }

            if (hasBookBonusSetting.HasValue)
            {
                filterList.Add(Filter.Where(m => m.BookBonusSetting.IsNeedBonus == hasBookBonusSetting.Value));
            }

            //订座
            if (isOrderDishes.HasValue)
            {
                filterList.Add(Filter.Where(m => m.IsOrderDishes == isOrderDishes.Value));
            }

            filterList.Add(Filter.Where(m => m.Status == Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<ShopCateringConfig>> GetList(long? mallID, string shopName, long? categoryID = null, bool? isBindThirdParty = null, bool? isqueueUp = null, int queueUpqulification = 0, bool? hasQueueUpBonusSetting = null, bool? isVipQueueUp = null, int vipQueueUpqulification = 0, bool? hasVipQueueUpBonusSetting = null, bool? isbook = null, int bookqulification = 0, bool? hasBookBonusSetting = null, int pageIndex = 1, int pageSize = 0, bool? isOrderDishes = null)
        {
            var filter = GetFilter(mallID, shopName, categoryID, isBindThirdParty, isqueueUp, queueUpqulification, hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpqulification, hasVipQueueUpBonusSetting, isbook, bookqulification, hasBookBonusSetting, isOrderDishes);
            var sortBy = Sort.Descending(x => x.ID);
            var list = await GetListAsync(filter, null, sortBy, pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 是否存在餐饮配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<ShopCateringConfig> Get(long mallID, long shopID)
        {
            var model = await GetAsync(Filter.Where(m => m.MallID == mallID && m.ShopID == shopID));
            return model;
        }

        public async Task UpdateOrInsertOne(long mallID, long shopID, ShopCateringConfig entity, bool isUpsert = true)
        {
            await UpdateOneAsync(Filter.Where(m => m.MallID == mallID && m.ShopID == shopID), entity, isUpsert);
        }
        public async Task UpdateStatus(long mallID, long shopID, Status status)
        {
            await UpdateOneAsync(Filter.Where(m => m.ShopID == shopID && m.MallID == mallID), Builders<ShopCateringConfig>.Update.Set(m => m.Status, status));
        }

    }
}
