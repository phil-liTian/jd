using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VUserInfo : VPageItem
    {
        private IPageItem OrgPageItem { get; set; }
        public VUserInfo(IPageItem pageItem, IPageItem orgPageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
            : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }

        public void SetOrgPageItem(IPageItem orgPageItem)
        {
            OrgPageItem = orgPageItem;
        }
        public override Task Update()
        {
            return SetSysRes(OrgPageItem);
        }

        protected override List<ISysfunctionRes> GetResList()
        {
            var model = PageItem as UserInfoPageItem;
            var itemList = model.ButtonListExt;
            var iResList = itemList != null ? itemList.Select(t => t as ISysfunctionRes).ToList() : null;
            return iResList;
        }

        protected override List<long> GetOrgResIDList(IPageItem orgPageItem)
        {
            var model = orgPageItem as UserInfoPageItem;
            if (model == null)
            {
                return null;
            }
            var itemList = model.ButtonListExt;
            var orgResIDList = itemList != null ? itemList.Select(t => t.SysfunctionResID).ToList() : null;
            return orgResIDList;
        }

    }

}
