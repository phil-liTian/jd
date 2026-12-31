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
    public class HXDCouponRuleRepository : CustomBaseRepository_Mongo<HXDCouponRule, long>
    {
        /// <summary>
        /// 获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<HXDCouponRule>, long>> GetRuleList(long? mallID, HXCCouponRuleType ruleType, string shopName, HXCCouponRuleStatus? ruleStatus, int pageSize, int pageIndex, HXCCouponType couponType = HXCCouponType.Vouchers)
        {
            var filter = Filter.Empty;
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID && !x.IsDel));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(filter, Filter.Where(e => e.ApprovalShopList.Any(o => o.ShopName.Contains(shopName))));
            }
            if (ruleType != HXCCouponRuleType.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.RuleType == ruleType));
            }
            if (ruleStatus.HasValue && ruleStatus.Value != HXCCouponRuleStatus.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.RuleStatus == ruleStatus.Value));
            }

            if (couponType == HXCCouponType.Vouchers)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == HXCCouponType.Vouchers || e.CouponType == null));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == couponType));
            }

            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime).Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<HXDCouponRule>, long>(list, count);

        }

        /// <summary>
        /// 根据ID获取券规则配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<HXDCouponRule> GetRuleByID(long id)
        {
            return await base.GetAsync(id);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateCouponRule(HXDCouponRule model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            var update = Builders<HXDCouponRule>.Update
                .Set(x => x.RuleStartTime, model.RuleStartTime)
                .Set(x => x.RuleEndTime, model.RuleEndTime)
                .Set(x => x.ActivityStartTime, model.ActivityStartTime)
                .Set(x => x.ActivityEndTime, model.ActivityEndTime)
                .Set(x => x.RuleAmount, model.RuleAmount)
                .Set(x => x.RuleType, model.RuleType)
                .Set(x => x.ApprovalShopList, model.ApprovalShopList)
                .Set(x => x.RuleStatus, model.RuleStatus)
                .Set(x => x.DiscountAmount, model.DiscountAmount)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertRule(HXDCouponRule model)
        {
            await base.InsertAsync(model);
        }

        public async Task DeleteRule(long ruleID, HXDCouponRule model)
        {
            var filter = Filter.Where(x => x.ID == ruleID);
            var update = Builders<HXDCouponRule>.Update
                .Set(x => x.IsDel, true)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

    }
}
