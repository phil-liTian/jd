using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System.Collections.Generic;

namespace Mc.MPUserIdentity.AuthService
{
    /// <summary>
    /// 权限
    /// </summary>
    public class PermissionService
    {
        #region 仓储
        /// <summary>
        /// 权限点
        /// </summary>
        PermissionRepo permissionRep
        {
            get { return RepositoryContainer.Resolve<PermissionRepo>(); }
        }
        #endregion

        #region 查询权限点
        public List<Permission> GetListByIds(List<long> ids)
        {
            return permissionRep.GetListByIds(ids);
        }
        #endregion

    }
}
