using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 投放渠道
    /// </summary>
    public class PutInChannelRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInChannel, long>
    {
        #region 查询投放渠道列表
        /// <summary>
        /// 查询投放渠道列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<PutInChannel>> GetList_Async(CouponChangeChannelV2? channel)
        {
            var filter = Filter.Eq(nameof(PutInChannel.State), State.Normal);
            if (channel.HasValue && channel.Value > 0)
            {
                filter = Filter.Eq(nameof(PutInChannel.ChannelEnumValue), channel.Value);
            }
            return await base.GetListAsync(filter: filter);
        }

        #endregion

        /// <summary>
        /// 根据主键ID获取其对应的投放渠道信息
        /// </summary>
        /// <param name="picID"></param>
        /// <returns></returns>
        public async Task<PutInChannel> GetByID(long picID)
        {
            return await base.GetAsync(picID);
        }
    }
}
