using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.OpenPlatform.ClientApp.Service
{
    /// <summary>
    /// 后端授权登录服务
    /// </summary>
    public class MpOAuthService
    {
        #region 初始化

        /// <summary>
        /// 开放平台关联用户信息-异步仓储
        /// </summary>
        private static MpOpenUserRepositoryAsync mpouRepAsync
        {
            get { return RepositoryContainer.Resolve<MpOpenUserRepositoryAsync>(); }
        }

        /// <summary>
        /// 令牌表-异步仓储
        /// </summary>
        private static MpOAuthTokenRepositoryAsync mpoatRepAsync
        {
            get { return RepositoryContainer.Resolve<MpOAuthTokenRepositoryAsync>(); }
        }

        /// <summary>
        /// Ticket表-异步仓储
        /// </summary>
        private static MpOAuthTempTicketRepositoryAsync mpoattRepAsync
        {
            get { return RepositoryContainer.Resolve<MpOAuthTempTicketRepositoryAsync>(); }
        }

        #endregion

        #region 查询用户信息

        #region 通过【OpenId】查询用户信息

        /// <summary>
        /// 查询用户信息  单日80000
        /// </summary>
        /// <param name="OpenUserID">OpenId</param>
        /// <returns></returns>
        public Task<MpOpenUser> GetOpenUserByOpenUserID(string OpenUserID)
        {
            return mpouRepAsync.GetByOpenUserID(OpenUserID);
        }

        #endregion

        #region 通过【UserID + ProjectID + DevID + UserType】查询用户信息

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="ProjectID">集团ID（项目ID）SP_Mall.ProjectConfig.ID</param>
        /// <param name="DevID">开发者ID</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<MpOpenUser> GetOpenUser(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_MP)
        {
            return mpouRepAsync.GetUser(UserID, ProjectID, DevID, type);
        }

        #endregion

        #endregion

        #region 新增用户

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<MpOpenUser> AddOpenUser(MpOpenUser entity)
        {
            entity.ID = entity.UserID.ToString() + ((int)entity.Type).ToString() + entity.ProjectID.ToString() + entity.DeveloperInfoID.ToString() + entity.ThirdPartySysTypeID;
            entity.CreateTime = DateTime.Now;
            return mpouRepAsync.Add(entity);
        }

        #endregion

        #region 查询Token

        #region 通过【Token】查询Token

        /// <summary>
        /// 查询Token
        /// </summary>
        /// <param name="Token">Token</param>
        /// <returns></returns>
        public Task<MpOAuthToken> GetOAuthTokenByToken(string Token)
        {
            return mpoatRepAsync.GetByToken(Token);
        }

        #endregion

        #region 通过【UserID + ProjectID + DevID + UserType】查询Token

        /// <summary>
        /// 查询token
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="APPID">应用ID</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<MpOAuthToken> GetOAuthToken(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_MP)
        {
            return mpoatRepAsync.GetToken(UserID, ProjectID, DevID, type);
        }

        #endregion

        #endregion

        #region 新增Token

        /// <summary>
        /// 新增Token
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task AddOAuthToken(MpOAuthToken entity)
        {
            entity.ID = entity.UserToken + entity.UserID.ToString();
            return mpoatRepAsync.InsertAsync(entity);
        }

        #endregion

        #region 重建Token

        /// <summary>
        /// 重建Token
        /// </summary>
        /// <param name="Token">Token</param>
        /// <param name="EffectiveTime">有效时间(单位：天)</param>
        /// <returns></returns>
        public Task<MpOAuthToken> RebuildingToken(string Token, int EffectiveTime)
        {
            return mpoatRepAsync.Rebuilding(Token, EffectiveTime);
        }

        #endregion

        #region 刷新Token

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <param name="Token">Token</param>
        /// <param name="EffectiveTime">有效时间(单位：天)</param>
        /// <returns></returns>
        public Task<MpOAuthToken> RefreshToken(string Token, int EffectiveTime)
        {
            return mpoatRepAsync.Refresh(Token, EffectiveTime);
        }

        #endregion

        #region 查询Ticket

        #region 通过【Ticket + UserType】查询Ticket

        /// <summary>
        /// 查询Ticket
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<MpOAuthTempTicket> GetOAuthTempTicket(string Ticket, UserType type = UserType.SP_MP)
        {
            return mpoattRepAsync.GetTicket(Ticket, type);
        }

        #endregion

        #region 通过【UserID + ProjectID + DevID + UserType】查询Ticket

        /// <summary>
        /// 查询Ticket
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="ProjectID">集团ID（项目ID）SP_Mall.ProjectConfig.ID</param>
        /// <param name="DevID">开发者ID</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<MpOAuthTempTicket> GetOAuthTempTicket(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_MP)
        {
            return mpoattRepAsync.GetTicket(UserID, ProjectID, DevID, type);
        }

        #endregion

        #endregion

        #region 新增Ticket

        /// <summary>
        /// 新增Ticket
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task AddOAuthTempTicket(MpOAuthTempTicket entity)
        {
            entity.UpdateTime = entity.CreateTime;
            entity.ID = entity.Ticket + entity.UserID.ToString();
            return mpoattRepAsync.InsertAsync(entity);
        }

        #endregion

        #region 更新Ticket过期时间

        /// <summary>
        /// 更新Ticket过期时间
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        public Task RefreshTicket(string Ticket)
        {
            return mpoattRepAsync.Refresh(Ticket);
        }

        #endregion

        #region 更新Ticket

        /// <summary>
        /// 更新Ticket
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="tt">Ticket表</param>
        public Task<MpOAuthTempTicket> RebuildingTicket(string Ticket)
        {
            return mpoattRepAsync.Rebuilding(Ticket);
        }

        #endregion

        #region 删除Ticket

        /// <summary>
        /// 删除Ticket
        /// </summary>
        /// <param name="Ticket"></param>
        public Task DeleteTicket(string Ticket)
        {
            return mpoattRepAsync.Delete(Ticket);
        }

        public async Task ClearTokenAndTicket(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_MP)
        {
            await mpoatRepAsync.SetTokenExpired(UserID, ProjectID, DevID, type);
            await mpoattRepAsync.SetTicketExpired(UserID, ProjectID, DevID, type);
        }

        #endregion
    }
}
