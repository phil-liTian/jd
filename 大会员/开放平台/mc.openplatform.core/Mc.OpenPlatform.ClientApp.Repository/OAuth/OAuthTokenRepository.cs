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
    public class OAuthTokenRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<OAuthToken, string>
    {
        #region 查询令牌

        /// <summary>
        /// 查询令牌
        /// </summary>
        /// <param name="Token">Token</param>
        /// <returns></returns>
        public Task<OAuthToken> GetByToken(string Token)
        {
            var filter = Filter.Eq(nameof(OAuthToken.UserToken), Token);
            return this.GetAsync(filter,readPreference:ReadPreference.Primary);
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
        public Task<OAuthToken> GetToken(long UserID, long ProjectID, long DevID, UserType type = UserType.SP_Lapp)
        {
            var filter = Filter.And(Filter.Eq(nameof(OAuthToken.UserID), UserID),
                Filter.Eq(nameof(OAuthToken.ProjectID), ProjectID),
                Filter.Eq(nameof(OAuthToken.DeveloperInfoID), DevID),
                Filter.Eq(nameof(OAuthToken.Type), type));
            return this.GetAsync(filter, readPreference: ReadPreference.Primary);
        }

        #endregion

        #region 重建Token

        /// <summary>
        /// 重建Token
        /// </summary>
        /// <param name="Token">Token</param>
        /// <param name="EffectiveTime">有效时间(单位：天)</param>
        /// <returns></returns>
        public Task<OAuthToken> Rebuilding(string Token,int EffectiveTime)
        {
            DateTime time = DateTime.Now.AddDays(EffectiveTime);
            string _token = Mc.Util.GUDIHelper.GetBy16();
            var filter = Filter.Eq(nameof(OAuthToken.UserToken), Token);
            var update = Update.Set(nameof(OAuthToken.EndTime), time).Set(nameof(OAuthToken.UserToken), _token);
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
        public Task<OAuthToken> Refresh(string Token, int EffectiveTime)
        {
            DateTime time = DateTime.Now.AddDays(EffectiveTime);
            string _token = Mc.Util.GUDIHelper.GetBy16();
            var filter = Filter.Eq(nameof(OAuthToken.UserToken), Token);
            var update = Update.Set(nameof(OAuthToken.EndTime), time);
            return this.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion
    }
}
