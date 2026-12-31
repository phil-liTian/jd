using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ZhongDaGuoJi;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.ZhongDaGuoJi
{
    public class ZDGJCouponExchangeRepository : CustomBaseRepository_Mongo<ZDGJCouponExchange, long>
    {
        public ZDGJCouponExchangeRepository() : base()
        {

        }

        public async Task AddCouponExchange(ZDGJCouponExchange couponExchange)
        {
            await base.InsertAsync(couponExchange);
        }
    }
}
