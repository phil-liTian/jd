using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class ConsumeCouponRepository : CustomBaseRepository_Mongo<ConsumeCouponInfo, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public ConsumeCouponRepository() : base()
        {

        }
        #endregion

        public async Task<Tuple<List<ConsumeCouponInfo>, long>> GetListAsync(long mallId, int pageIndex, int pageSize, long uid = 0, string cardNo = "", string mobile = "", string tradeSerialNo = "", double tradeAmount = 0, DateTime? startTime = null, DateTime? endTime = null, string shopName = "", long shopId = 0, double deductible = 0, string couponName = "", double couponAmount = 0, int status = 0)
        {
            var where = Filter.Where(o => o.MallID == mallId);
            if (uid > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.UID == uid));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                where = Filter.And(where, Filter.Where(o => o.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Filter.And(where, Filter.Where(o => o.Mobile == mobile));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                where = Filter.And(where, Filter.Where(o => o.TradeSerialNo == tradeSerialNo));
            }
            if (tradeAmount > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.TradeAmount == tradeAmount));
            }
            if (startTime.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.TradeTime >= startTime));
            }
            if (endTime.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.TradeTime < endTime));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                where = Filter.And(where, Filter.Regex(o => o.ShopName, shopName));
            }
            if (shopId != 0)
            {
                where = Filter.And(where, Filter.Where(o => o.ShopID == shopId));
            }
            if (deductible > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.Deductible == deductible));
            }
            if (!string.IsNullOrEmpty(couponName))
            {
                where = Filter.And(where, Filter.Regex(o => o.CouponName, couponName));
            }
            if (couponAmount > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.CouponAmount == couponAmount));
            }
            if (status != 0)
            {
                where = Filter.And(where, Filter.Where(o => o.CouponStatus == status));
            }

            var count = await base.CountAsync(where);
            var sort = Sort.Descending(x => x.TradeTime);
            var list = await base.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<ConsumeCouponInfo>, long>(list, count);
        }

        public async Task<List<ConsumeCouponInfo>> GetListAsync(long mallId, long uid = 0, string cardNo = "", string mobile = "", string tradeSerialNo = "", double tradeAmount = 0, DateTime? startTime = null, DateTime? endTime = null, string shopName = "", long shopId = 0, double deductible = 0, string couponName = "", double couponAmount = 0, int status = 0)
        {
            var where = Filter.Where(o => o.MallID == mallId);
            if (uid > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.UID == uid));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                where = Filter.And(where, Filter.Where(o => o.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Filter.And(where, Filter.Where(o => o.Mobile == mobile));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                where = Filter.And(where, Filter.Where(o => o.TradeSerialNo == tradeSerialNo));
            }
            if (tradeAmount > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.TradeAmount == tradeAmount));
            }
            if (startTime.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.TradeTime.HasValue && o.TradeTime >= startTime));
            }
            if (endTime.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.TradeTime.HasValue && o.TradeTime < endTime));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                where = Filter.And(where, Filter.Regex(o => o.ShopName, shopName));
            }
            if (shopId != 0)
            {
                where = Filter.And(where, Filter.Where(o => o.ShopID == shopId));
            }
            if (deductible > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.Deductible == deductible));
            }
            if (!string.IsNullOrEmpty(couponName))
            {
                where = Filter.And(where, Filter.Regex(o => o.CouponName, couponName));
            }
            if (couponAmount > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.CouponAmount == couponAmount));
            }
            if (status != 0)
            {
                where = Filter.And(where, Filter.Where(o => o.CouponStatus == status));
            }

            //var sort = Sort.Descending(x => x.TradeTime);
            var list = await base.GetListAsync(where);
            return list;
        }

        public async Task UpdateOneByWinSAsync(ConsumeCouponInfo entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.CouponID == entity.CouponID);
            var flag = await ExistsAsync(filter);
            if (flag == false)
            {
                await InsertAsync(entity);
            }
            else
            {
                var update = Update.Set(o => o.TradeSerialNo, entity.TradeSerialNo)
                    .Set(o => o.UID, entity.UID)
                    .Set(o => o.Mobile, entity.Mobile)
                    .Set(o => o.CardNo, entity.CardNo)
                    .Set(o => o.ShopID, entity.ShopID)
                    .Set(o => o.ShopName, entity.ShopName)
                    .Set(o => o.TradeAmount, entity.TradeAmount)
                    .Set(o => o.TradeTime, entity.TradeTime)
                    .Set(o => o.CouponName, entity.CouponName)
                    .Set(o => o.Deductible, entity.Deductible)
                    .Set(o => o.CouponAmount, entity.CouponAmount)
                    .Set(o => o.CouponStatus, entity.CouponStatus)
                    .Set(o => o.VCode, entity.VCode)
                    .Set(o => o.OperatorShopID, entity.OperatorShopID)
                    .Set(o => o.OperatorShopName, entity.OperatorShopName)
                    .Set(o => o.VerifyTime, entity.VerifyTime)
                    .Set(o => o.UpdateTime, DateTime.Now);
                await UpdateOneAsync(o => o.MallID == entity.MallID && o.CouponID == entity.CouponID, update: update);
            }
        }
    }
}
