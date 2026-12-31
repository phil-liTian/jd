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
    public class OAuthTempTicketRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<OAuthTempTicket, string>
    {
        #region 通过Ticket和用户类型查询

        /// <summary>
        /// 通过Ticket和用户类型查询
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<OAuthTempTicket> GetTicket(string Ticket, UserType type = UserType.SP_Lapp)
        {
            var filter = Filter.And(Filter.Eq(nameof(OAuthTempTicket.Ticket), Ticket),
                Filter.Eq(nameof(OAuthTempTicket.Type), type));
            return this.GetAsync(filter,readPreference: ReadPreference.Primary);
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
        public Task<OAuthTempTicket> GetTicket(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_Lapp)
        {
            var filter = Filter.And(Filter.Eq(nameof(OAuthTempTicket.UserID), UserID),
                Filter.Eq(nameof(OAuthTempTicket.ProjectID), ProjectID),
                Filter.Eq(nameof(OAuthTempTicket.DeveloperInfoID), DevID),
                Filter.Eq(nameof(OAuthTempTicket.Type), type));
            return this.GetAsync(filter, readPreference: ReadPreference.Primary);
        } 

        #endregion

        #region 更新Ticket过期时间

        /// <summary>
        /// 更新Ticket过期时间
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        public Task Refresh(string Ticket)
        {
            var filter = Filter.Eq(nameof(OAuthTempTicket.Ticket), Ticket);
            var update = Update.Set(nameof(OAuthTempTicket.UpdateTime), DateTime.Now);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 更新Ticket

        /// <summary>
        /// 更新Ticket
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        public Task<OAuthTempTicket> Rebuilding(string Ticket)
        {
            DateTime time = DateTime.Now;
            string _ticket = Mc.Util.GUDIHelper.GetBy16();
            var filter = Filter.Eq(nameof(OAuthTempTicket.Ticket), Ticket);
            var update = Update.Set(nameof(OAuthTempTicket.UpdateTime), time).Set(nameof(OAuthTempTicket.Ticket), _ticket);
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
            var filter = Filter.Eq(nameof(OAuthTempTicket.Ticket), Ticket);
            return this.FindOneAndDeleteAsync(filter);
        } 

        #endregion
    }
}
