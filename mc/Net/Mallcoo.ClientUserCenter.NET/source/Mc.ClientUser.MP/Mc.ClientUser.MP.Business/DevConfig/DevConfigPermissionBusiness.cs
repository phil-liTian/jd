using Mc.ClientUser.Entity.DevConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.DevConfig
{
    public class DevConfigPermissionBusiness
    {
        public const string AliPayCardUpgrade = "AliPayCardUpgrade";
        public const string MemberReimplementation = "MemberReimplementation";
        public const int PageSize = 20;
        private readonly IDevConfigAccountStore store;
        private readonly Func<string> administrators;

        public DevConfigPermissionBusiness(IDevConfigAccountStore store, Func<string> administrators)
        {
            this.store = store;
            this.administrators = administrators;
        }

        public List<string> GetAdministrators() => (administrators() ?? "")
            .Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

        public bool IsAdministrator(DevConfigUser user) => IsValidUser(user)
            && GetAdministrators().Contains(user.Account.Trim(), StringComparer.OrdinalIgnoreCase);

        public async Task<DevConfigAccess> GetAccessAsync(DevConfigUser user, bool hasMpPermission)
        {
            if (!IsValidUser(user) || !hasMpPermission) return new DevConfigAccess();
            if (IsAdministrator(user)) return new DevConfigAccess
            {
                IsAdministrator = true, Tools = new List<string> { AliPayCardUpgrade, MemberReimplementation }
            };
            var account = await store.GetAsync(user.ID);
            return new DevConfigAccess
            {
                Tools = account?.Enabled == true
                    ? (account.Tools ?? new List<string>()).Where(IsKnownTool).Distinct().ToList()
                    : new List<string>()
            };
        }

        public async Task<string> AddAsync(DevConfigUser actor, DevConfigUser target, string[] tools)
        {
            if (!IsAdministrator(actor)) return "只有配置管理员可以管理账号授权";
            if (!IsValidUser(target)) return "MP 账号不存在，请检查账号后重试";
            if (IsAdministrator(target) || target.ID == actor.ID) return "配置管理员由配置文件维护，不能在页面添加或修改";
            if (!TryNormalizeTools(tools, out var normalized)) return "请选择有效的研发工具权限";
            var now = DateTime.Now;
            var change = CreateChange("添加账号", actor, now, null, normalized, true);
            var account = new DevConfigAccount
            {
                ID = target.ID, Account = target.Account.Trim(), AccountKey = target.Account.Trim().ToLowerInvariant(),
                Tools = normalized, Enabled = true, Revision = 1, CreatedByID = actor.ID,
                CreatedBy = actor.Account.Trim(), CreateTime = now, UpdateTime = now,
                Changes = new List<DevConfigPermissionChange> { change }
            };
            return await store.TryInsertAsync(account) ? null : "该账号授权已存在，请通过修改权限调整";
        }

        public async Task<string> UpdateAsync(DevConfigUser actor, long userId, long revision, string[] tools, bool enabled)
        {
            if (!IsAdministrator(actor)) return "只有配置管理员可以管理账号授权";
            if (userId <= 0 || revision <= 0) return "账号或版本参数不正确";
            if (!TryNormalizeTools(tools, out var normalized)) return "请选择有效的研发工具权限";
            var account = await store.GetAsync(userId);
            if (account == null) return "账号授权不存在，请刷新列表";
            if (IsAdministrator(new DevConfigUser { ID = account.ID, Account = account.Account }) || actor.ID == userId)
                return "配置管理员由配置文件维护，不能在页面添加或修改";
            if (account.Revision != revision) return "授权已被其他管理员修改，请刷新后重试";
            var action = account.Enabled != enabled ? (enabled ? "启用授权" : "停用授权") : "修改权限";
            var change = CreateChange(action, actor, DateTime.Now, account, normalized, enabled);
            return await store.TryUpdateAsync(userId, revision, normalized, enabled, change)
                ? null : "授权已被其他管理员修改，请刷新后重试";
        }

        public async Task<DevConfigAccountPage> QueryAsync(string keyword, bool? enabled, int pageIndex)
        {
            pageIndex = Math.Max(1, pageIndex);
            var rows = await store.QueryAsync(keyword?.Trim(), enabled,
                GetAdministrators().Select(x => x.ToLowerInvariant()).ToList(), pageIndex, PageSize);
            return new DevConfigAccountPage
            {
                Items = rows.Take(PageSize).ToList(), PageIndex = pageIndex, HasNextPage = rows.Count > PageSize
            };
        }

        public Task<DevConfigAccount> GetAsync(long userId) => store.GetAsync(userId);

        private static bool IsValidUser(DevConfigUser user) => user?.ID > 0 && !string.IsNullOrWhiteSpace(user.Account);
        private static bool IsKnownTool(string tool) => tool == AliPayCardUpgrade || tool == MemberReimplementation;

        private static bool TryNormalizeTools(string[] tools, out List<string> normalized)
        {
            normalized = (tools ?? Array.Empty<string>()).Select(x => x?.Trim()).Distinct().ToList();
            return normalized.Count > 0 && normalized.All(IsKnownTool);
        }

        private static DevConfigPermissionChange CreateChange(string action, DevConfigUser actor, DateTime time,
            DevConfigAccount before, List<string> afterTools, bool afterEnabled) => new DevConfigPermissionChange
        {
            Action = action, OperatorID = actor.ID, Operator = actor.Account.Trim(), Time = time,
            BeforeTools = before?.Tools?.ToList() ?? new List<string>(), AfterTools = afterTools.ToList(),
            BeforeEnabled = before?.Enabled ?? false, AfterEnabled = afterEnabled
        };
    }
}
