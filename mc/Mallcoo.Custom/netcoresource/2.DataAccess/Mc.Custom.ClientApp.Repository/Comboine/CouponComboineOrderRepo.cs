using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons.Comboine;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Entity.NoCarNotify;
using Mc.Custom.Util;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.NoCarNotify
{
    public class CouponComboineOrderRepo
    {
        private static CustomBaseRepository_Mongo<CouponComboineOrder, long> couponComboineOrderRepo
           = ServiceContainer.Resolve<CustomBaseRepository_Mongo<CouponComboineOrder, long>>();

        public CustomBaseRepository_Mongo<CouponComboineOrder, long> Repository()
        {
            return couponComboineOrderRepo;
        }

        public async Task ChangeStatus(Expression<Func<CouponComboineOrder, bool>> filterExp, Enum.Coupons.CouponComboine.OrderStatus status)
        {
            var updater = Builders<CouponComboineOrder>.Update.Set(o => o.Status, status);
            await couponComboineOrderRepo.UpdateOneAsync(filterExp, updater);
        }
    }
}
