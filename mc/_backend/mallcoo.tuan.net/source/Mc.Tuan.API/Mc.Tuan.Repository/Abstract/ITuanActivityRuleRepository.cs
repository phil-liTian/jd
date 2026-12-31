using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface ITuanActivityRuleRepository
    {
        /// <summary>
        /// 获取团购属营销规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<TuanActivityRule> GetActivityRuleByMallId(long mallId, long tuanId = 0);
        /// <summary>
        /// 根据团购Ids获取营销规则列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIdList"></param>
        /// <returns></returns>
        Task<List<TuanActivityRule>> GetActivityRuleByTuanIds(long mallId, IEnumerable<long> tuanIdList);

        /// <summary>
        /// 根据活动Ids获取营销规则列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityIds"></param>
        /// <returns></returns>
        Task<List<TuanActivityRule>> GetActivityRuleByActivityIds(long mallId, IEnumerable<long> activityIds);

        /// <summary>
        /// 获取团购属营销规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<List<TuanActivityRule>> GetAllActivityRule(List<long> tuanIds);
    }
}
