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
    /// 令牌表-异步仓储
    /// </summary>
    public class MpOAuthTokenRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<MpOAuthToken, string>
    {
        #region 查询令牌

        /// <summary>
        /// 查询令牌
        /// </summary>
        /// <param name="Token">Token</param>
        /// <returns></returns>
        public Task<MpOAuthToken> GetByToken(string Token)
        {
            var filter = Filter.Eq(nameof(MpOAuthToken.UserToken), Token);
            return this.GetAsync(filter);
        }

        #endregion

        #region 查询令牌

        /// <summary>
        /// 查询令牌
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="ProjectID">集团ID（项目ID）SP_Mall.ProjectConfig.ID</param>
        /// <param name="DevID">开发者ID</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<MpOAuthToken> GetToken(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_MP)
        {
            var filter = Filter.And(Filter.Eq(nameof(MpOAuthToken.UserID), UserID),
                Filter.Eq(nameof(MpOAuthToken.ProjectID), ProjectID),
                Filter.Eq(nameof(MpOAuthToken.DeveloperInfoID), DevID),
                Filter.Eq(nameof(MpOAuthToken.Type), type));
            return this.GetAsync(filter);
        }

        #endregion

        #region 重建Token

        /// <summary>
        /// 重建Token
        /// </summary>
        /// <param name="Token">Token</param>
        /// <param name="EffectiveTime">有效时间(单位：天)</param>
        /// <returns></returns>
        public Task<MpOAuthToken> Rebuilding(string Token, int EffectiveTime)
        {
            DateTime time = DateTime.Now.AddDays(EffectiveTime);
            string _token = Mc.Util.GUDIHelper.GetBy16();
            var filter = Filter.Eq(nameof(MpOAuthToken.UserToken), Token);
            var update = Update.Set(nameof(MpOAuthToken.EndTime), time).Set(nameof(MpOAuthToken.UserToken), _token);
            return this.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion

        #region 刷新Token

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <param name="Token">Token</param>
        /// <param name="EffectiveTime">有效时间(单位：天)</param>
        /// <returns></returns>
        public Task<MpOAuthToken> Refresh(string Token, int EffectiveTime)
        {
            DateTime time = DateTime.Now.AddDays(EffectiveTime);
            string _token = Mc.Util.GUDIHelper.GetBy16();
            var filter = Filter.Eq(nameof(MpOAuthToken.UserToken), Token);
            var update = Update.Set(nameof(MpOAuthToken.EndTime), time);
            return this.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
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
        public Task SetTokenExpired(long userID, long projectID, long devID, UserType type)
        {
            var filter = Filter.And(Filter.Eq(nameof(MpOAuthToken.UserID), userID),
                Filter.Eq(nameof(MpOAuthToken.ProjectID), projectID),
                Filter.Eq(nameof(MpOAuthToken.DeveloperInfoID), devID),
                Filter.Eq(nameof(MpOAuthToken.Type), type));
            var sort = Sort.Descending(x => x.CreateTime);
            var update = Update.Set(x => x.EndTime, DateTime.Now);
            return this.FindOneAndUpdateAsync(filter, update, sort: sort);
        }
        #endregion
    }
}
