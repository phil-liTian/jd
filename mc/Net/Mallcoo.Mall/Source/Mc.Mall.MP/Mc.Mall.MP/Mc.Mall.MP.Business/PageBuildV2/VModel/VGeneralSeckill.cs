using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VGeneralSeckill : VPageItem
    {        public VGeneralSeckill(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
               : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }

        public override async Task Update()
        {
        }

        protected override List<ISysfunctionRes> GetResList()
        {
            return null;
        }
    }
}
