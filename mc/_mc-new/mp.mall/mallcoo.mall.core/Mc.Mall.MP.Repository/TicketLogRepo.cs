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
    public class TicketLogRepo : MallBase_OPLog_Repository_Mongo<TicketLog, string>
    {
        public async Task<List<TicketLog>> GetLogListByTicketID(long tid)
        {
            return await GetListAsync(e => e.TicketID == tid);
        }
    }
}
