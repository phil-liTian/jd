using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VEmptyPageItem : VPageItem
    {
        public VEmptyPageItem(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
            : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }

        public override async Task Update()
        {
        }
    }
}
