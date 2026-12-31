using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VBottomMenu : VPageItem
    {
        private IPageItem OrgPageItem { get; set; }
        public VBottomMenu(IPageItem pageItem, IPageItem orgPageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel, bool isCopyDraft = false)
            : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
            OrgPageItem = orgPageItem;
            IsCopyDraft = isCopyDraft;
        }

        public override Task Update()
        {
            return SetSysRes(OrgPageItem);
        }

        protected override List<ISysfunctionRes> GetResList()
        {
            var model = PageItem as BottomMenu;
            var itemList = model.ItemList;
            var iResList = itemList != null ? itemList.Select(t => t as ISysfunctionRes).ToList() : null;
            return iResList;
        }

        protected override List<long> GetOrgResIDList(IPageItem orgPageItem)
        {
            var model = orgPageItem as BottomMenu;
            if (model == null)
            {
                return null;
            }
            var itemList = model.ItemList;
            var orgResIDList = itemList != null ? itemList.Select(t => t.SysfunctionResID).ToList() : null;
            return orgResIDList;
        }

    }

}
