using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.MPUserIdentity.ContractModel;

namespace Mc.ClientUser.MP.WebSite.Util
{
    public interface IDevConfigIdentityProvider
    {
        DevConfigUser GetCurrentUser();
        bool HasMpPermission();
        DevConfigUser FindByAccount(string account);
        DevConfigUser FindByID(long userId);
    }

    public class DevConfigIdentityProvider : IDevConfigIdentityProvider
    {
        public DevConfigUser GetCurrentUser() => CheckLoginUtil.IsLogin() ? Convert(CheckLoginUtil.GetLoginUser()) : null;
        public bool HasMpPermission() => CheckLoginUtil.IsHasPermission(PermissionList.DevConfig)
            || CheckLoginUtil.IsHasPermission(PermissionList.AliPayMemberCardConfig);
        public DevConfigUser FindByAccount(string account) => Convert(CheckLoginUtil.GetUserByName(account));
        public DevConfigUser FindByID(long userId) => Convert(CheckLoginUtil.GetUserByID(userId));
        private static DevConfigUser Convert(CMSUserSModel user) => user == null ? null
            : new DevConfigUser { ID = user.ID, Account = user.Name };
    }
}
