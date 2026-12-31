using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ZhongDaGuoJi;
using System;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.ZhongDaGuoJi
{
    public class ZDGJCouponExchangeRuleRepository : CustomBaseRepository_Mongo<ZDGJCouponExchangeRule, long>
    {
        public ZDGJCouponExchangeRuleRepository() : base()
        {

        }

        public async Task AddCouponExchangeRule(ZDGJCouponExchangeRule couponExchangeRule)
        {
            couponExchangeRule.CreateTime = DateTime.Now;
            couponExchangeRule.UpdateTime = DateTime.Now;
            couponExchangeRule.IsDel = false;
            await base.InsertAsync(couponExchangeRule);
        }

        public async Task UpdateCouponExchangeRule(ZDGJCouponExchangeRule couponExchangeRule)
        {
            couponExchangeRule.UpdateTime = DateTime.Now;
            await base.FindOneAndUpdateAsync(s => s.ID == couponExchangeRule.ID, couponExchangeRule);
        }

        public async Task DelCouponExchangeRule(ZDGJCouponExchangeRule couponExchangeRule)
        {
            couponExchangeRule.UpdateTime = DateTime.Now;
            couponExchangeRule.IsDel = true;
            await base.FindOneAndUpdateAsync(s => s.ID == couponExchangeRule.ID, couponExchangeRule);
        }

        public async Task<ZDGJCouponExchangeRule> GetCouponExchangeRuleByMallID(long MallID)
        {
            return await base.GetAsync(s => s.MallID == MallID && !s.IsDel);
        }

        public async Task<ZDGJCouponExchangeRule> GetCouponExchangeRuleByID(long ID)
        {
            return await base.GetAsync(s => s.ID == ID && !s.IsDel);
        }
    }
}
