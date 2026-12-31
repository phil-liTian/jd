using Mc.MPUserIdentity.OAuthEntity;
using Mc.MPUserIdentity.Repository;
using Mc.MPUserIdentity.Repository.OAuth;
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
        /// 通过Ticket查询
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <returns></returns>
        public TemporaryTicket GetByTicket(string Ticket)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            queryList.Add(Query.EQ("Ticket", Ticket));
            return entityRep.Get(Query.And(queryList.ToArray()));
        }

        /// <summary>
        /// 通过用户ID和应用ID查询
        /// </summary>
        /// <param name="UserId">用户ID</param>
        /// <param name="WebApplicationID">应用ID</param>
        /// <returns></returns>
        public TemporaryTicket GetByTicket(long UserId, long WebApplicationID)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            queryList.Add(Query.EQ("UserID", UserId));
            queryList.Add(Query.EQ("WAID", WebApplicationID));
            return entityRep.Get(Query.And(queryList.ToArray()));
        }

        /// <summary>
        /// 新增临时票据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public TemporaryTicket Add(TemporaryTicket entity)
        {
            return entityRep.Insert(entity);
        }

        /// <summary>
        /// 通过Ticket更新【更新时间】
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        public void Update(string Ticket)
        {
            entityRep.Update(Query<TemporaryTicket>.Where(p => p.Ticket == Ticket), Update<TemporaryTicket>.Set(p => p.UpdateTime, DateTime.Now));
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
            var Update = Update<TemporaryTicket>.Set(p => p.UpdateTime, time).Set(p => p.CreateTime, time).Set(p => p.Ticket, _ticket);
            entityRep.Update(Query<TemporaryTicket>.Where(p => p.Ticket == Ticket), Update);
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
