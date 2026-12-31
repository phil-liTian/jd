using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;

namespace Mc.Gift.Repository
{
    public class GiftRiskRuleRepo : GiftBaseRepository_Mongo<GiftRiskRule, long>
    {
        private IMongoCollection<GiftRiskRule> Rules => Database.GetCollection<GiftRiskRule>("GiftRiskRule").WithReadPreference(ReadPreference.Primary);

        public GiftRiskRuleRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {
        }

        public virtual Task<GiftRiskRule> GetRuleAsync(long mallID, long id)
        {
            return Rules.Find(x => x.MallID == mallID && x.ID == id && !x.IsDeleted).FirstOrDefaultAsync();
        }

        public virtual Task<GiftRiskRule> MatchAsync(long mallID, long giftID, DateTime time)
        {
            return Rules.Find(x => x.MallID == mallID && !x.IsDeleted && x.IsEnabled && x.StartTime <= time && x.EndTime > time && x.Gifts.Any(g => g.GiftID == giftID)).FirstOrDefaultAsync();
        }

        public virtual Task<List<GiftRiskRule>> GetOverlappingAsync(long mallID, long? excludedID, DateTime start, DateTime end)
        {
            return Rules.Find(CreateOverlapFilter(mallID, excludedID, start, end)).ToListAsync();
        }

        internal static FilterDefinition<GiftRiskRule> CreateOverlapFilter(long mallID, long? excludedID, DateTime start, DateTime end)
        {
            var filter = Filter.Eq(x => x.MallID, mallID) & Filter.Eq(x => x.IsDeleted, false) & Filter.Lt(x => x.StartTime, end) & Filter.Gt(x => x.EndTime, start);
            if (excludedID.HasValue)
            {
                filter &= Filter.Ne(x => x.ID, excludedID.Value);
            }

            return filter;
        }

        public virtual async Task<(List<GiftRiskRule> Items, long Count)> GetPageAsync(long mallID, bool? enabled, int page, int size)
        {
            var filter = Filter.Where(x => x.MallID == mallID && !x.IsDeleted);
            if (enabled.HasValue)
            {
                filter &= Filter.Eq(x => x.IsEnabled, enabled.Value);
            }

            var count = await Rules.CountDocumentsAsync(filter);
            var items = await Rules.Find(filter).SortByDescending(x => x.ID).Skip((page - 1) * size).Limit(size).ToListAsync();
            return (items, count);
        }

        public virtual async Task<bool> UpdateRuleAsync(GiftRiskRule rule)
        {
            var update = Update.Set(x => x.IsEnabled, rule.IsEnabled).Set(x => x.IsDeleted, rule.IsDeleted).Set(x => x.StartTime, rule.StartTime).Set(x => x.EndTime, rule.EndTime).Set(x => x.Gifts, rule.Gifts).Set(x => x.Levels, rule.Levels).Set(x => x.UpdateTime, rule.UpdateTime).Set(x => x.UpdatorID, rule.UpdatorID).Set(x => x.Updator, rule.Updator);
            var result = await Rules.UpdateOneAsync(x => x.ID == rule.ID && x.MallID == rule.MallID && !x.IsDeleted, update);
            return result.MatchedCount == 1;
        }
    }
}
