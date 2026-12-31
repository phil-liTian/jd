using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.MP.Repository
{
    [DependencyIoc(typeof(TuanActivityRuleRepository))]
    public class TuanActivityRuleRepository : BaseRepository_Mongo<TuanActivityRule, long>
    {
        /// <summary>
        /// 获取营销活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<TuanActivityRule>> GetListById(long mallID, long activityId=0,string type="")
        {
            var f = Filter.Where(x => x.MallId == mallID);
            f = Filter.And(f, Filter.Where(x => x.Status != TuanActivityRuleStatus.Deleted));
            if (activityId > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.ActivityId == activityId));
            }
            if (!string.IsNullOrEmpty(type))
            {
                f = Filter.And(f, Filter.Where(x => x.ActivityType == (TuanActivityType)int.Parse(type)));
            }
            var sort = Sort.Descending(nameof(TuanActivityRule.ID));
            var list = await GetListAsync(f, null, sort);
            return list;
        }

        /// <summary>
        /// 判断营销规则是否已经存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        /// <param name="tuanIdList"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public async Task<bool> IsExistSameActivityRule(long mallID, TuanActivityType type,List<long> tuanIdList,long activityId = 0)
        {
            var f = Filter.Where(x => x.MallId == mallID
              && x.Status == Enum.TuanActivityRuleStatus.Normal
              && x.ActivityType == type);
            if (activityId > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.ActivityId != activityId));
            }
            f = Filter.And(f, Filter.Where(x => tuanIdList.Contains(x.TuanId)));
            var list = await GetListAsync(f);
            return list.Count>0;
        }
        /// <summary>
        /// 删除营销活动规则
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="activityId"></param>
        /// <param name="mallId"></param>
        /// <param name="updator"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteRule(long tuanId,long activityId,long mallId, string updator, long userId)
        {
            var filter = Filter.And(Filter.Eq(nameof(TuanActivityRule.MallId), mallId),
                Filter.Eq(nameof(TuanActivityRule.ActivityId), activityId),
                Filter.Eq(nameof(TuanActivityRule.TuanId), tuanId),
                Filter.Eq(nameof(TuanActivityRule.Status), TuanActivityRuleStatus.Normal));
            var update = Update.Set(nameof(TuanActivityRule.Status), TuanActivityRuleStatus.Deleted)
                               .Set(nameof(TuanActivityRule.DeleteUserID), userId)
                               .Set(nameof(TuanActivityRule.Deleter), updator)
                               .Set(nameof(TuanActivityRule.DeleteTime), DateTime.Now);
            var result= (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
            return result;
        }
        /// <summary>
        /// 删除多条营销规则
        /// </summary>
        /// <param name="activityId"></param>
        /// <param name="mallId"></param>
        /// <param name="updator"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteManyRule(long activityId, long mallId, string updator, long userId)
        {
            var filter = Filter.And(Filter.Eq(nameof(TuanActivityRule.MallId), mallId),
                Filter.Eq(nameof(TuanActivityRule.ActivityId), activityId),
                Filter.Eq(nameof(TuanActivityRule.Status), TuanActivityRuleStatus.Normal));
            var update = Update.Set(nameof(TuanActivityRule.Status), TuanActivityRuleStatus.Deleted)
                               .Set(nameof(TuanActivityRule.DeleteUserID), userId)
                               .Set(nameof(TuanActivityRule.Deleter), updator)
                               .Set(nameof(TuanActivityRule.DeleteTime), DateTime.Now);
            var result = (await base.UpdateManyAsync(filter: filter, update: update)) != null;
            return result;
        }
    }
}
