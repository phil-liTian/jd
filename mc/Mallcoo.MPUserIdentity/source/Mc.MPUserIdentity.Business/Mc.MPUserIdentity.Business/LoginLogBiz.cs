using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 登录日志业务
    /// </summary>
    public class LoginLogBiz
    {
        #region 仓储
        /// <summary>
        /// 用户仓储
        /// </summary>
        LoginLogRepo loginLogRepo
        {
            get

            { return RepositoryContainer.Resolve<LoginLogRepo>(); }
        }
        #endregion

        #region 日志查询
        /// <summary>
        /// 查询登录日志
        /// </summary>
        /// <param name="totalCount">返回总数</param>
        /// <param name="mallId">商场id</param>
        /// <param name="userId">用户id</param>
        /// <param name="userName">用户名</param>
        /// <param name="mobile">手机号</param>
        /// <param name="identity">用户身份</param>
        /// <param name="logType">日志类型  1登录  2退出</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="currentMallList">当前登录用户管辖商场</param>
        /// <returns></returns>
        public List<LoginLog> GetPageList(out long totalCount, long mallId, long userId, string userName, string mobile, CMSUserType? identity,int? logType, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10, List<long> currentMallList = null)
        {
            return loginLogRepo.GetPageList(out totalCount, mallId, userId, userName, mobile, identity, logType, startTime, endTime, pageIndex, pageSize, currentMallList);
        }
        /// <summary>
        /// 查询个人日志
        /// </summary>
        /// <param name="totalCount">总数</param>
        /// <param name="userId">用户id</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public object GetPageList(out long totalCount, long userId, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            return loginLogRepo.GetPageList(out totalCount, userId, startTime, endTime, pageIndex, pageSize);
        }
        #endregion

        #region 记录登录日志
        /// <summary>
        /// 记录登录日志
        /// </summary>
        /// <param name="user"></param>
        /// <param name="logType">默认登录 传1代表登出</param>
        public void WriteLog(CMSUser user,int logType = 1)
        {
            var log = new LoginLog
            {
                UserId = user.ID,
                Name = user.Name,
                RealName = user.RealName,
                NickName = user.NickName,
                Mobile = user.Mobile,
                Email = user.Email,
                RoleIDList = user.RoleIDList,
                RoleName = user.RoleName,
                MallIDList = user.MallIDList,
                MallName = user.MallName,
                IdentityType = user.IdentityType,
                LoginIP = user.LastLoginIP,
                LoginTime = DateTime.Now,
                SiteType = user.SiteType,
                LogType = logType
            };
            loginLogRepo.WriteLog(log);
        }
        #endregion
    }
}