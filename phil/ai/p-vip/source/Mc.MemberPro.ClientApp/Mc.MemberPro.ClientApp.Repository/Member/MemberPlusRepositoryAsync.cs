using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 付费会员 - 异步仓储
    /// </summary>
    public class MemberPlusRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlus, long>
    {
        /// <summary>
        /// 获取当前用户在当前商场的付费会员信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户UID</param>
        /// <returns></returns>
        public async Task<MemberPlus> GetUseByUID(long mallID, long userID)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.UserID == userID && !x.Del, x => new { x.ID, x.Status, x.MemberPlusStatus, x.EnableTime, x.ExpireTime, x.FirstBuyTime, x.CardLevelID, x.IDNumber, x.RealName });
        }
    }
}
