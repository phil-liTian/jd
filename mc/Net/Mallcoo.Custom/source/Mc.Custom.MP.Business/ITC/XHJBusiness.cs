using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ITC;
using Mc.Custom.MP.Repository.ITC;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.ITC
{
    public class XHJBusiness : BaseBusiness
    {
        private static MLong_CustomRepostory<XHGHomeGiftsConfig> xhgHomeGiftConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XHGHomeGiftsConfig>>();
        private static XHGLiveConfigRepository _XHGLiveConfigRepostory => RepositoryContainer.Resolve<XHGLiveConfigRepository>();

        private static MLong_CustomRepostory<XHJMemberCardRights> xhjMemberRightsRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XHJMemberCardRights>>();
        private static MLong_CustomRepostory<XHJMemberCardShop> xhjMemberShopRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XHJMemberCardShop>>();


        public async Task<(bool, string)> SaveXHJHomeGiftsConfig(XHGHomeGiftsConfig config)
        {
            try
            {
                config = DefaultVal<XHGHomeGiftsConfig>(config);
                if (config.ID > 0)
                {
                    await xhgHomeGiftConfigRepostory.UpdateOneAsync(x => x.ID == config.ID, config);
                }
                else
                {
                    await xhgHomeGiftConfigRepostory.InsertAsync(config);
                }
                //await xhgHomeGiftConfigRepostory.FindOneAndUpdateAsync(x => x.ID == configid&&x.MallID==config.MallID, config, true);
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool, string)> DelHomeGifts(long mallid, long id)
        {
            try
            {
                var entity = await xhgHomeGiftConfigRepostory.GetAsync(x => x.MallID == mallid && x.ID == id);
                await Del(xhgHomeGiftConfigRepostory, entity);
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<List<XHGHomeGiftsConfig>> GetXHJHomeGifts(long mallid)
        {
            return await xhgHomeGiftConfigRepostory.GetListAsync(x => x.MallID == mallid && !x.IsDel, null, x => x.weight, SortType.Descending);
        }

        public async Task<XHGHomeGiftsConfig> GetXHJHomeGift(long mallid, long id)
        {
            return await xhgHomeGiftConfigRepostory.GetAsync(x => x.MallID == mallid && !x.IsDel && x.ID == id);
        }

        #region 新鸿基 会员权益
        /// <summary>
        /// 获取 会员卡级 会员权益
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<List<XHJMemberCardRights>, long>> GetMemberCardRights(long mallid, string title, int cardLevel, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<XHJMemberCardRights>.Filter.Where(x => x.MallID == mallid && !x.IsDel);
            if (cardLevel > 0)
            {
                filter = Builders<XHJMemberCardRights>.Filter.And(filter, Builders<XHJMemberCardRights>.Filter.Where(x => x.CardLevel == cardLevel));
            }
            if (!string.IsNullOrEmpty(title))
            {
                filter = Builders<XHJMemberCardRights>.Filter.And(filter, Builders<XHJMemberCardRights>.Filter.Where(x => x.Title.Contains(title)));
            }
            var res = await xhjMemberRightsRepostory.TupleList(filter, sort: Builders<XHJMemberCardRights>.Sort.Descending(x => x.Rank), pageIndex: pageIndex, pageSize: pageSize);
            return res;
        }
        public async Task<XHJMemberCardRights> GetMemberCardRightById(long id)
        {
            return await xhjMemberRightsRepostory.GetAsync(e => e.ID == id);
        }
        public async Task<bool> UpdateXHJMemberCardRightsStatus(XHJMemberCardRights activity)
        {
            var filter = Builders< XHJMemberCardRights >.Filter.Where(e => e.ID == activity.ID);
            var updator = Builders<XHJMemberCardRights>.Update.Set(e => e.IsDel, true).Set(e => e.UpdateTime, activity.UpdateTime)
                .Set(e => e.UpdatorID, activity.UpdatorID).Set(e => e.Updator, activity.Updator);
            return await xhjMemberRightsRepostory.FindOneAndUpdateAsync(filter, update: updator) != null;
        }


        public async Task UpdateRights(XHJMemberCardRights applyConfig)
        {
            var filter = Builders<XHJMemberCardRights>.Filter.Where(e => e.ID == applyConfig.ID);
            var updator = Builders<XHJMemberCardRights>.Update.Set(e => e.Title, applyConfig.Title)
                .Set(e => e.SubTitle, applyConfig.SubTitle)
                .Set(e => e.Describe, applyConfig.Describe)
                .Set(e => e.Image, applyConfig.Image)
                .Set(e => e.Rank, applyConfig.Rank)
                .Set(e => e.CardID, applyConfig.CardID)
                .Set(e => e.CardLevel, applyConfig.CardLevel)
                .Set(e => e.CardPhoto, applyConfig.CardPhoto)
                .Set(e => e.CardTitle, applyConfig.CardTitle)
                .Set(e => e.IsShop, applyConfig.IsShop)
                .Set(e => e.UpdateTime, applyConfig.UpdateTime)
                .Set(e => e.UpdatorID, applyConfig.UpdatorID)
                .Set(e => e.Updator, applyConfig.Updator);

            await xhjMemberRightsRepostory.FindOneAndUpdateAsync(filter, update: updator);
        }

        public async Task InsertRights(XHJMemberCardRights model)
        {
            await xhjMemberRightsRepostory.InsertAsync(model);
        }

        public async Task<bool> IsHasShopList(long mallID, int cardLevel, long? id)
        {
            var filter = Builders<XHJMemberCardRights>.Filter.Where(e =>e.MallID == mallID && e.CardLevel == cardLevel && e.IsShop == true && !e.IsDel);
            if (id.HasValue && id.Value > 0)
            {
                filter = Builders<XHJMemberCardRights>.Filter.And(filter, Builders<XHJMemberCardRights>.Filter.Where(e => e.ID != id));
            }
            return await xhjMemberRightsRepostory.ExistsAsync(filter);
        }


        /// <summary>
        /// 获取会员卡级对应商户列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<List<XHJMemberCardShop>, long>> GetCardShopList(long mallid, string shopName, int cardLevel = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<XHJMemberCardShop>.Filter.Where(x => x.MallID == mallid && !x.IsDel);
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Builders<XHJMemberCardShop>.Filter.And(filter, Builders<XHJMemberCardShop>.Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            if (cardLevel > 0)
            {
                filter = Builders<XHJMemberCardShop>.Filter.And(filter, Builders<XHJMemberCardShop>.Filter.Where(x => x.CardLevelDiscounts.Any(c=>c.CardLevel == cardLevel)));
            }
            var res = await xhjMemberShopRepostory.TupleList(filter, sort: Builders<XHJMemberCardShop>.Sort.Descending(x => x.Rank), pageIndex: pageIndex, pageSize: pageSize);
            return res;

        }

        public async Task InsertShopList(List<XHJMemberCardShop> models)
        {
            await xhjMemberShopRepostory.InsertBatchAsync(models);
        }


        /// <summary>
        /// 获取 会员卡级 会员权益
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<XHGHomeGiftsConfig> GetMemberCardRights(long mallid, long id)
        {
            return await xhgHomeGiftConfigRepostory.GetAsync(x => x.MallID == mallid && !x.IsDel && x.ID == id);
        }

        /// <summary>
        /// 获取会员卡级对应商户列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<XHGHomeGiftsConfig> GetCardShopList(long mallid, long id)
        {
            return await xhgHomeGiftConfigRepostory.GetAsync(x => x.MallID == mallid && !x.IsDel && x.ID == id);
        }


        public async Task InsertShopModel(XHJMemberCardShop model)
        {
            await xhjMemberShopRepostory.FindOneAndUpdateAsync(o => o.ShopID == model.ShopID && o.MallID == model.MallID, model, true);
        }

        public async Task<List<string>> GetShopIDList(long mallID)
        {
            var filter = Builders<XHJMemberCardShop>.Filter.Where(e => e.MallID == mallID && !e.IsDel);
            var shopList = await xhjMemberShopRepostory.GetListAsync(filter);
            if (shopList != null && shopList.Count > 0)
            {
                var shopIds = shopList.Select(o => o.ShopID).ToList();
                return shopIds;
            }
            return null;
        }
        public async Task<XHJMemberCardShop> GetMemberCardShopById(long id)
        {
            return await xhjMemberShopRepostory.GetAsync(e => e.ID == id);
        }
        public async Task<bool> UpdateXHJMemberCardShopStatus(XHJMemberCardShop activity)
        {
            var filter = Builders<XHJMemberCardShop>.Filter.Where(e => e.ID == activity.ID);
            var updator = Builders<XHJMemberCardShop>.Update.Set(e => e.IsDel, true).Set(e => e.UpdateTime, activity.UpdateTime)
                .Set(e => e.UpdatorID, activity.UpdatorID).Set(e => e.Updator, activity.Updator);
            return await xhjMemberShopRepostory.FindOneAndUpdateAsync(filter, update: updator) != null;
        }

        public async Task UpdateShopDiscount(XHJMemberCardShop applyConfig)
        {
            var filter = Builders<XHJMemberCardShop>.Filter.Where(e => e.ID == applyConfig.ID);
            var updator = Builders<XHJMemberCardShop>.Update.Set(e => e.Rank, applyConfig.Rank)
                .Set(e => e.CardLevelDiscounts, applyConfig.CardLevelDiscounts)
                .Set(e => e.Rank, applyConfig.Rank)
                .Set(e => e.AddressExt, applyConfig.AddressExt)
                .Set(e => e.UpdateTime, applyConfig.UpdateTime)
                .Set(e => e.UpdatorID, applyConfig.UpdatorID)
                .Set(e => e.Updator, applyConfig.Updator);

            await xhjMemberShopRepostory.FindOneAndUpdateAsync(filter, update: updator);
        }

        #endregion



        #region 直播间组件

        public async Task<Tuple<bool, string>> EditXHGLiveConfig(XHGLiveConfig config)
        {
            var entity = await _XHGLiveConfigRepostory.GetAsync(x => x.MallID == config.MallID
            && x.Room.RoomId == config.Room.RoomId
            && x.IsDel == false);
            if ((entity != null && config.ID == 0) || (entity != null && entity.ID != config.ID))
                return new Tuple<bool, string>(false, "重复配置直播间");
            else if (config.ID > 0)
            {
                await _XHGLiveConfigRepostory.UpdateOneAsync(m => m.ID == config.ID, config);
                return new Tuple<bool, string>(true, string.Empty);
            }
            else
            {
                config.CreateTime = DateTime.Now;
                await _XHGLiveConfigRepostory.InsertAsync(config);
                return new Tuple<bool, string>(true, string.Empty);
            }

        }
        public async Task UpdateXHGLiveConfigStatus(XHGLiveConfig medal)
        {
            await _XHGLiveConfigRepostory.UpdateOneAsync(m => m.ID == medal.ID, medal);
        }

        public async Task<Tuple<List<XHGLiveConfig>, long>> GetXHGLiveConfigList(long mallID, string title, int pageIndex = 1, int pageSize = 10)
        {
            var filter = XHGLiveConfigRepository.Filter.Where(o => o.MallID == mallID && !o.IsDel);
            if (!string.IsNullOrEmpty(title))
            {
                filter = XHGLiveConfigRepository.Filter.And(filter, XHGLiveConfigRepository.Filter.Where(o => o.Title.Contains(title)));
            }
            var count = await _XHGLiveConfigRepostory.CountAsync(filter);
            var sort = XHGLiveConfigRepository.Sort.Descending(x => x.Rank).Descending(x => x.UpdateTime);
            var list = await _XHGLiveConfigRepostory.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<XHGLiveConfig>, long>(list, count);
        }

        public async Task<XHGLiveConfig> GetXHGLiveConfigByID(long aID)
        {
            return await _XHGLiveConfigRepostory.GetAsync(d => d.ID == aID);
        }
        public async Task<List<XHGLiveConfig>> GetXHGLiveConfigList(long mallID)
        {
            return await _XHGLiveConfigRepostory.GetListAsync(d => d.MallID == mallID);
        }
        #endregion

    }
}
