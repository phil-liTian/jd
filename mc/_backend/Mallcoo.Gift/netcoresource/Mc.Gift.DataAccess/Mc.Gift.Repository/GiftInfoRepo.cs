using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class GiftInfoRepo : GiftBaseRepository_Mongo<GiftInfo, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftInfoRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftInfo>> GetList(long mallID, DateTime? StartTime, DateTime? EndTime, string keyWord, GiftStatus? status,
            GiftPayType? payType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10,
            CouponType cType = CouponType.MallCooCoupon, string CateName = "",bool? IsMPGift = null,GiftType? giftType=null)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status != GiftStatus.Deleted);
            if (status.HasValue)
            {
                if (status.Value == GiftStatus.Expired)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.OfflineTime <= DateTime.Now));
                }
                else if (status.Value == GiftStatus.Normal)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == status.Value && e.OfflineTime > DateTime.Now));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == status.Value));
                }
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                try
                {
                    var id = long.Parse(keyWord);
                    filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord) || e.ID == id));
                }
                catch (Exception)
                {

                    filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord)));
                }
            }
            if (StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime <= EndTime.Value));
            }
            if (payType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.PayType == payType));
            }
            if (cType == CouponType.MallCooCoupon)
            {
                filter = Filter.And(filter, Filter.Where(e => (e.CouponType == cType || !e.CouponType.HasValue)));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == cType));
            }
            if (!string.IsNullOrEmpty(CateName))
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryName.Contains(CateName)));
            }
            if (IsMPGift.HasValue) {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift== IsMPGift));
            }
            if (giftType.HasValue) {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == giftType));
            }
            var sort = Sort.Descending(e => e.CreateTime).Descending(e => e.ID);
            if (!string.IsNullOrEmpty(sortBy)&& !string.IsNullOrEmpty(sortDirection))
            {
                if (sortDirection == "asc")
                {
                    sort = Sort.Ascending(sortBy);
                }
                else
                {
                    sort = Sort.Descending(sortBy);
                }
            }
            if (pageIndex==0) 
            {
                return await GetListAsync(filter, sort: sort);
            }
            return await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 获取礼品列表数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetListCount(long mallID, DateTime? StartTime, DateTime? EndTime, string keyWord, GiftStatus? status,
            GiftPayType? payType, CouponType cType = CouponType.MallCooCoupon, string CateName = "", bool? IsMPGift = null,GiftType? giftType=null)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status != GiftStatus.Deleted);
            if (!string.IsNullOrEmpty(keyWord))
            {
                try
                {
                    var id = long.Parse(keyWord);
                    filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord) || e.ID == id));
                }
                catch (Exception)
                {

                    filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord)));
                }
            }
            if (status.HasValue)
            {
                if (status.Value == GiftStatus.Expired)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.OfflineTime <= DateTime.Now));
                }
                else if (status.Value == GiftStatus.Normal)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == status.Value && e.OfflineTime > DateTime.Now));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == status.Value));
                }
            }
            if (StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime <= EndTime.Value));
            }
            if (payType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.PayType == payType));
            }
            if (cType == CouponType.MallCooCoupon)
            {
                filter = Filter.And(filter, Filter.Where(e => (e.CouponType == cType || !e.CouponType.HasValue)));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == cType));
            }
            if (!string.IsNullOrEmpty(CateName))
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryName.Contains(CateName)));
            }
            if (IsMPGift.HasValue) {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift== IsMPGift));
            }
            if (giftType.HasValue) {

                filter = Filter.And(filter, Filter.Where(e => e.GiftType == giftType));
            }
            return await CountAsync(filter);
        }


        /// <summary>
        /// 编辑礼品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task EditGiftInfo(long id,GiftInfo model)
        {
            var update = Builders<GiftInfo>.Update.Set(s => s.GiftCategoryID, model.GiftCategoryID).Set(s => s.GiftCategoryName, model.GiftCategoryName)
                .Set(s => s.Name, model.Name).Set(s => s.ItemNo, model.ItemNo)
                .Set(s => s.Photo, model.Photo).Set(s => s.OnlineTime, model.OnlineTime).Set(s => s.OfflineTime, model.OfflineTime).Set(s => s.Content, model.Content)
                .Set(s => s.CreateTime, model.CreateTime).Set(s => s.Creator, model.Creator).Set(s => s.Status, model.Status).Set(s => s.CreatorID, model.CreatorID)
                .Set(s => s.UpdateTime, model.UpdateTime).Set(s => s.Updator, model.Updator).Set(s => s.UpdatorID, model.UpdatorID).Set(s => s.ItemNo, model.ItemNo)
                .Set(s => s.CardVoucherRealID, model.CardVoucherRealID).Set(s => s.CardVoucherRuleID, model.CardVoucherRuleID).Set(s => s.OrderRank, model.OrderRank)
                .Set(s => s.MaxChangeCount, model.MaxChangeCount).Set(s => s.IsHaveThumbnail, model.IsHaveThumbnail).Set(s => s.Thumbnail, model.Thumbnail).Set(s => s.VoucherCoupons, model.VoucherCoupons)
                .Set(s => s.ExchangeStartTime, model.ExchangeStartTime).Set(s => s.ExchangeEndTime, model.ExchangeEndTime).Set(s => s.IsMPGift, model.IsMPGift)
                .Set(s => s.MPPrice, model.MPPrice).Set(s => s.ExchangeDesc, model.ExchangeDesc).Set(s => s.MarketPrice, model.MarketPrice).Set(s => s.Remark, model.Remark)
                .Set(s => s.IsNotShowInGiftList, model.IsNotShowInGiftList).Set(s => s.PayType, model.PayType)
                .Set(s => s.IsShowTakePlace, model.IsShowTakePlace).Set(s => s.IsNotShowSellStock, model.IsNotShowSellStock).Set(s => s.TakePlace, model.TakePlace).Set(s => s.ShareContent, model.ShareContent)
                .Set(s => s.Photos, model.Photos).Set(s => s.IsWheelPlanting, model.IsWheelPlanting).Set(s => s.WheelPlantingRate, model.WheelPlantingRate)
                .Set(s => s.IsNewPeopleGift, model.IsNewPeopleGift).Set(s => s.NewPeopleGiftRule, model.NewPeopleGiftRule).Set(s => s.DiscountCoreId, model.DiscountCoreId)
                .Set(s => s.IsNeedConfirmTakePlace, model.IsNeedConfirmTakePlace).Set(a => a.IsMPGiftUseNow, model.IsMPGiftUseNow).Set(s => s.IsShare, model.IsShare).Set(s=>s.IsOnlyMPGift,model.IsOnlyMPGift).Set(s=>s.IsRefund,model.IsRefund).Set(s=>s.RefundInfo,model.RefundInfo).Set(s=>s.IsCaptcha,model.IsCaptcha).Set(s=>s.Labels,model.Labels).Set(s=>s.ExchangeMethod,model.ExchangeMethod);
            if (model.Status== GiftStatus.Freezed) { //冻结
                update = update.Set(x => x.IsNeedCard , model.IsNeedCard).Set(x => x.IsOpenDiscount, model.IsOpenDiscount)
                    .Set(x => x.MallCardTypeList, model.MallCardTypeList).Set(x => x.DiscountPrices, model.DiscountPrices)
                    .Set(x => x.Bonus, model.Bonus).Set(x => x.PayMoney, model.PayMoney).Set(x=>x.LimitStockType,model.LimitStockType).Set(x => x.LimitStockCount, model.LimitStockCount).Set(x => x.LimitCount, model.LimitCount).Set(x => x.UpdateLimitStockCountTime, model.UpdateLimitStockCountTime);
            }
            await UpdateOneAsync(Filter.Where(e => e.ID == id), update);
        }
        /// <summary>
        /// 更改礼品状态
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task UpdateGiftStatus(long ID, GiftStatus status, GiftInfo old, UpdatorModel updator = null)
        {
            var update = Builders<GiftInfo>.Update.Set(s => s.Status, status);
            if (updator != null)
            {
                update = update.Set(s => s.UpdateTime, DateTime.Now).Set(s => s.Updator, updator.Name).Set(s => s.UpdatorID, updator.ID);
            }
            if (old.IsOld == 1 && status == GiftStatus.Normal && !old.FirstOnlineTime.HasValue)
            {
                update = update.Set(s => s.FirstOnlineTime, old.OnlineTime);
            }
            if (status == GiftStatus.Normal && old.LimitStockType != LimitStockType.None)
            {
                update = update.Set(s => s.LimitStockCount, old.LimitStockCount).Set(s => s.UpdateLimitStockCountTime, DateTime.Now);
            }
            var result = await UpdateOneAsync(Filter.Where(e => e.ID == ID), update, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 修改礼品权重或者库存信息（原子性操作）
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<GiftInfo> UpdateGiftCount(long ID,int? stockCount = null, int? orderRank = null, int? maxChangeCount = null, List<MutiVoucherCoupon> coupons = null, UpdatorModel updator=null)
        {
            var query = Filter.Where(e => e.ID == ID);
            UpdateDefinition<GiftInfo> update = null;
            if (stockCount.HasValue)
            {
                update = Builders<GiftInfo>.Update.Inc(s => s.StockCount, stockCount.Value).Inc(s => s.CouponCount, stockCount.Value)
                    .Set(s => s.VoucherCoupons, coupons);
            }
            if (orderRank.HasValue)
            {
                update = Builders<GiftInfo>.Update.Set(s => s.OrderRank, orderRank.Value);
            }
            if (maxChangeCount.HasValue)
            {
                update = Builders<GiftInfo>.Update.Set(s => s.MaxChangeCount, maxChangeCount.Value);
            }
            if (updator!=null)
            {
                update = update.Set(s => s.UpdateTime, DateTime.Now).Set(s => s.Updator, updator.Name).Set(s => s.UpdatorID, updator.ID);
            }
            return await FindOneAndUpdateAsync(Filter.Where(e => e.ID == ID), update);
        }
        /// <summary>
        /// 调整投放券库存
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<GiftInfo> UpdateCouponCount(long ID, int count)
        {
            var query = Filter.Where(e => e.ID == ID && e.CouponCount >= count);
            query = Filter.And(query, Filter.Or(Filter.Exists(e => e.LimitStockType, false), Filter.Where(e => e.LimitStockType == LimitStockType.None), Filter.Where(e => e.LimitStockCount >= count)));
            if (count <= 0)
            {
                query = Filter.Where(e => e.ID == ID);
            }
            var update = Builders<GiftInfo>.Update.Inc(s => s.CouponCount, -count).Inc(s => s.StockCount, -count).Inc(g => g.ExchangedCount, count).Inc(s => s.LimitStockCount, -count);
            return await FindOneAndUpdateAsync(query, update);
        }

        public async Task<GiftInfo> UpdateCouponCount(long ID, int count, Tuple<DateTime, DateTime> dataTime)
        {
            if (count > 0)
            {
                var query = Filter.Where(e => e.ID == ID && e.CouponCount >= count && e.LimitStockCount >= count && e.UpdateLimitStockCountTime >= dataTime.Item1 && e.UpdateLimitStockCountTime < dataTime.Item2);
                var update = Builders<GiftInfo>.Update.Inc(s => s.CouponCount, -count).Inc(s => s.StockCount, -count).Inc(g => g.ExchangedCount, count).Inc(s => s.LimitStockCount, -count);
                return await FindOneAndUpdateAsync(query, update);
            }
            else
            {
                //还原库存
                var query = Filter.Where(e => e.ID == ID);
                var update = Builders<GiftInfo>.Update.Inc(s => s.CouponCount, -count).Inc(s => s.StockCount, -count).Inc(g => g.ExchangedCount, count);
                var gift = await FindOneAndUpdateAsync(query, update);
                if (gift != null)
                {
                    //还原选购库存
                    query = Filter.Where(e => e.ID == ID && e.UpdateLimitStockCountTime >= dataTime.Item1 && e.UpdateLimitStockCountTime < dataTime.Item2);
                    update = Builders<GiftInfo>.Update.Inc(s => s.LimitStockCount, -count);
                    await FindOneAndUpdateAsync(query, update);
                }
                return gift;
            }
        }
        public async Task<GiftInfo> UpdateGiftBonus(long ID, double bonus,UpdatorModel updator = null)
        {
            return await FindOneAndUpdateAsync(Filter.Where(e => e.ID == ID), Builders<GiftInfo>.Update.Set(g => g.Bonus, bonus));
        }

        public async Task<GiftInfo> UpdateGiftPayMoney(long ID, double money,UpdatorModel updator = null)
        {
            return await FindOneAndUpdateAsync(Filter.Where(e => e.ID == ID), Builders<GiftInfo>.Update.Set(g => g.PayMoney, money));
        }

        /// <summary>
        ///  获取礼品详情
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<GiftInfo> GetGiftInfo(long ID,long? mallId=null)
        {
            if (mallId == null)
            {
                return await GetAsync(e => e.ID == ID);
            }
            else {
                return await GetAsync(e => e.ID == ID && e.MallID == mallId);
            }

        }

        /// <summary>
        /// 添加礼品信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task Add(GiftInfo model)
        {
            await InsertAsync(model);
        }



        #region for api
        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftInfo>> GetList(long mallID, long? categoryID, int? bonusSort, bool? isMPGift, string keyWord,
            GiftType? GiftType, List<long> listGiftCategory = null, int pageIndex = 1, int pageSize = 10, int canExchange = 0, double userBonus = 0,
            string userCardGrade = null, List<long> cids = null, int? searchType = null, long vipCardLevelID = 0, int NotSellOut=0,List<long> Ids=null, double? MaxBonus=null, double? MinBonus = null,
            List<string> exclusiveLabels = null, int isNew = 0)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == GiftStatus.Normal && c.OnlineTime <= DateTime.Now && c.OfflineTime >= DateTime.Now);
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == categoryID.Value));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => !listGiftCategory.Contains(x.GiftCategoryID)));
            }
            if (isMPGift.HasValue && isMPGift.Value)
            {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift == true));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => !e.IsNotShowInGiftList&&!e.IsOnlyMPGift));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord.Trim())));
            }
            if (GiftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == GiftType));
            }
            if (canExchange == 1)
            {
                if (vipCardLevelID > 0)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus &&
                        ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade && !x.IsVipCard)) || (e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.ID == vipCardLevelID && x.IsVipCard)) || e.IsNeedCard == false || e.IsNeedCard == null)));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus && ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade)) || e.IsNeedCard == false || e.IsNeedCard == null)));
                }
            }
            if (cids != null && cids.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => cids.Contains(e.GiftCategoryID)));
            }

            var sort = Sort.Descending(e => e.OrderRank).Descending(e => e.CouponCount).Descending(e => e.CreateTime);
            if (bonusSort.HasValue)
            {
                // 0:asc,1:desc
                if (bonusSort.Value == 0)
                {
                     sort = Sort.Ascending(e => e.Bonus).Descending(e => e.OrderRank).Descending(e => e.CouponCount).Descending(e => e.CreateTime);
                }
                else
                {
                    sort = Sort.Descending(e => e.Bonus).Descending(e => e.OrderRank).Descending(e => e.CouponCount).Descending(e => e.CreateTime);
                }
            }
            #region 新天地定制
            if (searchType.HasValue && searchType.Value > 0)
            {
                if (bonusSort.HasValue)
                {
                    if (bonusSort.Value == 0)
                    {
                        sort = Sort.Ascending(e => e.Bonus);
                    }
                    else
                    {
                        sort = Sort.Descending(e => e.Bonus);
                    }


                    if (searchType.Value == 2)// 最新
                    {
                        sort = sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime);

                    }
                    else if (searchType.Value == 1) // 最热
                    {
                        sort = sort.Descending(e => e.CreateTime);
                    }
                    else if (searchType.Value == 3) // 最热
                    {
                        sort = sort.Descending(e => e.ExchangedCount);
                    }
                }
                else
                {
                    if (searchType.Value == 1)// 最新
                    {
                        sort = Sort.Descending(e => e.CreateTime);
                    }
                    else if (searchType.Value == 2)// 最热
                    {
                        sort = Sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime);
                    }
                    else if (searchType.Value == 3) // 最热
                    {
                        sort = Sort.Descending(e => e.ExchangedCount).Descending(e => e.CreateTime);
                    }
                }
            }
            #endregion
            #region 新天地定制0921
            if (NotSellOut == 1)
            {
                filter = Filter.And(filter, Filter.Where(e => e.StockCount>0));
            }
            #endregion

            #region  根据前端的ids
            if (Ids!=null&&Ids.Count>0) {

                filter = Filter.And(filter, Filter.Where(e => Ids.Contains(e.ID)));
            }
            #endregion
            #region 新鸿基ifc定制
            if (MaxBonus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Bonus <= MaxBonus));
            }
            #endregion
            if (MinBonus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Bonus >= MinBonus));
            }
            var exclusiveFilter = BuildExclusiveFilter(exclusiveLabels);
            if (exclusiveFilter != null)
                filter = Filter.And(filter, exclusiveFilter);
            if (isNew == 1)
            {
                var threeMonthsAgo = DateTime.Now.AddMonths(-3);
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= threeMonthsAgo));
            }
            return await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        public async Task<List<GiftInfo>> GetList(long MallID, string Name, List<long> cids = null, int pageIndex = 1, int pageSize = 10,long? giftId = null)
        {
            var filter = Filter.Where(c => c.MallID == MallID && c.Status == GiftStatus.Normal && c.OnlineTime <= DateTime.Now && c.OfflineTime >= DateTime.Now);
            if (!string.IsNullOrEmpty(Name))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(Name)));
            }
            if (cids != null && cids.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => cids.Contains(e.GiftCategoryID)));
            }
            if (giftId.HasValue && giftId.Value>0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ID == giftId));
            }
            var sort = Sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime);
            return await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        public async Task<long> GetListCount(long MallID, string Name, List<long> cids = null)
        {
            var filter = Filter.Where(c => c.MallID == MallID && c.Status == GiftStatus.Normal && c.OnlineTime <= DateTime.Now && c.OfflineTime >= DateTime.Now);
            if (!string.IsNullOrEmpty(Name))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(Name)));
            }
            if (cids != null && cids.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => cids.Contains(e.GiftCategoryID)));
            }
            return await CountAsync(filter);
        }
        /// <summary>
        /// 获取礼品列表数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetListCount(long mallID, long? categoryID, bool? isMPGift, string keyWord, GiftType? GiftType, List<long> listGiftCategory = null,
            int canExchange = 0, double userBonus = 0, string userCardGrade = null, List<long> cids = null, long vipCardLevelID = 0, int NotSellOut=0,List<long> Ids=null, double? MaxBonus = null, double? MinBonus = null,
            List<string> exclusiveLabels = null, int isNew = 0)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == GiftStatus.Normal && c.OnlineTime <= DateTime.Now && c.OfflineTime >= DateTime.Now);
            if (isMPGift.HasValue && isMPGift.Value)
            {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift == true));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => !e.IsNotShowInGiftList && !e.IsOnlyMPGift));
            }
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == categoryID.Value));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => !listGiftCategory.Contains(x.GiftCategoryID)));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord.Trim())));
            }
            if (GiftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == GiftType));
            }
            if (canExchange == 1)
            {
                if (vipCardLevelID > 0)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus &&
                        ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade && !x.IsVipCard)) || (e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.ID == vipCardLevelID && x.IsVipCard)) || e.IsNeedCard == false || e.IsNeedCard == null)));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus &&
                    ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade)) || e.IsNeedCard == false || e.IsNeedCard == null)));
                }
            }
            if (cids != null && cids.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => cids.Contains(e.GiftCategoryID)));
            }
            #region 新天地定制0921
            if (NotSellOut == 1)
            {
                filter = Filter.And(filter, Filter.Where(e => e.StockCount > 0));
            }
            #endregion
            #region  根据ids查询
            if (Ids != null && Ids.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => Ids.Contains(e.ID)));
            }
            #endregion
            #region 新鸿基ifc定制
            if (MaxBonus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Bonus <= MaxBonus));
            }
            #endregion
            if (MinBonus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Bonus >= MinBonus));
            }
            var exclusiveFilter = BuildExclusiveFilter(exclusiveLabels);
            if (exclusiveFilter != null)
                filter = Filter.And(filter, exclusiveFilter);
            if (isNew == 1)
            {
                var threeMonthsAgo = DateTime.Now.AddMonths(-3);
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= threeMonthsAgo));
            }
            return await CountAsync(filter);
        }
        #endregion
        #region for大屏
        public async Task<Tuple<List<GiftInfo>,long>> GetList(long mallID, int? searchType = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == GiftStatus.Normal && c.OnlineTime <= DateTime.Now && c.OfflineTime >= DateTime.Now);
            var sort = Sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime);
            if (searchType.HasValue && searchType.Value > 0)
            {
                    if (searchType.Value == 1)// 最新
                    {
                        sort = Sort.Descending(e => e.CreateTime).Descending(e => e.OrderRank);
                    }
                    else if (searchType.Value == 2)// 最热
                    {
                        sort = Sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime);
                    }
            }
            var list= await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<GiftInfo>, long>(list, count);
        }
        #endregion
        #region 弹框列表
        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tuple<List<GiftInfo>, long>> GetPopList(long mallID, string keyword, long GiftCategoryID = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == GiftStatus.Normal && c.OfflineTime > DateTime.Now);
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyword)));
            }
            if (GiftCategoryID>0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID== GiftCategoryID));
            }
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(e => e.OrderRank).Descending(e => e.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await base.CountAsync(filter);
            return new Tuple<List<GiftInfo>, long>(list, count);
        }
        #endregion
        #region 礼品查询
        /// <summary>
        /// 根据ID集合获取对应的giftID集合
        /// 前端可展示的礼品都在可取范围
        /// </summary>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<GiftInfo>> GetGIDList(long mallId, List<long> giftIdList, List<long> listGiftCategory = null)
        {
            var filter = Filter.Where(x => x.Status == GiftStatus.Normal && x.OnlineTime < DateTime.Now && x.OfflineTime > DateTime.Now);

            filter = Filter.And(filter, Filter.Where(x => x.MallID == mallId && giftIdList.Contains(x.ID)));

            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);
            if (listGiftCategory != null && listGiftCategory.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => !listGiftCategory.Contains(x.GiftCategoryID)));
            }
            var result = await GetListAsync(filter: filter, projection: projection);
            return result;
        }
        #endregion

        #region  聚合查询
        public async Task<List<long?>> getMPGiftUseNowMallId()
        {
            var list = Database.GetCollection<GiftInfo>("GiftInfo").AsQueryable().Where(x => x.IsMPGiftUseNow).GroupBy(x => x.MallID).Select(x => x.Key).ToList();
            return list;
        }
        #endregion

        #region V2 礼品列表（支持专享标签过滤）
        /// <summary>
        /// 构建专享标签过滤条件（匹配 GiftInfo.Labels 字段）
        /// </summary>
        private FilterDefinition<GiftInfo> BuildExclusiveFilter(List<string> exclusiveLabels)
        {
            if (exclusiveLabels == null || exclusiveLabels.Count == 0) return null;
            return Filter.Where(e => e.Labels.Any(l => exclusiveLabels.Contains(l)));
        }

        /// <summary>
        /// 礼品列表 V2（支持专享标签过滤）
        /// exclusiveLabels: 标签列表，匹配 GiftInfo.Labels 字段
        /// </summary>
        public async Task<List<GiftInfo>> GetListV2(long mallID, int? bonusSort, int? searchType,
            List<long> listGiftCategory, int pageIndex, int pageSize,
            int canExchange, double userBonus, string userCardGrade, List<long> cids,
            long vipCardLevelID,
            List<string> exclusiveLabels = null, int isNew = 0)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == GiftStatus.Normal
                && c.OnlineTime <= DateTime.Now && c.OfflineTime >= DateTime.Now);

            filter = Filter.And(filter, Filter.Where(e => !e.IsNotShowInGiftList
                && (e.IsMPGift != true || (e.IsMPGift == true && e.IsOnlyMPGift != true))));

            // cids 有值时按指定分类过滤，否则排除隐藏分类
            if (cids != null && cids.Count > 0)
                filter = Filter.And(filter, Filter.Where(e => cids.Contains(e.GiftCategoryID)));
            else if (listGiftCategory != null && listGiftCategory.Count > 0)
                filter = Filter.And(filter, Filter.Where(x => !listGiftCategory.Contains(x.GiftCategoryID)));

            // 我可兑换
            if (canExchange == 1)
            {
                if (vipCardLevelID > 0)
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus &&
                        ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade && !x.IsVipCard)) ||
                         (e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.ID == vipCardLevelID && x.IsVipCard)) ||
                         e.IsNeedCard == false || e.IsNeedCard == null)));
                else
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus &&
                        ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade)) ||
                         e.IsNeedCard == false || e.IsNeedCard == null)));
            }

            // 专享标签过滤
            var exclusiveFilter = BuildExclusiveFilter(exclusiveLabels);
            if (exclusiveFilter != null)
                filter = Filter.And(filter, exclusiveFilter);

            // 最新上架（近三个月）
            if (isNew == 1)
            {
                var threeMonthsAgo = DateTime.Now.AddMonths(-3);
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= threeMonthsAgo));
            }

            // 排序
            var sort = Sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime);
            if (bonusSort.HasValue)
            {
                sort = bonusSort.Value == 0
                    ? Sort.Ascending(e => e.Bonus).Descending(e => e.OrderRank).Descending(e => e.CreateTime)
                    : Sort.Descending(e => e.Bonus).Descending(e => e.OrderRank).Descending(e => e.CreateTime);
            }
            if (searchType.HasValue && searchType.Value > 0)
            {
                if (bonusSort.HasValue)
                {
                    sort = bonusSort.Value == 0 ? Sort.Ascending(e => e.Bonus) : Sort.Descending(e => e.Bonus);
                    sort = searchType.Value == 2
                        ? sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime)
                        : sort.Descending(e => e.CreateTime);
                }
                else
                {
                    sort = searchType.Value == 1
                        ? Sort.Descending(e => e.CreateTime)
                        : Sort.Descending(e => e.OrderRank).Descending(e => e.CreateTime);
                }
            }

            return await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 礼品列表 V2 总数（支持专享标签过滤）
        /// </summary>
        public async Task<long> GetListV2Count(long mallID,
            List<long> listGiftCategory, int canExchange, double userBonus, string userCardGrade,
            List<long> cids, long vipCardLevelID,
            List<string> exclusiveLabels = null, int isNew = 0)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == GiftStatus.Normal
                && c.OnlineTime <= DateTime.Now && c.OfflineTime >= DateTime.Now);

            filter = Filter.And(filter, Filter.Where(e => !e.IsNotShowInGiftList
                && (e.IsMPGift != true || (e.IsMPGift == true && e.IsOnlyMPGift != true))));

          // cids 有值时按指定分类过滤，否则排除隐藏分类
            if (cids != null && cids.Count > 0)
                filter = Filter.And(filter, Filter.Where(e => cids.Contains(e.GiftCategoryID)));
            else if (listGiftCategory != null && listGiftCategory.Count > 0)
                filter = Filter.And(filter, Filter.Where(x => !listGiftCategory.Contains(x.GiftCategoryID)));

            if (canExchange == 1)
            {
                if (vipCardLevelID > 0)
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus &&
                        ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade && !x.IsVipCard)) ||
                         (e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.ID == vipCardLevelID && x.IsVipCard)) ||
                         e.IsNeedCard == false || e.IsNeedCard == null)));
                else
                    filter = Filter.And(filter, Filter.Where(e => e.Bonus <= userBonus &&
                        ((e.IsNeedCard == true && e.MallCardTypeList.Any(x => x.Name == userCardGrade)) ||
                         e.IsNeedCard == false || e.IsNeedCard == null)));
            }

            var exclusiveFilter = BuildExclusiveFilter(exclusiveLabels);
            if (exclusiveFilter != null)
                filter = Filter.And(filter, exclusiveFilter);

            if (isNew == 1)
            {
                var threeMonthsAgo = DateTime.Now.AddMonths(-3);
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= threeMonthsAgo));
            }

            return await CountAsync(filter);
        }
        #endregion

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftInfo>> GetSelectList(long mallID, string keyWord,long? giftId)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status != GiftStatus.Deleted);
            if (giftId.HasValue) 
            {
                filter = Filter.And(filter, Filter.Where(e => e.ID == giftId.Value));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                try
                {
                    var id = long.Parse(keyWord);
                    filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord) || e.ID == id));
                }
                catch (Exception)
                {

                    filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord)));
                }
            }
            var sort = Sort.Descending(e => e.CreateTime).Descending(e => e.ID);
            return await GetListAsync(filter, projection: Projection.Include(x => x.ID).Include(x => x.Name), sort: sort, limit: 10);
        }
    }
}