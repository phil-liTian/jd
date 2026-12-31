using Mc.MPUserIdentity.AuthEntity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 票据
    /// </summary>
    public class TempAuthTicketBiz
    {
        TempAuthTicketRepo tempAuthTicketRep
        {
            get { return RepositoryContainer.Resolve<TempAuthTicketRepo>(); }
        }

        AuthTokenRepo authTicketRep
        {
            get { return RepositoryContainer.Resolve<AuthTokenRepo>(); }
        }
        

        /// <summary>
        /// 添加或新增身份标识，根据Uid和SiteId
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="siteId">站点ID</param>
        /// <param name="timeout">过期时间</param>
        public TempAuthTicket AddOrUpdateByUidAndSiteId(long uid, int siteId = 1, int timeout = 600)
        {
            TempAuthTicket token = new TempAuthTicket();
            token.UID = uid;
            token.SiteID = siteId;
            token.Ticket = Helper.Common.GetToken();
            token.Timeout = timeout;

            tempAuthTicketRep.AddOrUpdateByUidAndSiteId(token);

            return token;
        }

        /// <summary>
        /// 获取身份标识，根据Uid和SiteId
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public TempAuthTicket Get(long uid, long siteId)
        {
            return tempAuthTicketRep.Get(uid, siteId);
        }

        /// <summary>
        /// 获取身份标识，根据Uid和SiteId
        /// </summary>
        /// <param name="token"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public TempAuthTicket GetByToken(string token, int siteId)
        {
            return tempAuthTicketRep.GetByToken(token, siteId);
        }

        /// <summary>
        /// 清除
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public void ClearAuthToken(long uid, int siteId)
        {
             authTicketRep.ClearAuthToken(uid, siteId);
        }

    }
}
