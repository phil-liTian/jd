using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ZhongDaGuoJi;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.ZhongDaGuoJi
{
    public class ZDGJCouponExchangeRuleRepository : CustomBaseRepository_Mongo<ZDGJCouponExchangeRule, long>
    {
        public ZDGJCouponExchangeRuleRepository() : base()
        {

        }

        public async Task<ZDGJCouponExchangeRule> GetCouponExchangeRuleByMallID(long MallID)
        {
            return await base.GetAsync(s => s.MallID == MallID && !s.IsDel);
        }
    }
}
