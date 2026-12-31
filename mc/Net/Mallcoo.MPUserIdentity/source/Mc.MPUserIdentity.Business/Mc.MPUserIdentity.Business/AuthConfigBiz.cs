using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 登录认证配置服务
    /// </summary>
    public class AuthConfigBiz
    {
        AuthConfigRepo _repo = new AuthConfigRepo();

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
            return _repo.GetConfigList(orgType, orgID, orgName, isAutoLogOut, isAuth, authType, groupList, mallList, pageIndex, pageSize);
        }
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AuthConfig GetConfigByID(long id)
        {
            return _repo.Get(id);
        }
        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="id"></param>
        /// <param name="config"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public Tuple<int, string> Save(long id, AuthConfig config, long userID, string userName)
        {
            #region 验参
            if (config.AuthOrgType == Enum.AuthOrgType.Group && config.GroupID <= 0)
            {
                return new Tuple<int, string>(0, "请选择所属集团");
            }
            if ((config.AuthOrgType == Enum.AuthOrgType.Mall || config.AuthOrgType == Enum.AuthOrgType.Shop) && config.MallID <= 0)
            {
                return new Tuple<int, string>(0, "请选择所属商场");
            }
            if (config.IsAutoLogOut && (!config.AutoLogOutMinute.HasValue || config.AutoLogOutMinute == 0))
            {
                return new Tuple<int, string>(0, "请设置闲置时长");
            }
            #endregion

            if (id > 0)
            {
                #region 更新
                var update = AuthConfigRepo.Update
                .Set(x => x.AuthOrgType, config.AuthOrgType)
                .Set(x => x.MallID, config.MallID)
                .Set(x => x.MallName, config.MallName)
                .Set(x => x.GroupID, config.GroupID)
                .Set(x => x.GroupName, config.GroupName)
                .Set(x => x.IsAuth, config.IsAuth)
                .Set(x => x.AuthType, config.AuthType)
                .Set(x => x.HasAppointUser, config.HasAppointUser)
                .Set(x => x.AppointUserName, config.AppointUserName)
                .Set(x => x.IsAutoLogOut, config.IsAutoLogOut)
                .Set(x => x.AutoLogOutMinute, config.AutoLogOutMinute)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Updator, userName)
                .Set(x=>x.IsForceModifyPassword,config.IsForceModifyPassword)
                .Set(x=>x.ModifyValidDays,config.ModifyValidDays)
                .Set(x => x.UpdatorID, userID);
                _repo.UpdateOne(x => x.ID == id, update);
                #endregion
            }
            else
            {
                #region 新增
                config.UpdateTime = config.Createtime = DateTime.Now;
                config.Updator = config.Creator = userName;
                config.UpdatorID = config.CreatorID = userID;
                config.Status = Enum.Status.Normal;
                _repo.Insert(config);
                #endregion
            }
            return new Tuple<int, string>(1, string.Empty);
        }
        /// <summary>
        /// 通过商场或集团查询单个
        /// </summary>
        /// <param name="configID">配置id</param>
        /// <param name="mallID">商场id</param>
        /// <param name="groupID">集团id</param>
        /// <param name="authOrgType">组织类型</param>
        /// <param name="excludeId">排除的配置id</param>
        /// <returns></returns>
        public AuthConfig GetByMallGroup(long configID = 0, long mallID = 0, long groupID = 0, AuthOrgType authOrgType = 0, long excludeId = 0)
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
    }
}
