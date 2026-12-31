using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class XYTGHGiftCouponSettingRepo : CustomBaseRepository_Mongo<XYTGHGiftCouponSetting, long>
    {
        public async Task<XYTGHGiftCouponSetting> GetAsync(long mallId, long cardVoucherRuleID, DateTime time)
        {
            return await GetAsync(o => o.MallID == mallId && o.IsDel == false && o.CardVoucherRuleID == cardVoucherRuleID && o.StartTime <= time && o.EndTime >= time);
        }

        public async Task<XYTGHGiftCouponSetting> GetAsync(long mallId, string cardVoucherRuleNo, DateTime time)
        {
            return await GetAsync(o => o.MallID == mallId && o.IsDel == false && o.CardVoucherRuleNo == cardVoucherRuleNo && o.StartTime <= time && o.EndTime >= time);
        }

        /// <summary>
        /// 按MallID获取卷配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<XYTGHGiftCouponSetting>> GetByMallIDAsync(long mallId)
        {
            return await GetListAsync(o => o.MallID == mallId && o.IsDel == false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cardVoucherRuleNo">券模板编码</param>
        /// <returns></returns>
        public async Task<List<XYTGHGiftCouponSetting>> getByMallIDAndRuleIDAsync(long mallId)
        {
            return await GetListAsync(o => o.MallID == mallId && o.IsDel == false);
        }
    }
}
