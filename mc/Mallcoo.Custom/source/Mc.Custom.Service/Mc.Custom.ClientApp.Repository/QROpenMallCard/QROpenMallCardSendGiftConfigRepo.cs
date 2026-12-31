using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Custom.Entity.QROpenMallCard;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.QROpenMallCard
{
    public class QROpenMallCardSendGiftConfigRepo : CustomBaseRepository_Mongo<QROpenMallCardSendGiftConfig, long>
    {
        public async Task ChangeCouponStock(QROpenMallCardSendGiftConfig entity)
        {
            var updater = Update.Unset(o => o.IsRewardCoupon);
            for (int i = 0; i < entity.CouponRuleList.Count; i++)
            {
                updater.Inc(o => o.CouponRuleList[i].RemainCount, -entity.CouponRuleList[i].RewardCount);
            }
            await UpdateOneAsync(o => o.ID == entity.ID, updater);
        }

        public async Task SendOneGift(QROpenMallCardSendGiftConfig entity)
        {
            var updater = Update.Inc(o => o.OpenNum, 1);
            await UpdateOneAsync(o => o.ID == entity.ID, updater);
        }
    }
}
