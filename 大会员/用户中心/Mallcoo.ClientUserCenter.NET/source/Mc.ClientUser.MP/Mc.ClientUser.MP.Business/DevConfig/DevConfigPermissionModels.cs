using Mc.ClientUser.Entity.DevConfig;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.DevConfig
{
    public class DevConfigUser
    {
        public long ID { get; set; }
        public string Account { get; set; }
    }

    public class DevConfigAccess
    {
        public bool IsAdministrator { get; set; }
        public List<string> Tools { get; set; } = new List<string>();
        public bool CanEnter => IsAdministrator || Tools.Count > 0;
        public bool HasTool(string tool) => IsAdministrator || Tools.Contains(tool);
    }

    public class DevConfigAccountPage
    {
        public List<DevConfigAccount> Items { get; set; } = new List<DevConfigAccount>();
        public int PageIndex { get; set; }
        public bool HasNextPage { get; set; }
    }

    public interface IDevConfigAccountStore
    {
        Task<DevConfigAccount> GetAsync(long userId);
        Task<List<DevConfigAccount>> QueryAsync(string keyword, bool? enabled, IReadOnlyCollection<string> administratorKeys, int pageIndex, int pageSize);
        Task<bool> TryInsertAsync(DevConfigAccount account);
        Task<bool> TryUpdateAsync(long userId, long revision, List<string> tools, bool enabled, DevConfigPermissionChange change);
    }
}
