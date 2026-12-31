using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.DevConfig;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class DevConfigAccountRepo : ClientUserBaseRepository_Mongo<DevConfigAccount, long>
    {
        public Task<DevConfigAccount> GetAccountAsync(long userId) => GetAsync(userId, readPreference: ReadPreference.Primary);

        public Task<List<DevConfigAccount>> QueryAccountsAsync(string keyword, bool? enabled,
            IReadOnlyCollection<string> administratorKeys, int pageIndex, int pageSize)
        {
            var filter = Filter.Nin(x => x.AccountKey, administratorKeys);
            if (!string.IsNullOrWhiteSpace(keyword))
                filter &= Filter.Regex(x => x.Account, new BsonRegularExpression(Regex.Escape(keyword), "i"));
            if (enabled.HasValue) filter &= Filter.Eq(x => x.Enabled, enabled.Value);
            return GetListAsync(filter, Builders<DevConfigAccount>.Projection.Exclude(x => x.Changes),
                Sort.Descending(x => x.CreateTime).Descending(x => x.ID), pageSize + 1,
                (pageIndex - 1) * pageSize, readPreference: ReadPreference.Primary);
        }

        public async Task<bool> TryInsertAccountAsync(DevConfigAccount account)
        {
            try
            {
                await InsertAsync(account, WriteConcern.WMajority);
                return true;
            }
            catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return false;
            }
        }

        public async Task<bool> TryUpdateAccountAsync(long userId, long revision, List<string> tools, bool enabled,
            DevConfigPermissionChange change)
        {
            var result = await UpdateOneAsync(CreateRevisionFilter(userId, revision),
                CreatePermissionUpdate(tools, enabled, change), writeConcern: WriteConcern.WMajority);
            return result.ModifiedCount == 1;
        }

        public static FilterDefinition<DevConfigAccount> CreateRevisionFilter(long userId, long revision) =>
            Builders<DevConfigAccount>.Filter.Eq(x => x.ID, userId)
                & Builders<DevConfigAccount>.Filter.Eq(x => x.Revision, revision);

        public static UpdateDefinition<DevConfigAccount> CreatePermissionUpdate(List<string> tools, bool enabled,
            DevConfigPermissionChange change) => Builders<DevConfigAccount>.Update
            .Set(x => x.Tools, tools).Set(x => x.Enabled, enabled).Set(x => x.UpdateTime, change.Time)
            .Inc(x => x.Revision, 1L).Push(x => x.Changes, change);
    }
}
