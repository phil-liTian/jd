using Mc.Mall.Entity;
using Mc.Mall.Enum.Restaurant;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.Repository
{
    public class TicketRepo : MallBase_OPLog_Repository_Mongo<Ticket, long>
    {
        public async Task<List<Ticket>> GetList(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate,TicketOrderStatus? orderStatus, int? vipStatus, string mobile, int pageIndex = 1, int pageSize = 20, long id = 0)
        {
            return await GetListAsync(GetFilter(mallID, shopID, userId, startdate, enddate, orderStatus, vipStatus,mobile), null, Sort.Descending(m => m.TicketDate), pageSize, (pageIndex - 1) * pageSize);
        }

        private FilterDefinition<Ticket> GetFilter(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate, TicketOrderStatus? orderStatus, int? vipStatus, string mobile)
        {
            List<FilterDefinition<Ticket>> filterList = new List<FilterDefinition<Ticket>>();

            filterList.Add(Filter.Eq(nameof(Ticket.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(Ticket.IsSuccess), true));
            if (shopID != 0)
                filterList.Add(Filter.Where(m => m.ShopID == shopID));

            var uid = 0L;
            if (!string.IsNullOrWhiteSpace(userId))
            {
                if (long.TryParse(userId, out uid))
                    filterList.Add(Filter.Where(m => m.UserID == uid));
                else
                    filterList.Add(Filter.Where(m => m.UserID == -1));
            }


            if (startdate.HasValue)
                filterList.Add(Filter.Where(m => m.TicketDate >= startdate.Value));


            if (enddate.HasValue)
                filterList.Add(Filter.Where(m => m.TicketDate <= enddate.Value.AddDays(1)));

            if (orderStatus.HasValue)
                filterList.Add(Filter.Where(m => m.OrderStatus == orderStatus));
            if (vipStatus.HasValue)
                filterList.Add(Filter.Where(m => m.IsVipQueue == (vipStatus.Value == 1)));
            if(!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(m => m.Mobile.Contains(mobile)));
            }
            var filter = Filter.And(filterList);

            return filter;
        }

        public async Task<long> GetCount(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate, TicketOrderStatus? orderStatus, int? vipStatus, string mobile)
        {
            return await CountAsync(GetFilter(mallID, shopID, userId, startdate, enddate, orderStatus,vipStatus,mobile));
        }
    }
}
