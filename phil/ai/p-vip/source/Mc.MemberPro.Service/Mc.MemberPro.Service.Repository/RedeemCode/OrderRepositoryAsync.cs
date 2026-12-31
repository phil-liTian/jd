using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MemberPro.Enum;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 兑换码明细
    /// </summary>
    public class RedeemCodeDetailRepoAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<RedeemCodeDetail, long>
    {
        /// <summary>
        /// 兑换完成时更新兑换码明细
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="userID"></param>
        /// <param name="cardNo"></param>
        /// <param name="Mobile"></param>
        /// <returns></returns>
        public async Task<RedeemCodeDetail> CompleteRedeem(long ID, long userID, string cardNo, string Mobile)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.ID == ID &&
                                           x.RedeemCodeStatus == RedeemCodeStatus.NotRedeem
                                           && x.EnableTime <= nowTime && x.ExpireTime > nowTime);
            var update = Update.Set(m => m.UserID, userID)
                .Set(m => m.CardNo, cardNo)
                .Set(m => m.Mobile, Mobile)
                .Set(m => m.RedeemTime, DateTime.Now)
                .Set(m => m.RedeemCodeStatus, RedeemCodeStatus.Redeemed);
            
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
    }
}
