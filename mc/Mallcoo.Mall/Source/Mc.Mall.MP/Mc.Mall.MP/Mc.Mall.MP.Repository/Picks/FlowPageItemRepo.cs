using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.Repository
{
    public class FlowPageItemRepo : BaseETRepo<FlowPageItem, long>
    {
        public Task<List<FlowPageItem>> GetListAsync(long mallID, PlatForm platForm, PageAsse pageAsse)
        {
            return GetListAsync(t => t.MallID == mallID && t.PlatForm == platForm && t.Status == Status.Normal &&t.PageAsse == pageAsse);
        }
    }
}
