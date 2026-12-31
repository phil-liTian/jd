using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.LYH
{
    /// <summary>
    /// HXDCouponRebate
    /// </summary>
    public class CouponRebateRepo: CustomBaseRepository_Mongo<HXDCouponRebate, long>
    {

        public async Task<HXDCouponRebate> GetCouponRebateAsync(long mallId)
        {
            return await base.GetAsync(Filter.Where(o => o.MallID == mallId && !o.IsDel && o.Status == Enum.Coupon.HXDCouponRebateStatus.OnLine));
        }

    }


}
