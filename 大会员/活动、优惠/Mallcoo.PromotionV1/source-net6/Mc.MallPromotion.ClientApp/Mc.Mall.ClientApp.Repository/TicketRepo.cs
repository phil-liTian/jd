using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    public class TicketRepo : MallSPBaseRepository_Mongo<Ticket, long>
    {
        /// <summary>
        /// 获取 非 取消状态的ticket
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="userid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Ticket>> GetList(long mallid,long userid,long lMillisecondsTime, TicketStatus TicketStatus,int pageIndex =1,int pageSize=0)
        {
            List<FilterDefinition<Ticket>> filterList = new List<FilterDefinition<Ticket>>();
            filterList.Add(Filter.Eq(nameof(Ticket.MallID), mallid));
            filterList.Add(Filter.Eq(nameof(Ticket.UserID), userid));
            filterList.Add(Filter.Eq(nameof(Ticket.MillisecondsTime), lMillisecondsTime));
            filterList.Add(Filter.Ne(nameof(Ticket.TicketStatus), TicketStatus));
            filterList.Add(Filter.Eq(nameof(Ticket.Status), Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<Ticket> Get(long shopTicketID, long shopID)
        {
            List<FilterDefinition<Ticket>> filterList = new List<FilterDefinition<Ticket>>();
            filterList.Add(Filter.Eq(nameof(Ticket.ShopTicketID), shopTicketID));
            filterList.Add(Filter.Eq(nameof(Ticket.ShopID), shopID));
            filterList.Add(Filter.Eq(nameof(Ticket.Status), Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetAsync(filter, sort: Sort.Descending(x => x.TicketDate));
            return list;
        }

    }
}
