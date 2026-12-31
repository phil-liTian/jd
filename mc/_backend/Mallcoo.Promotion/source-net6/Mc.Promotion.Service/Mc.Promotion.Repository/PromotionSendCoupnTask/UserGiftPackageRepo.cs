using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository.PromotionSendCoupnTask
{
    /// <summary>
    /// 用户礼包关系表
    /// </summary>
    public class UserGiftPackageRepo : MallSPBaseRepository_Mongo<UserGiftPackage, long>
    {
        /// <summary>
        /// 领取大礼包
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="giftPackageRefID"></param>
        /// <returns></returns>
        public async Task<UserGiftPackage> UseGiftPackage(long mallID,long userID,long giftPackageRefID,long giftPackageID)
        {
            //userGiftPackageRepo.FindOneAndUpdateAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID && t.GiftPackageID == giftPackageID && t.IsGet == false, UserGiftPackageRepo.Update.Set("IsGet", true).Set("GetTime", DateTime.Now));

            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.UserID,userID),
                                Filter.Eq(x => x.GiftPackageRefID, giftPackageRefID),
                                Filter.Eq(x => x.IsGet,false)
                );
            if(giftPackageID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.GiftPackageID, giftPackageID) );
            }
            var update = Update.Set(x => x.IsGet, true).Set(x => x.GetTime, DateTime.Now);

            return await base.FindOneAndUpdateAsync(filter, update);
        }
    }
}
