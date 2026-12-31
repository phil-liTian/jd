using Mc.Promotion.ActivityEntity;
using Mc.Promotion.BaseRepository;
using MongoDB.Bson;
using MongoDB.Driver;
using ActEntity = Mc.Promotion.ActivityEntity.Promotion;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>活动用户身份的商场级汇总。</summary>
    public class ActivityLabelSummaryRepo : MallSPBaseRepository_Mongo<ActivityLabelSummary, ObjectId>
    {
        public Task<TResult> UpdateActivityAsync<TResult>(IMongoCollection<ActEntity> activities,
            long activityId, FilterDefinition<ActEntity> filter, bool writesLabels,
            Func<IClientSessionHandle, FilterDefinition<ActEntity>, CancellationToken, Task<TResult>> update,
            Func<TResult, bool> matched)
        {
            // 使用活动写入的数据库实例，让两次写入共享同一个 session。
            var summaries = activities.Database.GetCollection<ActivityLabelSummary>(CollectionName);
            return ActivityLabelSummaryUpdater.UpdateActivityAsync(activities, summaries, activityId, filter, writesLabels, update, matched);
        }
    }
}
