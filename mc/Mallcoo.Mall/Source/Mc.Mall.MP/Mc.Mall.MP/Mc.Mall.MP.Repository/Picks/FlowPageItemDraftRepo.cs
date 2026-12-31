using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class FlowPageItemDraftRepo : BaseETRepo<FlowPageItemDraft, long>
    {
        public Task<List<FlowPageItemDraft>> GetListAsync(long mallID, PlatForm platForm, PageAsse pageAsse)
        {
            return GetListAsync(t => t.MallID == mallID && t.PlatForm == platForm && t.Status == Status.Normal && t.PageAsse == pageAsse);
        }
    }
}
