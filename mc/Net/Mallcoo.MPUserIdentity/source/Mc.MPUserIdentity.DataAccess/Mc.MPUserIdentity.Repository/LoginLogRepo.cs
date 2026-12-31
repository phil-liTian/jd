using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 登录日志仓储
    /// </summary>
    public class LoginLogRepo : BaseRepository_Mongo<LoginLog, long>
    {
        #region 分页查询
        /// <summary>
        /// 查询登录日志
        /// </summary>
        /// <param name="totalCount">总数</param>
        /// <param name="mallId">商场名</param>
        /// <param name="userId">用户id</param>
        /// <param name="userName">用户名</param>
        /// <param name="mobile">用户手机号</param>
        /// <param name="identity">用户身份类型</param>
        /// <param name="logType">日志类型  1登录  2退出</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns></returns>
        public List<LoginLog> GetPageList(out long totalCount, long mallId, long userId, string userName, string mobile, CMSUserType? identity, int? logType, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10, List<long> currentMallList = null)
        {
            var filter = Filter.Empty;

            CMSUserType[] mallUsers = new CMSUserType[] { CMSUserType.MallUser, CMSUserType.ShopUser };

            #region 组装查询条件
            //当前用户如果有商场限制只查商场级别的用户
            if (currentMallList != null && currentMallList.Count > 0)
            {
                filter = filter & Filter.Where(x => x.MallIDList != null && x.MallIDList.Count == 1 && currentMallList.Contains(x.MallIDList[0]));
                filter = filter & Filter.Where(x => mallUsers.Contains(x.IdentityType));
            }
            //选择了商场就只查商场级别的用户
            if (mallId > 0)
            {
                filter = filter & Filter.Where(x => x.MallIDList.Contains(mallId));
                filter = filter & Filter.Where(x => mallUsers.Contains(x.IdentityType));
            }
            if (userId > 0)
            {
                filter = filter & Filter.Eq(x => x.UserId, userId);
            }
            if (!string.IsNullOrWhiteSpace(userName))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(userName) || x.NickName.Contains(userName) || x.RealName.Contains(userName));
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter = filter & Filter.Eq(x => x.Mobile, mobile);
            }
            if (identity.HasValue)
            {
                filter = filter & Filter.Eq(x => x.IdentityType, identity.Value);
            }
            if (logType.HasValue)
            {
                filter = filter & Filter.Eq(x => x.LogType, logType.Value);
            }
            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(x => x.LoginTime, startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lte(x => x.LoginTime, endTime.Value);
            }
            #endregion
            var sort = Sort.Descending(x => x.ID);
            return GetPageList(out totalCount, filter: filter, pageIndex: pageIndex, pageSize: pageSize, sort: sort);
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
            var filter = Filter.Eq(x => x.UserId, userId);
            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(x => x.LoginTime, startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lte(x => x.LoginTime, endTime.Value);
            }
            var sort = Sort.Descending(x => x.ID);
            return GetPageList(out totalCount, filter: filter, pageIndex: pageIndex, pageSize: pageSize, sort: sort);
        }
        #endregion

        #region 新增
        /// <summary>
        /// 插入一笔日志
        /// </summary>
        /// <param name="log">日志实体</param>
        public void WriteLog(LoginLog log)
        {
            Insert(log);
        }
        #endregion
    }
}