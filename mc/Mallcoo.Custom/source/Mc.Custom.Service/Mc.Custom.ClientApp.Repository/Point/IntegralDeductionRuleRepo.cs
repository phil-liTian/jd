using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BJHJ;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Point
{
    public class IntegralDeductionRuleRepo : CustomBaseRepository_Mongo<IntegralDeductionRule, long>
    {
        public async Task<IEnumerable<IntegralDeductionRule>> GetActiveList(long mallId, long? ruleId = null)
        {
            var now = DateTime.Now;
            var filter = Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.Gte(o => o.ActivityEnd, now.Date), Filter.Lte(o => o.ActivityBegin, now.Date), Filter.Eq(o => o.Status, 1), Filter.Eq(o => o.IsDel, false));
            if (ruleId.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ID, ruleId.Value));
            }
            return await GetListAsync(filter);
        }

        public async Task<IEnumerable<IntegralDeductionRule>> GetAllActiveList()
        {
            var now = DateTime.Now;
            var filter = Filter.And(Filter.Gte(o => o.ActivityEnd, now), Filter.Lte(o => o.ActivityBegin, now), Filter.Eq(o => o.Status, 1), Filter.Eq(o => o.IsDel, false));
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 使用单笔抵扣信息更新规则中的统计内容
        /// </summary>
        /// <param name="ruleId">规则ID</param>
        /// <param name="deductionAmount">抵扣金额</param>
        /// <param name="orderTime">抵扣时间</param>
        /// <returns></returns>
        public async Task UpdateBySingleDeduction(long ruleId, double deductionAmount, DateTime orderTime)
        {
            var updater = Update.Inc(o => o.SingeTotalAmount, deductionAmount).Inc(o => o.SingeTotalCount, 1).Inc(o => o.OrderTotalAmount, deductionAmount).Inc(o => o.OrderTotalCount, 1).Set(o => o.LastOrderTime, orderTime);
            await UpdateOneAsync(Filter.Where(o => o.ID == ruleId), updater);
        }

        /// <summary>
        /// 更新规则的统计信息 - 清零当日数据
        /// </summary>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public async Task UpdateRuleStatisticsData(long ruleId)
        {
            await UpdateOneAsync(Filter.Where(o => o.ID == ruleId), Update.Set(o => o.SingeTotalAmount, 0).Set(o => o.SingeTotalCount, 0));
        }

        /// <summary>
        /// 更新规则的统计信息 - 清零当日数据
        /// </summary>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public async Task<IntegralDeductionRule> UpdateRuleStatisticsDataAndGet(long ruleId)
        {
            await UpdateRuleStatisticsData(ruleId);
            return await GetAsync(o => o.ID == ruleId);
        }
    }
}
