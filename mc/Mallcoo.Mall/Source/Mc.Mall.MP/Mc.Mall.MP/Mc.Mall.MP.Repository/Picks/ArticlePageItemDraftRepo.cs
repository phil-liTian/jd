using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ArticlePageItemDraftRepo : BaseETRepo<ArticlePageItemDraft, long>
    {
        public Task<List<ArticlePageItemDraft>> GetListAsync(long mallID, PlatForm platForm)
        {
            return GetListAsync(t => t.MallID == mallID && t.PlatForm == platForm && t.Status == Status.Normal);
        }
    }
}
