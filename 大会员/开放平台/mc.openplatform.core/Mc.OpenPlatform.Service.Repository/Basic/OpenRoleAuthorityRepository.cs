using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository
{
    /// <summary>
    /// 角色权限关联表--异步仓储
    /// </summary>
    public class OpenRoleAuthorityRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<OpenRoleAuthority, long>
    {
        /// <summary>
        /// 查询角色权限关联表
        /// </summary>
        /// <param name="RoleID">角色ID</param>
        /// <param name="AuthID">权限ID</param>
        /// <returns></returns>
        public async Task<OpenRoleAuthority> GetByRoleIDAndAuthID(long RoleID, long AuthID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(OpenRoleAuthority.RoleID), RoleID),
                Filter.Eq(nameof(OpenRoleAuthority.AuthorityID), AuthID));
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 查询角色权限关联表集合
        /// </summary>
        /// <param name="RoleIDList">角色ID集合</param>
        /// <param name="AuthID">权限ID</param>
        /// <returns></returns>
        public async Task<OpenRoleAuthority> GetByRoleIDAndAuthID(List<long> RoleIDList, long AuthID)
        {
            var filter = Filter.And(
                Filter.In(nameof(OpenRoleAuthority.RoleID), RoleIDList),
                Filter.Eq(nameof(OpenRoleAuthority.AuthorityID), AuthID));
            return await this.GetAsync(filter);
        }
    }
}
