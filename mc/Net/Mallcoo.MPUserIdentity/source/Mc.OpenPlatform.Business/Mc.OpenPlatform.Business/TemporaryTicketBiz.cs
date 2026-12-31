using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business.OAuth
{
    /// <summary>
    /// 临时票据表
    /// </summary>
    public class TemporaryTicketBiz
    {
        /// <summary>
        /// 临时票据表仓储
        /// </summary>
        private TemporaryTicketRepo entityRep { get { return RepositoryContainer.Resolve<TemporaryTicketRepo>(); } }

        /// <summary>
        /// 通过Ticket和站点ID查询
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="SiteID">站点ID(1:CMS后台，2:Lapp前端)</param>
        /// <returns></returns>
        public OAuthTempTicket GetTicket(string Ticket,int siteID = 1)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            //queryList.Add(Query.EQ(nameof(TemporaryTicket.Ticket), Ticket));
            //queryList.Add(Query.EQ(nameof(TemporaryTicket.SiteID), siteID));
            queryList.Add(Query.EQ("Ticket", Ticket));
            queryList.Add(Query.EQ("SiteID", siteID));
            return entityRep.Get(Query.And(queryList.ToArray()));
        }

        /// <summary>
        /// 通过用户ID和应用ID查询
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="WAID">应用ID</param>
        /// <param name="SiteID">站点ID(1:CMS后台，2:Lapp前端)</param>
        /// <returns></returns>
        public OAuthTempTicket GetTicket(long UserID, long WAID,int SiteID = 1)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            //queryList.Add(Query.EQ(nameof(TemporaryTicket.UserID), UserID));
            //queryList.Add(Query.EQ(nameof(TemporaryTicket.WAID), WAID));
            //queryList.Add(Query.EQ(nameof(TemporaryTicket.SiteID), SiteID));
            queryList.Add(Query.EQ("UserID", UserID));
            queryList.Add(Query.EQ("WAID", WAID));
            queryList.Add(Query.EQ("SiteID", SiteID));
            return entityRep.Get(Query.And(queryList.ToArray()));
        }

        /// <summary>
        /// 新增临时票据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public OAuthTempTicket Add(OAuthTempTicket entity)
        {
            return entityRep.Insert(entity);
        }

        /// <summary>
        /// 通过Ticket更新【更新时间】
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        public void Refresh(string Ticket)
        {
            entityRep.Update(Query<OAuthTempTicket>.Where(p => p.Ticket == Ticket), Update<OAuthTempTicket>.Set(p => p.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 重建Ticket
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="tt">临时票据表</param>
        public string Rebuilding(string Ticket)
        {
            DateTime time = DateTime.Now;
            string _ticket = Guid.NewGuid().ToString("N");
            var Update = Update<OAuthTempTicket>.Set(p => p.UpdateTime, time).Set(p => p.CreateTime, time).Set(p => p.Ticket, _ticket);
            entityRep.Update(Query<OAuthTempTicket>.Where(p => p.Ticket == Ticket), Update);
            return _ticket;
        }

        /// <summary>
        /// 删除临时票据
        /// </summary>
        /// <param name="Ticket"></param>
        public void Delete(string Ticket)
        {
            entityRep.Delete(p => p.Ticket == Ticket);
        }
    }
}
