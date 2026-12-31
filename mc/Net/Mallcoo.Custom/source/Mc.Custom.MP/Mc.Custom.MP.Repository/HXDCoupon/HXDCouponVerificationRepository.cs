using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Enum.Coupon;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.HXDCoupon
{
    public class HXDCouponVerificationRepository : CustomBaseRepository_Mongo<HXDCouponRecord, long>
    {
        /// <summary>
        /// 获取券核销记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<HXDCouponRecord>, long>> GetVerificationRecordList(long? mallID, HXCCouponRuleType ruleType, string mobile, string tradeSerialNo, int pageSize, int pageIndex, HXCCouponType couponType = HXCCouponType.Vouchers, bool isRefund = false)
        {
            var filter = Filter.Empty;
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            if (!isRefund)
            {//
                filter = Filter.And(filter, Filter.Where(x => x.RefundType == null));
            }
            else
            {//退单
                filter = Filter.And(filter, Filter.Where(x => x.RefundType == HXCRefundCouponType.Normal || x.RefundType == HXCRefundCouponType.Unusual));
            }
            if (ruleType != HXCCouponRuleType.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.RuleType == ruleType));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.TradeSerialNo == tradeSerialNo));
            }
            if (couponType == HXCCouponType.Vouchers)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == HXCCouponType.Vouchers || e.CouponType == null));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == couponType));
            }

            var sort = Sort.Descending(x => x.CreatTime).Descending(x => x.ID);
            var count = await base.CountAsync(filter);

            if (pageIndex == 0)
            {
                var allList = await base.GetListAsync(filter, sort: sort);
                return new Tuple<List<HXDCouponRecord>, long>(allList, count);
            }

            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<HXDCouponRecord>, long>(list, count);

        }

        /// <summary>
        /// 获取券核销记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<HXDCouponRecord> GetVerificationRecordByID(long rid)
        {
            return await base.GetAsync(rid);
        }


        /// <summary>
        /// 根据ID获取券规则配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<HXDCouponRecord> GetRuleByID(long id)
        {
            return await base.GetAsync(id);
        }

        /// <summary>
        /// 更新核销信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateCouponRecord(HXDCouponRecord model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            await base.UpdateOneAsync(filter, model);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertVerificationRecord(HXDCouponRecord model)
        {
            await base.InsertAsync(model);
        }


    }
}
