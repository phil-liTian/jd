using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System.Collections.Generic;

namespace Mc.MPUserIdentity.AuthService
{
    /// <summary>
    /// 角色
    /// </summary>
    public class RoleService
    {
        #region 仓储
        /// <summary>
        /// 权限点
        /// </summary>
        RoleRepo roleRepo
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }
        #endregion

        #region 查询
        /// <summary>
        /// 查询用户角色列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<Role> GetListByIds(List<long> ids)
        {
            return roleRepo.GetListByIds(ids);
        }
        #endregion

    }
}
