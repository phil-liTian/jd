using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Repository;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.API.Repository.WxCoupon
{
    public class WxApiConfigRepoAsync : WxCouponBaseRepository_MongoAsync<WxApiConfig, long>
    {
        public async Task Save(WxApiConfig entity)
        {
            await base.UpdateOneAsync(e => e.MallID == entity.MallID, entity);
        }
    }
}