using Mc.MPUserIdentity.AuthEntity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    public class AuthTokenBiz
    {
        AuthTokenRepo authTokenRepo
        {
            get { return RepositoryContainer.Resolve<AuthTokenRepo>(); }
        }


        /// <summary>
        /// 添加或新增身份标识，根据Uid和SiteId
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="siteId">站点ID</param>
        /// <param name="timeout">过期时间</param>
        public AuthToken GetOrUpdateByUidAndSiteId(long uid, int siteId = 1)
        {
            var authToken = authTokenRepo.GetOrUpdateByUidAndSiteId(uid, siteId);

            return authToken;
        }
        /// <summary>
        /// 清除Token
        /// </summary>
        /// <param name="token"></param>
        /// <param name="uid"></param>
        /// <param name="siteId"></param>
        public bool ClearAuthToken(string token, long uid = 0, int siteId = 1)
        {
            if (string.IsNullOrEmpty(token) && uid <= 0)
            {
                return false;
            }
            else
            {
                if (uid > 0)
                {
                    authTokenRepo.ClearAuthToken(uid, siteId);
                    return true;
                }
                else
                {
                    var autoToken = authTokenRepo.GetByToken(token, siteId);
                    if (autoToken != null && autoToken.UID > 0)
                    {
                        authTokenRepo.ClearAuthToken(autoToken.UID, siteId);
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
