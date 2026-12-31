using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService
{
    /// <summary>
    /// 登录配置信息
    /// </summary>
    public class AuthConfigService
    {
        #region 仓储
        /// <summary>
        /// 登录设置配置仓储
        /// </summary>
        AuthConfigRepo _repo = new AuthConfigRepo();

        /// <summary>
        /// 用户信息
        /// </summary>
        MPUserRepo mpUserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }
        #endregion

        #region 根据条件查询配置信息
        /// <summary>
        /// 通过商场或集团查询单个
        /// </summary>
        /// <param name="configID">配置id</param>
        /// <param name="mallID">商场id</param>
        /// <param name="groupID">集团id</param>
        /// <param name="authOrgType">组织类型</param>
        /// <param name="excludeId">排除的配置id</param>
        /// <returns></returns>
        private AuthConfig GetByMallGroup(long configID = 0, long mallID = 0, long groupID = 0, AuthOrgType authOrgType = 0, long excludeId = 0)
        {
            var filter = AuthConfigRepo.Filter.Where(x => x.Status != Enum.Status.Deleted);
            if (configID > 0)
            {
                filter = filter & AuthConfigRepo.Filter.Eq(x => x.ID, configID);
            }
            if (mallID > 0)
            {
                filter = filter & AuthConfigRepo.Filter.Eq(x => x.MallID, mallID);
            }
            if (groupID > 0)
            {
                filter = filter & AuthConfigRepo.Filter.Eq(x => x.GroupID, groupID);
            }
            if (authOrgType > 0)
            {
                filter = filter & AuthConfigRepo.Filter.Eq(x => x.AuthOrgType, authOrgType);
            }
            if (excludeId > 0)
            {
                filter = filter & AuthConfigRepo.Filter.Ne(x => x.ID, excludeId);
            }
            return _repo.Get(filter);
        }

        #endregion

        #region 判断用户是否通过强制修改密码判断 true:通过；false:不通过
        /// <summary>
        /// 判断用户是否通过强制修改密码判断 true:通过；false:不通过
        /// </summary>
        /// <param name="updateDays">密码已修改天数</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="authOrgType">用户类型</param>
        /// <param name="userName">登录用户名</param>
        /// <returns></returns>
        public bool DeclareIsPassForceModifyPassword(int updateDays, long mallID = 0, long groupID = 0, AuthOrgType authOrgType = 0, string userName = null)
        {
            var authConfigModel = GetByMallGroup(mallID: mallID, groupID: groupID, authOrgType: authOrgType);
            //如果找不到记录或者 强制修改密码未开启 直接返回通过
            if (authConfigModel == null || !authConfigModel.IsForceModifyPassword)
                return true;
            if (!IsAuthConfigApplicableToUser(authConfigModel, userName))
                return true;
            if(updateDays<0 || authConfigModel.ModifyValidDays.Value<= updateDays)
            {
                return false;
            }

            return true;

        }

        private static bool IsAuthConfigApplicableToUser(AuthConfig authConfig, string userName)
        {
            if (authConfig == null)
                return false;
            if (authConfig.HasAppointUser != 1)
                return true;
            return IsUserInAppointList(authConfig.AppointUserName, userName);
        }

        private static bool IsUserInAppointList(string appointUserName, string userName)
        {
            if (string.IsNullOrWhiteSpace(appointUserName) || string.IsNullOrWhiteSpace(userName))
                return false;
            return appointUserName.Split(';')
                .Select(n => n.Trim())
                .Where(n => n.Length > 0)
                .Any(n => n.Equals(userName, StringComparison.Ordinal));
        }
        #endregion

    }
}
