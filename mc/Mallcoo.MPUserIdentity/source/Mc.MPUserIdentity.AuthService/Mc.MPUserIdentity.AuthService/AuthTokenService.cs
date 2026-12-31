using Mc.MPUserIdentity.AuthEntity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService
{
    public class AuthTokenService
    {
        /// <summary>
        /// 认证令牌
        /// </summary>
        AuthTokenRepo authtokenRep
        {
            get { return RepositoryContainer.Resolve<AuthTokenRepo>(); }
        }
        /// <summary>
        /// 临时认证
        /// </summary>
        TempAuthTicketRepo tempTicketRep
        {
            get { return RepositoryContainer.Resolve<TempAuthTicketRepo>(); }
        }

        /// <summary>
        /// 获取身份标识，根据Uid和SiteId
        /// </summary>
        /// <param name="token"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public AuthToken GetByTicket(string ticket, int siteid = 1)
        {
            AuthToken authToken = null;
            var identity = tempTicketRep.GetByToken(ticket, siteid);
            if (identity != null && identity.UpdateTime.ToLocalTime().AddSeconds(identity.Timeout) > DateTime.Now)
            {
                tempTicketRep.DelTempAuthTicket(identity);
                long uid = identity.UID;
                authToken = authtokenRep.GetOrUpdateByUidAndSiteId(uid, siteid);
            }

            return authToken;
        }

        /// <summary>
        /// 获取用户Token
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public string GetUserToken(long uid, int siteID)
        {
            var model = authtokenRep.GetOrUpdateByUidAndSiteId(uid, siteID);
            if (model != null)
                return model.Token;
            else
                return "";
        }

        /// <summary>
        /// 获取有效用户Token
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public string GetUserEffectiveToken(long uid)
        {
            var model = authtokenRep.Get(x => x.UID == uid);
            if (model == null)
                return string.Empty;
            else if (model.UpdateTime.AddSeconds(model.Timeout) <= DateTime.Now)
                return string.Empty;
            else
                return model.Token;
        }

        /// <summary>
        /// 根据token查询用户ID
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public long GetUserIDByToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                return 0;
            else
            {
                var authToken = authtokenRep.GetAuthTokenByToken(token);
                if (authToken == null || authToken.UpdateTime == null || authToken.UpdateTime.AddSeconds(authToken.Timeout) < DateTime.Now)
                    return 0;
                else
                    return authToken.UID;
            }
        }

        /// <summary>
        /// 清除Token
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteId"></param>
        public bool ClearAuthToken(string token, long uid = 0, int site = 1)
        {
            if (string.IsNullOrEmpty(token) && uid <= 0)
            {
                return false;
            }
            else
            {
                if (uid > 0)
                {
                    authtokenRep.ClearAuthToken(uid, site);
                    return true;
                }
                else
                {
                    var autoToken = authtokenRep.GetByToken(token, site);
                    if (autoToken != null && autoToken.UID > 0)
                    {
                        authtokenRep.ClearAuthToken(autoToken.UID, site);
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
