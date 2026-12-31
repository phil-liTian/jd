using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 临时票据表-异步仓储
    /// </summary>
    public class MpOAuthTempTicketRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<MpOAuthTempTicket, string>
    {
        #region 通过Ticket和用户类型查询

        /// <summary>
        /// 通过Ticket和用户类型查询
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<MpOAuthTempTicket> GetTicket(string Ticket, UserType type = UserType.SP_MP)
        {
            var filter = Filter.And(Filter.Eq(nameof(MpOAuthTempTicket.Ticket), Ticket),
                Filter.Eq(nameof(MpOAuthTempTicket.Type), type));
            return this.GetAsync(filter);
        }

        #endregion

        #region 获取Ticket

        /// <summary>
        /// 获取Ticket
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="ProjectID">集团ID（项目ID）SP_Mall.ProjectConfig.ID</param>
        /// <param name="DevID">开发者ID</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<MpOAuthTempTicket> GetTicket(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_MP)
        {
            var filter = Filter.And(Filter.Eq(nameof(MpOAuthTempTicket.UserID), UserID),
                Filter.Eq(nameof(MpOAuthTempTicket.ProjectID), ProjectID),
                Filter.Eq(nameof(MpOAuthTempTicket.DeveloperInfoID), DevID),
                Filter.Eq(nameof(MpOAuthTempTicket.Type), type));
            return this.GetAsync(filter);
        }

        #endregion

        #region 更新Ticket过期时间

        /// <summary>
        /// 更新Ticket过期时间
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        public Task Refresh(string Ticket)
        {
            var filter = Filter.Eq(nameof(MpOAuthTempTicket.Ticket), Ticket);
            var update = Update.Set(nameof(MpOAuthTempTicket.UpdateTime), DateTime.Now);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 更新Ticket

        /// <summary>
        /// 更新Ticket
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        public Task<MpOAuthTempTicket> Rebuilding(string Ticket)
        {
            DateTime time = DateTime.Now;
            string _ticket = Mc.Util.GUDIHelper.GetBy16();
            var filter = Filter.Eq(nameof(MpOAuthTempTicket.Ticket), Ticket);
            var update = Update.Set(nameof(MpOAuthTempTicket.UpdateTime), time).Set(nameof(MpOAuthTempTicket.Ticket), _ticket);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 删除临时票据

        /// <summary>
        /// 删除临时票据
        /// </summary>
        /// <param name="Ticket"></param>
        public Task Delete(string Ticket)
        {
            var filter = Filter.Eq(nameof(MpOAuthTempTicket.Ticket), Ticket);
            return this.FindOneAndDeleteAsync(filter);
        }
        #endregion


        #region 设置过期
        /// <summary>
        /// 设置过期
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="projectID"></param>
        /// <param name="devID"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public Task SetTicketExpired(long userID, long projectID, long devID, UserType type)
        {
            var filter = Filter.And(Filter.Eq(nameof(MpOAuthTempTicket.UserID), userID),
                Filter.Eq(nameof(MpOAuthTempTicket.ProjectID), projectID),
                Filter.Eq(nameof(MpOAuthTempTicket.DeveloperInfoID), devID),
                Filter.Eq(nameof(MpOAuthTempTicket.Type), type));
            var sort = Sort.Descending(x => x.CreateTime);
            var update = Update.Set(x => x.UpdateTime, DateTime.Now.AddMinutes(-5));
            return this.FindOneAndUpdateAsync(filter: filter, update: update, sort: sort);
        }
        #endregion
    }
}
