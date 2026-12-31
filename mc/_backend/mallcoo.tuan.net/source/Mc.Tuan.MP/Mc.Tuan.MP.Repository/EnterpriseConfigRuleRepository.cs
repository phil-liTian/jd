using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 企业配置规则
    /// </summary>
    [DependencyIoc(typeof(EnterpriseConfigRuleRepository))]
    public class EnterpriseConfigRuleRepository : BaseRepository_Mongo<EnterpriseConfigRule, long>
    {
        /// <summary>
        /// 获取配置规则列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<EnterpriseConfigRule>> GetListById(long mallID, long configId = 0)
        {
            var f = Filter.Where(x => x.MallId == mallID);
            f = Filter.And(f, Filter.Where(x => x.IsDel == false));
            if (configId > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.BusinessConfigId == configId));
            }
            var sort = Sort.Descending(nameof(EnterpriseConfigRule.ID));
            var list = await GetListAsync(f, null, sort);
            return list;
        }

        /// <summary>
        /// 判断是否存在指定团购长期有效得企微配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="tuanIdList"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, long>> IsExistLongTermRule(EnterpriseConfig config, List<long> tuanIdList)
        {
            var f = Filter.Where(x => x.MallId == config.MallId
              && x.IsDel == false && tuanIdList.Contains(x.TuanId) && x.PeriodType == PeriodType.LongTerm);

            if (config.ID > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.BusinessConfigId != config.ID));
            }

            var project = Projection.Include(nameof(EnterpriseConfigRule.ID))
                         .Include(nameof(EnterpriseConfigRule.ShowBeginTime))
                         .Include(nameof(EnterpriseConfigRule.ShowEndTime))
                         .Include(nameof(EnterpriseConfigRule.TuanId));
            var list = await GetListAsync(f, project);
            var tuanId = list.Count > 0 ? list.FirstOrDefault().TuanId : 0;
            return new Tuple<bool, long>(list.Count > 0, tuanId);
        }


        /// <summary>
        /// 判断规则是否已经存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanIdList"></param>
        /// <param name="configId"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, long>> IsExistSameRule(EnterpriseConfig config, List<long> tuanIdList)
        {
            var f = Filter.Where(x => x.MallId == config.MallId
              && x.IsDel == false && tuanIdList.Contains(x.TuanId));

            if (config.ID > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.BusinessConfigId != config.ID));
            }
            //指定日期
            if (config.PeriodType == PeriodType.LimitedValidity)
            {
                //二：判断是否存在指定团购固定期限重合得配置

                f = Filter.And(f, Filter.Where(x => config.ShowEndTime > x.ShowBeginTime && config.ShowEndTime < x.ShowEndTime
                  || config.ShowBeginTime <= x.ShowBeginTime && x.ShowEndTime < config.ShowEndTime
                  || config.ShowBeginTime >= x.ShowBeginTime && config.ShowBeginTime < x.ShowEndTime));
            }
            else
            {
                //长期有效
                //三：判断是否存在指定团购是否存在固定期限得企微配置
                f = Filter.And(f, Filter.Where(x => x.PeriodType == PeriodType.LimitedValidity));
            }

            var project = Projection.Include(nameof(EnterpriseConfigRule.ID))
                .Include(nameof(EnterpriseConfigRule.ShowBeginTime))
                .Include(nameof(EnterpriseConfigRule.ShowEndTime))
                          .Include(nameof(EnterpriseConfigRule.TuanId));
            var list = await GetListAsync(f, project);
            var tuanId = list.Count > 0 ? list.FirstOrDefault().TuanId : 0;
            return new Tuple<bool, long>(list.Count > 0, tuanId);
        }


        /// <summary>
        /// 删除规则
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="activityId"></param>
        /// <param name="mallId"></param>
        /// <param name="updator"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteRule(long tuanId, long configId, long mallId, string updator, long userId)
        {
            var filter = Filter.And(Filter.Eq(nameof(EnterpriseConfigRule.MallId), mallId),
                Filter.Eq(nameof(EnterpriseConfigRule.BusinessConfigId), configId),
                Filter.Eq(nameof(EnterpriseConfigRule.TuanId), tuanId),
                Filter.Eq(nameof(EnterpriseConfigRule.IsDel), false));
            var update = Update.Set(nameof(EnterpriseConfigRule.IsDel), true)
                       .Set(nameof(EnterpriseConfigRule.UpdateID), userId)
                       .Set(nameof(EnterpriseConfigRule.Updator), updator)
                       .Set(nameof(EnterpriseConfigRule.UpdateTime), DateTime.Now);
            var result = (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 删除多条规则
        /// </summary>
        /// <param name="configId"></param>
        /// <param name="mallId"></param>
        /// <param name="updator"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteManyRule(long configId, long mallId, string updator, long userId)
        {
            var filter = Filter.And(Filter.Eq(nameof(EnterpriseConfigRule.MallId), mallId),
                Filter.Eq(nameof(EnterpriseConfigRule.BusinessConfigId), configId),
                Filter.Eq(nameof(EnterpriseConfigRule.IsDel), false));
            var update = Update.Set(nameof(EnterpriseConfigRule.IsDel), true)
                               .Set(nameof(EnterpriseConfigRule.UpdateID), userId)
                               .Set(nameof(EnterpriseConfigRule.Updator), updator)
                               .Set(nameof(EnterpriseConfigRule.UpdateTime), DateTime.Now);
            var result = (await base.UpdateManyAsync(filter: filter, update: update)) != null;
            return result;
        }
    }
}
