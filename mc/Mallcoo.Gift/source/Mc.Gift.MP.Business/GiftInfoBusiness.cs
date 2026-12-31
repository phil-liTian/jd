using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class GiftInfoBusiness
    {
        private static GiftInfoRepo GiftInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftInfoRepo>();
            }
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<GiftInfo>> GetGiftInfoList(long mallID, DateTime? StartTime, DateTime? EndTime, string keyWord, GiftStatus? status, GiftPayType? payType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10, CouponType cType = CouponType.MallCooCoupon,string CateName="", bool? IsMPGift = null, GiftType? giftType=null)
        {
            return await GiftInfoRepo.GetList(mallID, StartTime, EndTime, keyWord, status, payType, sortBy, sortDirection, pageIndex, pageSize, cType, CateName, IsMPGift, giftType);
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<long> GetGiftInfoListCount(long mallID, DateTime? StartTime, DateTime? EndTime, string keyWord, GiftStatus? status, GiftPayType? payType, CouponType cType = CouponType.MallCooCoupon, string CateName = "", bool? IsMPGift = null,GiftType? giftType=null)
        {
            return await GiftInfoRepo.GetListCount(mallID, StartTime, EndTime, keyWord, status, payType, cType, CateName, IsMPGift, giftType);
        }
        /// <summary>
        /// 获取礼品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GiftInfo> GetGiftInfoDetail(long id,long mallId)
        {
            return await GiftInfoRepo.GetGiftInfo(id, mallId);
        }
        /// <summary>
        /// 获取礼品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GiftInfo> GetGiftInfoDetail(long ID)
        {
            return await GiftInfoRepo.GetGiftInfo(ID);
        }

        /// <summary>
        /// 获取礼品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task Add(GiftInfo model)
        {
            await GiftInfoRepo.Add(model);
        }

        /// <summary>
        /// 更新礼品
        /// </summary>
        /// <param name="request"></param>
        /// <param name="model"></param>
        /// <param name="type">1| 更新投放ID</param>
        /// <returns></returns>
        public static async Task Update(GiftInfo model)
        {
            await GiftInfoRepo.EditGiftInfo(model.ID,model);
        }

        /// <summary>
        /// 更新礼品券日期
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task UpdateGiftVoucherCoupon(GiftInfo gift)
        {
            await GiftInfoRepo.FindOneAndUpdateAsync(e => e.ID == gift.ID, Builders<GiftInfo>.Update.Set(e => e.VoucherCoupon, gift.VoucherCoupon)
                .Set(e => e.VoucherCoupons, gift.VoucherCoupons));
        }


        /// <summary>
        /// 更新礼品状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task UpdateGiftStatus(long ID, GiftStatus status, GiftInfo old, UpdatorModel updator=null)
        {
            if (status == GiftStatus.Normal && old.LimitStockType != LimitStockType.None)
            {
                old.LimitStockCount = old.LimitCount - (await GiftOrderBussiness.GetLimitStockCount(old.ID, old.LimitStockType));
                old.LimitStockCount = old.LimitStockCount < 0 ? 0 : old.LimitStockCount;
            }
            await GiftInfoRepo.UpdateGiftStatus(ID, status,old, updator);
        }

        /// <summary>
        /// 更新礼品库存
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="stockCount"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public static async Task<GiftInfo> UpdateGiftStockCount(long ID, int? stockCount = null, int? orderRank = null, int? maxChangeCount = null, List<MutiVoucherCoupon> coupons = null, UpdatorModel updator = null)
        {
            return await GiftInfoRepo.UpdateGiftCount(ID, stockCount, orderRank, maxChangeCount, coupons,updator);
        }


        public static async Task<GiftInfo> UpdateGiftBonus(long ID,double bonus,UpdatorModel updator = null)
        {
            return await GiftInfoRepo.UpdateGiftBonus(ID, bonus, updator);
        }

        public static async Task<GiftInfo> UpdateGiftPayMoney(long iD, double money, UpdatorModel updator = null)
        {
            return await GiftInfoRepo.UpdateGiftPayMoney(iD, money, updator);
        }

        /// <summary>
        /// 获取弹出框的礼品
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<GiftInfo>, long>> GetPopList(long mallID, string keyword, long GiftCategoryID = 0, int pageIndex = 1, int pageSize = 10)
        {
            return await GiftInfoRepo.GetPopList(mallID, keyword, GiftCategoryID, pageIndex, pageSize);
        }
    }
}
