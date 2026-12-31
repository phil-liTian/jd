using Mc.MPUserIdentity.AuthEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MPUserIdentity.Repository
{
    public class TempAuthTicketRepo : BaseRepository_Mongo<TempAuthTicket,string>
    {
        /// <summary>
        /// 新增或查询临时认证
        /// </summary>
        /// <param name="authTicket">临时认证实体</param>
        /// <returns>身份信息</returns>
        public TempAuthTicket AddOrUpdateByUidAndSiteId(TempAuthTicket authTicket)
        {
            var model = base.FindOneAndUpdate((x => x.Ticket == authTicket.Ticket && x.SiteID == authTicket.SiteID),
                                   u => u.Set(x => x.Timeout, authTicket.Timeout)
                                       .Set(x => x.UpdateTime, authTicket.UpdateTime)
                                       );
            if (model == null)
            {
                base.Insert(authTicket);
            }
            return authTicket;
        }

        /// <summary>
        /// 获取身份标识，根据Uid和SiteId
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="siteId">站点ID</param>
        /// <returns>身份信息</returns>
        public TempAuthTicket Get(long uid, long siteId)
        {
            return base.Get(x => x.UID == uid && x.SiteID == siteId);
        }

        /// <summary>
        /// 获取身份标识，根据ticket和SiteId
        /// </summary>
        /// <param name="ticket">票据</param>
        /// <param name="siteId">站点</param>
        /// <returns>身份信息</returns>
        public TempAuthTicket GetByToken(string ticket, int siteId)
        {
            return base.Get(x => x.SiteID == siteId && x.Ticket == ticket);
        }
        
        /// <summary>
        /// 删除取身份标识
        /// </summary>
        /// <param name="token"></param>
        public void DelTempAuthTicket(TempAuthTicket token)
        {
            //var tokenEntity = base.Get(x => x.SiteID == token.SiteID && x.Ticket == token.Ticket);
            //if (tokenEntity != null)
            //    base.Delete(token);

            DeleteOne(x => x.SiteID == token.SiteID && x.Ticket == token.Ticket);
        }

    }
}
