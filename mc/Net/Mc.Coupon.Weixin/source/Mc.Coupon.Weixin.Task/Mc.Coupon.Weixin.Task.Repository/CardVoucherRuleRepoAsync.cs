using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Repository
{
    public class CardVoucherRuleRepoAsync : WxCouponBaseRepository_MongoAsync<CardVoucherRule, long>
    {
        public async Task<List<CardVoucherRule>> GetRuleListByIds(List<long> ids)
        {
            return await GetListAsync(x => ids.Contains(x.ID));
        }

        /// <summary>
        /// 根据ID集合获取其对应的基础信息集合
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetBaseInfoByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo).Include(x => x.RuleName);

            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 查询一个过期的券批次并将退的状态改成执行中
        /// </summary>
        /// <returns></returns>
        public async Task<CardVoucherRule> FindOneOverDueAndUpdateExecuting(long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.OverdueReturnType == Enum.WxCoupon.ExecuteStatus.None);
            var update = Update.Set(x => x.OverdueReturnType, ExecuteStatus.Executing);
            return await FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 查询一个执行中的将退的状态改成退还中
        /// </summary>
        /// <returns></returns>
        public async Task<CardVoucherRule> FindOneExecutingAndUpdateOnReturn(long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.OverdueReturnType == Enum.WxCoupon.ExecuteStatus.Executing);
            var update = Update.Set(x => x.OverdueReturnType, ExecuteStatus.OnReturn);
            return await FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新券批次退的状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateOverDueStatus(long id, ExecuteStatus type)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.OverdueReturnType, type);
            await UpdateOneAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 查询已过期券批次数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetOverDueCount(DateTime? overDueTime = null)
        {
            /*微信券已暂停的券批次不会自动变更为已过期，所以此处查询需要包含暂停的券*/
            var filter = Filter.Where(x => x.MallID > 0 &&
            (x.StockStatus == Enum.WxCoupon.WxStockStatus.stoped || x.StockStatus == Enum.WxCoupon.WxStockStatus.paused) &&
            x.OverdueReturnType == Enum.WxCoupon.ExecuteStatus.None);
            if (overDueTime != null)
            {
                //查找过期时间小于传入时间的 没传时间的就是所有的
                filter = filter & Filter.Lte(x => x.AvailableEndTime, overDueTime.Value);
            }
            return await CountAsync(filter);
        }

        /// <summary>
        /// 查询退还执行中的批次ID列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetListExecuting()
        {
            var filter = Filter.Where(x => x.OverdueReturnType == Enum.WxCoupon.ExecuteStatus.Executing);
            var projection = Projection.Include(x => x.ID);
            var result = await GetListAsync(filter, projection);
            if (result != null && result.Count > 0)
            {
                return result.Select(x => x.ID).ToList();
            }
            else
            {
                return new List<long>();
            }
        }

        /// <summary>
        /// 查询已过期的批次ID列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetOverDueIdList(DateTime? overDueTime = null)
        {
            /*微信券已暂停的券批次不会自动变更为已过期，所以此处查询需要包含暂停的券*/
            var filter = Filter.Where(x => x.MallID > 0 &&
            (x.StockStatus == Enum.WxCoupon.WxStockStatus.stoped || x.StockStatus == Enum.WxCoupon.WxStockStatus.paused) &&
            x.OverdueReturnType == Enum.WxCoupon.ExecuteStatus.None);
            if (overDueTime != null)
            {
                //查找过期时间小于传入时间的 没传时间的就是所有的
                filter = filter & Filter.Lte(x => x.AvailableEndTime, overDueTime.Value);
            }
            var projection = Projection.Include(x => x.ID);
            var result = await GetListAsync(filter, projection);
            if (result != null && result.Count > 0)
            {
                return result.Select(x => x.ID).ToList();
            }
            else
            {
                return new List<long>();
            }
        }
    }
}