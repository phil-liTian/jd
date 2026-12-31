using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 登录认证配置仓储
    /// </summary>
    public class AuthConfigRepo : BaseRepo_SP_Mall_Mongo<AuthConfig, long>
    {
        /// <summary>
        /// 认证配置列表
        /// </summary>
        /// <param name="orgType">组织类型</param>
        /// <param name="orgID">组织ID</param>
        /// <param name="orgName">组织名称</param>
        /// <param name="isAutoLogOut">是否开启闲置登出</param>
        /// <param name="isAuth">是否开启二次验证</param>
        /// <param name="authType">二次验证类型</param>
        /// <param name="groupList">当前登录用户集团权限</param>
        /// <param name="mallList">当前登录用户商场权限</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <returns></returns>
        public Tuple<long, List<AuthConfig>> GetConfigList(int? orgType, long? orgID, string orgName, bool? isAutoLogOut, bool? isAuth, int? authType, List<long> groupList, List<long> mallList, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(x => x.Status, Status.Normal);

            #region 查询参数
            if (orgType.HasValue && orgType.Value > 0)
            {
                filter = filter & Filter.Eq(x => x.AuthOrgType, (AuthOrgType)orgType.Value);
            }
            if (orgID.HasValue && orgID.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallID == orgID.Value || x.GroupID == orgID.Value);
            }
            if (!string.IsNullOrWhiteSpace(orgName))
            {
                filter = filter & Filter.Where(x => x.MallName.Contains(orgName) || x.GroupName.Contains(orgName));
            }
            if (isAutoLogOut.HasValue)
            {
                filter = filter & Filter.Eq(x => x.IsAutoLogOut, isAutoLogOut.Value);
            }
            if (isAuth.HasValue)
            {
                filter = filter & Filter.Eq(x => x.IsAuth, isAuth.Value);
            }
            if (authType.HasValue && authType.Value > 0)
            {
                filter = filter & Filter.Eq(x => x.AuthType, (AuthType)authType.Value);
            }
            #endregion

            #region 数据权限参数
            if (groupList != null && mallList != null)
            {
                filter = filter & Filter.Where(x => groupList.Contains(x.GroupID) || mallList.Contains(x.MallID));
            }
            else if (groupList != null)
            {
                filter = filter & Filter.Where(x => groupList.Contains(x.GroupID));
            }
            else if (mallList != null)
            {
                filter = filter & Filter.Where(x => mallList.Contains(x.MallID));
            }
            #endregion

            var count = Count(filter);

            var sort = Sort.Descending(x => x.Createtime);

            var list = GetList(filter: filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

            return new Tuple<long, List<AuthConfig>>(count, list);
        }
    }
}
