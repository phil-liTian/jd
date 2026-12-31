using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Group;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class MallGroupController : BaseController
    {
        private static MallGroupRepo mallGroupRepo = RepositoryContainer.Resolve<MallGroupRepo>();
        private static MallSubGroupRepo mallsubgroupRepo = RepositoryContainer.Resolve<MallSubGroupRepo>();
        private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();

        /// <summary>
        /// 集团列表地址
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallGroupList)]
        public async Task<ActionResult> List()
        {
            var currentUserType = Identity.CMSUser.IdentityType;
            if (currentUserType != MPUserIdentity.Enum.CMSUserType.InnerUser && currentUserType != MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                CommonBLL.GotoError();
            }
            var _groupIdList = new List<long>();
            if (currentUserType == MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                _groupIdList = Identity.CMSUser.GroupIDList;
            }
            ViewBag.GroupSearch = await mallGroupRepo.GetSearchGroup(_groupIdList);
            return View();
        }

        /// <summary>
        /// 获取集团列表
        /// </summary>
        /// <param name="city"></param>
        /// <param name="status"></param>
        /// <param name="keywords"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallGroupList)]
        public async Task<ActionResult> ListView(long? groupId, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            var currentUserType = Identity.CMSUser.IdentityType;
            if (currentUserType != MPUserIdentity.Enum.CMSUserType.InnerUser && currentUserType != MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                return View();
            }
            var _groupIdList = new List<long>();
            if (currentUserType == MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                _groupIdList = Identity.CMSUser.GroupIDList;
            }
            var count = await mallGroupRepo.GetPageCount(_groupIdList, groupId);
            var resultList = await mallGroupRepo.GetPageList(_groupIdList, groupId, pageIndex, pageSize);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View(resultList);
        }

        /// <summary>
        /// 集团商场列表地址
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.MallGroupMallList)]
        public async Task<ActionResult> MallList(long? mgroupID, long? subgroupID)
        {
            var currentUserType = Identity.CMSUser.IdentityType;
            if (currentUserType != MPUserIdentity.Enum.CMSUserType.InnerUser && currentUserType != MPUserIdentity.Enum.CMSUserType.OperatingUser && currentUserType != MPUserIdentity.Enum.CMSUserType.MallGroupUser)
            {
                CommonBLL.GotoError();
            }
            if (mgroupID == null || mgroupID.Value <= 0)
            {
                return View();
            }
            //商场筛选数据
            var _mallIdList = new List<long>();
            if (currentUserType == MPUserIdentity.Enum.CMSUserType.OperatingUser || currentUserType == MPUserIdentity.Enum.CMSUserType.MallGroupUser)
            {
                _mallIdList = Identity.CMSUser.MallIDList;
            }
            var mallList = await mallRepo.GetByGroup(_mallIdList, mgroupID, subgroupID);
            ViewBag.MallList = mallList;
            //城市筛选数据
            List<string> citylist = ServiceConfig.cityList;
            if (citylist == null)
            {
                citylist = mallRepo.GetListCity();
                ServiceConfig.cityList = citylist;
            }
            ViewBag.CityList = citylist;
            return View();
        }

        /// <summary>
        /// 获取集团商场列表
        /// </summary>
        /// <param name="city"></param>
        /// <param name="status"></param>
        /// <param name="keywords"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.MallGroupMallList)]
        public async Task<ActionResult> MallListView(long? mgroupID, long? subgroupId, long? mid, string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            var currentUserType = Identity.CMSUser.IdentityType;
            if (currentUserType != MPUserIdentity.Enum.CMSUserType.InnerUser && currentUserType != MPUserIdentity.Enum.CMSUserType.OperatingUser && currentUserType != MPUserIdentity.Enum.CMSUserType.MallGroupUser)
            {
                CommonBLL.GotoError();
            }
            if (mgroupID == null || mgroupID.Value <= 0)
            {
                return View();
            }
            var _mallIdList = new List<long>();
            if (currentUserType == MPUserIdentity.Enum.CMSUserType.OperatingUser || currentUserType == MPUserIdentity.Enum.CMSUserType.MallGroupUser)
            {
                _mallIdList = Identity.CMSUser.MallIDList;
            }
            var count = await mallRepo.GetGroupMallCount(_mallIdList, mgroupID, subgroupId, mid, city, online, status, malltype);
            var resultList = await mallRepo.GetGroupMallPageList(_mallIdList, mgroupID, subgroupId, mid, city, online, status, malltype, pageIndex, pageSize);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View(resultList);
        }
        //[CheckPermission(PermissionList.MallGroupMallList)]
        public async Task<JsonResult> GetGroupJsTree(long? mgroupId)
        {
            if (!mgroupId.HasValue || mgroupId == 0)
            {
                return Json(new { success = false, err = "请传入集团ID" });
            }
            var group = await mallGroupRepo.GetAsync(mgroupId.Value);

            var currentuserSubGroupIds = Identity.CMSUser.SubGroupIDList;
            var subgroups = await mallsubgroupRepo.GetListByGroupAsync(mgroupId.Value, currentuserSubGroupIds);

            var sub = new List<object>();
            foreach (var subgroup in subgroups)
            {
                sub.Add(new { id = group.ID + subgroup.ID, subgid = subgroup.ID, text = subgroup.Name, icon = "onetree", url = "true", });
            }
            var jstree = new object[] { new { id = group.ID, text = group.Name, icon = "root", children = sub.ToArray() } };
            return Json(new { success = true, groupName = group.Name, data = jstree });
        }
    }
}