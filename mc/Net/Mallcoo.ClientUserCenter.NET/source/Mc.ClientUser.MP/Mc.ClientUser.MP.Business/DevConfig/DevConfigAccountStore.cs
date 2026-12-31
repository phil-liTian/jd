using Mc.ClientUser.Entity.DevConfig;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.DevConfig
{
    public class DevConfigAccountStore : IDevConfigAccountStore
    {
        private DevConfigAccountRepo Repo => RepositoryContainer.Resolve<DevConfigAccountRepo>();
        public Task<DevConfigAccount> GetAsync(long userId) => Repo.GetAccountAsync(userId);
        public Task<List<DevConfigAccount>> QueryAsync(string keyword, bool? enabled, IReadOnlyCollection<string> administratorKeys,
            int pageIndex, int pageSize) => Repo.QueryAccountsAsync(keyword, enabled, administratorKeys, pageIndex, pageSize);
        public Task<bool> TryInsertAsync(DevConfigAccount account) => Repo.TryInsertAccountAsync(account);
        public Task<bool> TryUpdateAsync(long userId, long revision, List<string> tools, bool enabled,
            DevConfigPermissionChange change) => Repo.TryUpdateAccountAsync(userId, revision, tools, enabled, change);
    }
}
