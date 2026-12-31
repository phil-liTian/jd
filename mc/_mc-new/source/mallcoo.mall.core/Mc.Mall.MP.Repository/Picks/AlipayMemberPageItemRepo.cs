using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 小程序会员卡片[支付宝]
    /// </summary>
    public class AlipayMemberPageItemRepo : BaseETRepo<AlipayMemberPageItem, long>
    {
        public Task<List<AlipayMemberPageItem>> GetListAsync(long mallID, PlatForm platForm, PageAsse pageAsse)
        {
            return GetListAsync(t => t.MallID == mallID && t.PlatForm == platForm && t.Status == Status.Normal && t.PageAsse == pageAsse);
        }
    }
}
