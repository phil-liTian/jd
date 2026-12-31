using Mc.Gift.Entity;
using Mc.Gift.Repository;
using MongoDB.Bson.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Gift.Enum;
using MongoDB.Driver;

namespace Mc.Gift.MP.Business
{
    public class GiftOrderBussiness
    {
        private static GiftOrderRepo GiftOrderRepo = new GiftOrderRepo();

        private static GiftInfoRepo giftInfoRepo = new GiftInfoRepo();

        private static ExchangeStatisticsRepo exchangeStatisticsRepo = new ExchangeStatisticsRepo();

        private static ExpressCompanyRepo expressCompanyRepo = new ExpressCompanyRepo();


        private static GiftOrderLogRepo giftOrderLogRepo = new GiftOrderLogRepo();

        public static async Task<List<ExpressCompany>> GetExpressCompanys(string name)
        {
            return await expressCompanyRepo.GetListAsync(e=>e.CompanyName.Contains(name));
        }


        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static async Task<GiftOrder> GetGiftOrder(long oid)
        {
            return await GiftOrderRepo.GetAsync(oid,readPreference:ReadPreference.Primary);
        }


        /// <summary>
        /// 获取礼品兑换记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<GiftOrder>>> GetGiftOrderList(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, 
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, string sortBy, string sortDirection,
            int pageIndex = 1, int pageSize = 10, CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null,long? GiftCategoryID=null,bool? IsMPGift=null)
        {
            return await GiftOrderRepo.GetList(mallID, GID, startTime, endTime, keyWord, status,sendCouponStatus, 
                reduceFeeStatus, giftType, sortBy, sortDirection, pageIndex, pageSize,couponType,payType, GiftCategoryID: GiftCategoryID, IsMPGift);
        }
        /// <summary>
        /// 获取礼品兑换记录不分页
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<long, List<GiftOrder>>> GetGiftOrderListNoPage(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord,
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType,
             CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null, long? GiftCategoryID = null, bool? IsMPGift = null) {
            return await GiftOrderRepo.GetListNoPage(mallID, GID, startTime, endTime, keyWord, status, sendCouponStatus,
                   reduceFeeStatus, giftType, couponType, payType, GiftCategoryID: GiftCategoryID, IsMPGift);
        }
        public static async Task<GiftOrder> UpdateOrderStatus(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = Builders<GiftOrder>.Update.Set(e=>e.UpdateTime,DateTime.Now).Set(e=>e.Status,order.Status)
                .Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus).Set(e => e.SendCouponStatus, order.SendCouponStatus).Set(e => e.CouponList, order.CouponList);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter,updator);
        }

        /// <summary>
        /// 还原库存及限购信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task UpdateStockAndStatics(GiftOrder order)
        {
            await giftInfoRepo.UpdateCouponCount(order.GiftID, -order.RealCount);
            if (!string.IsNullOrEmpty(order.StaticsID))
            {
                // 还原限购信息
                await exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RealCount);
            }
        }

        /// <summary>
        /// 更新 快递信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateExpressInfo(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = Builders<GiftOrder>.Update.Set(e => e.ShipStatus, order.ShipStatus)
                .Set(e => e.ExpressCompany, order.ExpressCompany).Set(e => e.TrackingNumber, order.TrackingNumber).Set(e => e.ExpressCode, order.ExpressCode)
                .Set(e => e.ExpressTime, order.ExpressTime);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter, updator) != null;
        }

        public static async Task AddGiftOrderLog(GiftOrderLog orderLog)
        {
            await giftOrderLogRepo.InsertAsync(orderLog);
        }
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <returns></returns>
        public static async Task<long> GetExportCount(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, long uid, string uname, bool isAdvanced = false, long? GiftCategoryID = null, bool? IsMPGift = null) 
        {
            #region 拼接查询条件
            var filter = GiftOrderRepo.Filter.Where(c => c.MallID == mallID);
            if (GID.HasValue && GID.Value > 0)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.GiftID == GID.Value));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.OrderNo.Contains(keyWord) || c.CardNo.Contains(keyWord) || c.Mobile.Contains(keyWord) || c.GiftName.Contains(keyWord) || c.UserName.Contains(keyWord)));
            }
            if (status.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.Status == status.Value));
            }
            if (startTime.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.CreateTime <= endTime.Value.Date.AddDays(1)));
            }
            if (giftType.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.GiftType == giftType));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            if (reduceFeeStatus.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.ReduceFeeStatus == reduceFeeStatus));
            }
            if (GiftCategoryID.HasValue && GiftCategoryID > 0)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.GiftCategoryID == GiftCategoryID));
            }
            if (IsMPGift.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.IsMPGift == IsMPGift));
            }
            return await GiftOrderRepo.CountAsync(filter);
            #endregion
        }
        public static async Task<GiftOrder> UpdateDiscountCoreDeductStatus(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID && e.Status != OrderStatus.Success);
            var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now).Set(e => e.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus)
                .Set(e => e.DiscountCoreDeduct, order.DiscountCoreDeduct);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }

        /// <summary>
        /// 获取限制库存
        /// </summary>
        /// <returns></returns>
        public static async Task<int> GetLimitStockCount(long id, LimitStockType limitStockType)
        {
            if (limitStockType == LimitStockType.None)
            {
                return 0;
            }
            var time = GenerateDateTime(limitStockType);
            var count = await GiftOrderRepo.GetLimitCount(id, time);
            return (int)count;
        }


        /// <summary>
        /// 生成高级限购日期区间
        /// </summary>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        public static Tuple<DateTime?, DateTime?> GenerateDateTime(LimitStockType limitStockType)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
            startTime = DateTime.Now.Date;// 00:00:00
            endTime = startTime.Value.AddDays(1);// 23:59:59
            if (limitStockType == LimitStockType.Weekly)
            {
                int weekNow = getWeekNow(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                endTime = startTime.Value.AddDays(8 - weekNow);
                startTime = endTime.Value.AddDays(-7);
            }
            else if (limitStockType == LimitStockType.Monthly)
            {
                startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                endTime = startTime.Value.AddMonths(1);
            }
            // 已领取数量
            return new Tuple<DateTime?, DateTime?>(startTime, endTime);
        }

        public static int getWeekNow(DayOfWeek DayOfWeek)
        {
            switch (DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    return 7;
                case DayOfWeek.Monday:
                    return 1;
                case DayOfWeek.Tuesday:
                    return 2;
                case DayOfWeek.Wednesday:
                    return 3;
                case DayOfWeek.Thursday:
                    return 4;
                case DayOfWeek.Friday:
                    return 5;
                case DayOfWeek.Saturday:
                    return 6;
                default:
                    return 0;
            }

        }
        /// <summary>
        /// 更新券的使用状态
        /// </summary>
        /// <returns></returns>
        public static async Task<GiftOrder> updateUse(long id,bool IsUse,string UseMessage) 
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == id);
            var updator = Builders<GiftOrder>.Update.Set(e => e.IsUse, IsUse).Set(e => e.UseMessage, UseMessage)
                .Set(e => e.UseTime, DateTime.Now);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }
    }
}
