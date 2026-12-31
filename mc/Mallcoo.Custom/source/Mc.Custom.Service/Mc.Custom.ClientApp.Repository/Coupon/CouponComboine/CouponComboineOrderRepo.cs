using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons.Comboine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon.CouponComboine
{
    /// <summary>
    /// 券组合订单
    /// </summary>
    public class CouponComboineOrderRepo : MLong_CustomRepostory<CouponComboineOrder>
    {
        public async Task ChangeStatus(Expression<Func<CouponComboineOrder, bool>> filterExp, Enum.Coupons.CouponComboine.OrderStatus status)
        {
            var updater = Update.Set(o => o.Status, status);
            await UpdateOneAsync(filterExp, updater);
        }
    }
}
