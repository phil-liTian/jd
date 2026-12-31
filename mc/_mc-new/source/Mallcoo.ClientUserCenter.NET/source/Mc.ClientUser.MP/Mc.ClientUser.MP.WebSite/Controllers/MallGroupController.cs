using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    public class MallGroupController : BaseController
    {

        #region 仓储

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        #endregion
        /// <summary>
        /// CRM-集团列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CRMGroupList)]
        public async Task<ActionResult> List()
        {
            #region 账号权限验证
            List<long> groupIdList = null;
            //bool isPermissionList = !(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID);
            bool isPermissionList = Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser;
            if (isPermissionList)
            {
                if (Identity.CMSUser.GroupIDList?.Count > 0)
                {
                    groupIdList = Identity.CMSUser.GroupIDList;
                }
                else
                {
                    return View();
                }
            } 
            #endregion
            if (groupIdList?.Count > 0)
            {
                ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal && x.GroupID.HasValue && groupIdList.Contains(x.GroupID.Value), null, t => t.ID, SortType.Ascending);
            }
            else
            {
                ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal && x.GroupID.HasValue, null, t => t.ID, SortType.Ascending);
            }

            return View();
        }

        /// <summary>
        /// CRM-集团列表
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="isNullGroup"></param>
        /// <param name="crmType"></param>
        /// <param name="keyWords"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CRMGroupList)]
        public async Task<ActionResult> ListView(long? groupID, bool? isNullGroup, int? crmType, string keyWords, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            #region 账号权限验证
            List<long> groupIdList = null;
            // bool isPermissionList = !(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID);
            bool isPermissionList = Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser;
            if (isPermissionList)
            {
                if (Identity.CMSUser.GroupIDList?.Count> 0)
                {
                    groupIdList = Identity.CMSUser.GroupIDList;
                }
                else
                {
                    return View();
                }
            } 
            #endregion

            #region 是否空集团处理
            List<long> idList = new List<long>();
            if (isNullGroup.HasValue)
            {
                var mallGroupList = await mallGroupRepo.GetListAsync(t => t.Status == Status.Normal);
                if (mallGroupList?.Count > 0)
                {
                    var mallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal && t.GroupID.HasValue, includeFieldExp: t => new { t.GroupID });
                    if (mallList?.Count > 0)
                    {
                        var ids = mallList.Select(t => t.GroupID.Value).ToList();
                        if (isNullGroup.Value)
                        {
                            var noMallGroup = mallGroupList.Where(t => !ids.Contains(t.ID)).ToList();
                            if (noMallGroup?.Count > 0)
                            {
                                idList = noMallGroup.Select(t => t.ID).ToList();
                            }
                        }
                        else
                        {
                            var yesMallGroup = mallGroupList.Where(t => ids.Contains(t.ID)).ToList();
                            if (yesMallGroup?.Count > 0)
                            {
                                idList = yesMallGroup.Select(t => t.ID).ToList();
                            }
                        }
                    }
                }
            }
            #endregion
            var list = await mallGroupRepo.GetList(groupIdList, groupID, idList, keyWords, crmType, pageIndex, pageSize);
            var count = await mallGroupRepo.GetCount(groupIdList, groupID, idList, keyWords, crmType);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.Name, t.GroupID }, t => t.ID, SortType.Ascending);
            ViewBag.list = list;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// CRM-项目列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CRMMallList)]
        public async Task<ActionResult> MallList()
        {
            return View();
        }

        /// <summary>
        /// CRM-项目列表
        /// </summary>
        /// <param name="keyWords"></param>
        /// <param name="mallType"></param>
        /// <param name="status"></param>
        /// <param name="crmType"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CRMMallList)]
        public async Task<ActionResult> MallListView(string keyWords, int? mallType, Status? status, int? crmType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            #region 账号权限验证
            List<long> mallIDList = null;
            //bool isPermissionList = !(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID);
            bool isPermissionList = Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser;
            if (isPermissionList)
            {
                if (Identity.CMSUser.MallIDList?.Count > 0)
                {
                    mallIDList = Identity.CMSUser.MallIDList;
                }
                else
                {
                    return View();
                }
            } 
            #endregion
            var idList = new List<long>();
            if (crmType.HasValue)
            {
                var mallCardSettingList = await mallCardSettingRepo.GetListAsync(t => t.CRMType == crmType.Value, includeFieldExp: t => new { t.MallID });
                if (mallCardSettingList?.Count > 0)
                {
                    idList = mallCardSettingList.Select(t => t.MallID).ToList();
                }
            }

            ViewBag.mallGroupList = await mallGroupRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.Name });
            var list = await mallRepo.GetList(mallIDList, idList, keyWords, status, mallType, pageIndex, pageSize);
            var count = await mallRepo.GetCount(mallIDList, idList, keyWords, status, mallType);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;

            return View();
        }
    }
}