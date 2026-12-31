using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 我的优惠券
    /// </summary>
    public class CouponRepo : MallSPBaseRepository_Mongo<Coupon, long>
    {
        #region 我领取过的券
        /// <summary>
        /// 我领取过的券
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="pid">优惠ID</param>
        /// <param name="refid">券ID</param>
        /// <returns></returns>
        public async Task<List<Coupon>> IsReceived(long mid, long uid, long pid)
        {
            return await GetListAsync(x => x.MallID == mid && x.PromotionID == pid && x.UID == uid);
        }

        #endregion


        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> CouponInsert(Coupon entity)
        {
            await InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
