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
    /// 付费会员配置
    /// </summary>
    public class MemberPlusConfigRepositoryAsync : MemberProBaseRepositoryAsync_Mongo<MemberPlusConfig, long>
    {
        /// <summary>
        /// 根据mid获取付费会员配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MemberPlusConfig> GetByMid(long mallID)
        {
            return await GetAsync(x => x.MallID == mallID && x.Status == 1 && !x.Del);
        }

        /// <summary>
        /// 获取当前正常可以购买的付费会员配置，在提交订单时使用
        /// </summary>
        /// <returns></returns>
        public async Task<MemberPlusConfig> GetBuyByPay(long mallID)
        {
            return await base.GetAsync(x => x.MallID == mallID && !x.Del && x.Status == 1, x => new { x.ID, x.RebuyDayBeforeExpired, x.CardSwitch, x.ChangeCardAdvanceDay, x.AllowRenew, x.AllowCoupon });
        }

        /// <summary>
        /// 获取当前正常可以购买的付费会员配置，在展示时使用
        /// </summary>
        /// <returns></returns>
        public async Task<MemberPlusConfig> GetBuyByInfo(long mallID)
        {
            var projection = Projection.Exclude(x => x.Agreement);
            var filter = Filter.Where(x => x.MallID == mallID && !x.Del && x.Status == 1);
            return await base.GetAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 获取当前正常可以购买的付费会员配置的协议内容
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MemberPlusConfig> GetAgreement(long mallID)
        {
            //var projection = Projection.Include(x => x.Agreement);

            var filter = Filter.Where(x => x.MallID == mallID && !x.Del && x.Status == 1);
            return await base.GetAsync(filter: filter, projection: null);
        }
    }
}
