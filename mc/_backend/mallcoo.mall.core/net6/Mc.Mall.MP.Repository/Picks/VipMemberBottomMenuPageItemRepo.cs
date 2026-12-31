using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class VipMemberBottomMenuPageItemRepo : BaseETRepo<VipMemberBottomMenuPageItem, long>
    {
        public Task<List<VipMemberBottomMenuPageItem>> GetListAsync(long mallID, PlatForm platForm, PageAsse pageAsse)
        {
            return GetListAsync(t => t.MallID == mallID && t.PlatForm == platForm && t.Status == Status.Normal && t.PageAsse == pageAsse);
        }
    }
}
