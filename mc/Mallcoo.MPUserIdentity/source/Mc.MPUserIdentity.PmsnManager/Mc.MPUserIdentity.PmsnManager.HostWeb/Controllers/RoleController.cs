using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.DomainModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    [TracingLog]
    public class RoleController : BaseController
    {
        private UserBiz userBiz = new UserBiz();
        private PermissionBiz permissionBiz = new PermissionBiz();
        private SPMallBiz spMallBiz = new SPMallBiz();
        private SiteBiz siteBiz = new SiteBiz();

        /// <summary>
        /// 查询角色
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.RoleList)]
        public ActionResult List()
        {
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }

            //用户商场列表：通过当前用户判断用户所属 然后 查询用户集团/商场列表
            var mallList = new List<Mc.Mall.GeneralEntity.Mall>();


            if ((currentUser.IdentityType == CMSUserType.GroupMallUser || currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.OperatingUser))
            {
                //有商场查商场
                if (currentUser.MallIDList != null && currentUser.MallIDList.Count > 0)
                {
                    var selMallList = spMallBiz.GetMallListByIDList(currentUser.MallIDList);
                    selMallList.ForEach(x =>
                    {
                        mallList.Add(new Mc.Mall.GeneralEntity.Mall() { ID = x.ID, Name = x.Name });
                    });
                }
                ViewBag.MallList = mallList;
            }
            //用户集团列表：集团用户根据集团id查找管辖集团，运营用户根据商场反推集团
            var mallGroupList = new List<Mc.Mall.Entity.MallGroup>();
            if (currentUser.IdentityType == CMSUserType.MallGroupUser && currentUser.GroupIDList != null && currentUser.GroupIDList.Count > 0)
            {
                mallGroupList = spMallBiz.GetMallGroupListByIDList(currentUser.GroupIDList);
                mallList = spMallBiz.GetMallListByIDList(currentUser.MallIDList);
                ViewBag.MallList = mallList;
                ViewBag.MallGroupList = mallGroupList;
            }
            if (currentUser.IdentityType == CMSUserType.OperatingUser && currentUser.MallIDList != null && currentUser.MallIDList.Count > 0)
            {
                mallGroupList = spMallBiz.GetGroupListByMallIDList(currentUser.MallIDList);
                ViewBag.MallGroupList = mallGroupList;
            }

            return View();
        }

        /// <summary>
        /// 列表数据
        /// </summary>
        /// <param name="mallid">商场</param>
        /// <param name="keyword">关键字</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RoleList)]
        public ActionResult ListView(long? mid, long? gid, string keyword, int roleType = 0, string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            long count = 0; var mallid = mid; var groupid = gid;
            List<long> mallIdList = new List<long>();
            List<long> groupIdList = new List<long>();
            List<Role> roleList = new List<Role>();
            //内部用户可查询所有数据
            if (currentUser.IdentityType == CMSUserType.InnerUser)
            {
                roleList = userBiz.GetAllRoleList(out count, roleType, mallid: mallid, groupid: groupid, keyword: keyword, ifPadding: true, pageIndex: pageIndex, pageSize: pageSize);
            }
            //运营用户可查管辖商场的商场角色/管辖集团对应的集团角色 和分配给自己的通用角色
            else if (currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                if (currentUser.MallIDList != null)
                {
                    mallIdList = currentUser.MallIDList;
                    var groupList = spMallBiz.GetGroupListByMallIDList(mallIdList);
                    groupIdList = groupList.Select(x => x.ID).ToList();
                }
                roleList = userBiz.GetOptionUserRolePageList(out count, roleType, currentUser.RoleIDList, groupIdList, mallIdList, mallid, groupid, keyword, true, pageIndex, pageSize);
            }
            //集团用户只可查管辖商场的商场角色/管辖集团对应的集团角色  和所有分配给自己的通用角色
            else if (currentUser.IdentityType == CMSUserType.MallGroupUser)
            {
                roleList = userBiz.GetOptionUserRolePageList(out count, roleType, currentUser.RoleIDList, currentUser.GroupIDList, currentUser.MallIDList, mallid, groupid, keyword, true, pageIndex, pageSize);
            }
            //其他用户只可查商场角色 和分配给自己的集团角色/通用角色
            else
            {
                if (currentUser.MallIDList != null)
                {
                    mallIdList = currentUser.MallIDList;
                }
                roleList = userBiz.GetOtherUserRolePageList(out count, roleType, currentUser.RoleIDList, mallIdList, mallid, groupid, keyword, true, pageIndex, pageSize);
            }

            //根据查询出来的角色查询集团/商场
            var mallIDList = new List<long>();
            var mallGroupIDList = new List<long>();
            foreach (var item in roleList)
            {
                if (item.MallID.HasValue && !mallIDList.Contains(item.MallID.Value))
                {
                    mallIDList.Add(item.MallID.Value);
                }
                if (item.MallGroupID.HasValue && !mallGroupIDList.Contains(item.MallGroupID.Value))
                {
                    mallGroupIDList.Add(item.MallGroupID.Value);
                }
            }

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.MallList = spMallBiz.GetMallListByIDList(mallIDList);
            ViewBag.MallGroupList = spMallBiz.GetMallGroupListByIDList(mallGroupIDList);

            ViewBag.list = roleList;
            return View();
        }

        [CheckPermission(PermissionList.RoleEdit)]
        public JsonResult DelRole(long roleid)
        {
            bool success = false;
            var err = "操作人：" + Identity.CMSUser.Name;
            if (roleid == 1)
            {
                err = "没有操作该角色的权限";
            }
            else
            {
                success = userBiz.DelRole(roleid);
            }
            return Json(new { success = success, err = err });
        }



        /// <summary>
        /// 进入角色编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RoleEdit)]
        public ActionResult Edit(long? id)
        {
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            var iscopy = Request.QueryString["iscopy"] == "1";
            var role = new Role();
            //查询站点信息
            long count = 0;
            var siteList = siteBiz.GetSiteList(out count, "", Status.Normal, false);
            var siteListName = ""; var siteIDListName = "";
            if (id.HasValue && id.Value > 0)
            {
                role = userBiz.GetRoleEntity(id.Value);
                if (role.SiteIDList != null && role.SiteIDList.Count > 0)
                {
                    if (siteList != null && siteList.Count > 0)
                    {
                        foreach (var item in siteList)
                        {
                            if (role.SiteIDList != null && role.SiteIDList.Contains(item.ID))
                            {
                                if (string.IsNullOrEmpty(siteListName))
                                {
                                    siteListName = item.Name;
                                    siteIDListName = item.ID + "";
                                }
                                else
                                {
                                    siteListName = siteListName + "," + item.Name;
                                    siteIDListName = siteIDListName + "," + item.ID;
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (var item in siteList)
                    {
                        if (string.IsNullOrEmpty(siteListName))
                        {
                            siteListName = item.Name;
                            siteIDListName = item.ID + "";
                        }
                        else
                        {
                            siteListName = siteListName + "," + item.Name;
                            siteIDListName = siteIDListName + "," + item.ID;
                        }
                    }
                }
            }

            if (currentUser.IdentityType != CMSUserType.InnerUser)
            {
                var roleList = userBiz.GetRoleByIDList(out count, currentUser.RoleIDList);
                if (roleList != null && roleList.Count > 0)
                {
                    var siteIDList = new List<long>();
                    foreach (var item in roleList)
                    {
                        siteIDList.AddRange(item.SiteIDList);
                    }

                    ViewBag.CurrentRoleSiteList = siteIDList;
                }
            }
            else
            {
                //显示角色所属商场
                if (role.MallID.HasValue && role.MallID.Value > 0)
                {
                    var _mall = spMallBiz.GetMallByID(role.MallID.Value);
                    ViewBag.CurrentRoleMallName = _mall == null ? "" : _mall.Name;
                }
                if (role.MallGroupID.HasValue && role.MallGroupID.Value > 0)
                {
                    var _mallgroup = spMallBiz.GetGroupByID(role.MallGroupID.Value);
                    ViewBag.CurrentRoleMallGroupName = _mallgroup == null ? "" : _mallgroup.Name;
                }
            }

            if (iscopy)
            {
                role.Name = role.Name + "- 副本" + DateTime.Now.Millisecond;
            }

            ViewBag.SiteNameList = siteListName;
            ViewBag.SiteIDNameList = siteIDListName;

            ViewBag.SiteList = siteList;
            //当前角色
            ViewBag.role = role;
            //是否超级管理员
            ViewBag.isSuperAdmin = (role.ID == 1) ? true : false;

            //待选商场列表
            var mallList = new List<Mc.Mall.GeneralEntity.Mall>();
            if ((currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.OperatingUser || currentUser.IdentityType == CMSUserType.MallGroupUser || currentUser.IdentityType == CMSUserType.GroupMallUser) && currentUser.MallIDList.Count > 0)
            {
                mallList = spMallBiz.GetMallListByIDList(currentUser.MallIDList);
            }
            ViewBag.mallList = mallList;
            //待选集团列表
            var groupList = new List<Mc.Mall.Entity.MallGroup>();
            if (currentUser.IdentityType == CMSUserType.MallGroupUser)
            {
                groupList = spMallBiz.GetMallGroupListByIDList(currentUser.GroupIDList);
            }
            if (currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                groupList = spMallBiz.GetGroupListByMallIDList(currentUser.MallIDList);
            }
            ViewBag.mallList = mallList;
            ViewBag.mallGroupList = groupList;
            return View();
        }

        /// <summary>
        /// 显示角色
        /// </summary>
        /// <param name="siteID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RoleList)]
        public ActionResult EditListView(int? siteID, long? id)
        {
            var role = new Role();
            if (id.HasValue && id.Value > 0)
            {
                role = userBiz.GetRoleEntity(id.Value);
            }
            if (siteID.HasValue && siteID.Value > 0)
            {
                var siteModel = siteBiz.GetByID(siteID.Value);
                if (siteModel != null)
                {
                    ViewBag.Name = siteModel.Name;
                }
            }
            ViewBag.role = role;
            //是否超级管理员
            ViewBag.isSuperAdmin = (role.ID == 1) ? true : false;
            //获取权限组list
            var permissionGroupList = permissionBiz.GetGroupPermission(siteID);

            ViewBag.permissionGroupList = permissionGroupList;
            if (currentUser.IdentityType == CMSUserType.InnerUser || currentUser.RoleIDList.Contains(1))
            {
                //获取权限list
                ViewBag.rolePermissionList = permissionBiz.GetAllPermissionList(siteID);
            }
            else
            {
                var permiIDList = userBiz.GetRolePermissionList(currentUser.RoleIDList);
                //获取权限list
                ViewBag.rolePermissionList = permissionBiz.GetAllPermissionList(siteID, perIDList: permiIDList);
            }

            ViewBag.SiteID = siteID.HasValue ? siteID.Value + "" : "";

            return View();
        }

        /// <summary>
        /// 编辑时加载
        /// </summary>
        /// <param name="siteIDList"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RoleList)]
        public ActionResult EditListView1(long? roleid, List<int> siteIDList)//, List<string> siteNameList)
        {
            var role = new Role();
            if (roleid.HasValue && roleid.Value > 0)
            {
                role = userBiz.GetRoleEntity(roleid.Value);
            }
            ViewBag.role = role;
            //是否超级管理员
            ViewBag.isSuperAdmin = (role.ID == 1) ? true : false;

            var iscopy = Request.Form["iscopy"] == "1";

            List<Site> siteList = new List<Site>();
            if (siteIDList != null && siteIDList.Count > 0)
            {
                siteList = siteBiz.GetListByIDList(siteidList: siteIDList);
            }

            List<ReturnPermissionModel> perGroupList = new List<ReturnPermissionModel>();

            if (currentUser.IdentityType == CMSUserType.InnerUser || currentUser.RoleIDList.Contains(1))
            {
                //if (siteIDList.Count > 0 && siteNameList.Count == siteIDList.Count)
                if (siteIDList.Count > 0)
                {
                    for (int i = 0; i < siteIDList.Count; i++)
                    {
                        var siteModel = siteList.Find(x => x.ID == siteIDList[i]);
                        var returnModel = new ReturnPermissionModel();
                        returnModel.SiteID = siteIDList[i];
                        //returnModel.SiteName = siteModel == null ? siteNameList[i] : siteModel.Name;
                        returnModel.SiteName = siteModel == null ? "未查到" : siteModel.Name;
                        returnModel.GroupPermissionList = permissionBiz.GetGroupPermission(siteIDList[i]);
                        returnModel.PermissionList = permissionBiz.GetAllPermissionList(siteIDList[i]);
                        perGroupList.Add(returnModel);
                    }
                }
            }
            else //非内部用户
            {

                var currentUserPermiIDList = userBiz.GetRolePermissionList(currentUser.RoleIDList);
                ViewBag.CurrentUserPermiIDList = currentUserPermiIDList;
                var selectPermiIDList = currentUserPermiIDList.Union(role.PermissionIDList).ToList();
                if (iscopy)
                {
                    selectPermiIDList = currentUserPermiIDList;
                }
                if (siteIDList.Count > 0)
                {
                    for (int i = 0; i < siteIDList.Count; i++)
                    {
                        var siteModel = siteList.Find(x => x.ID == siteIDList[i]);
                        var returnModel = new ReturnPermissionModel();
                        returnModel.SiteID = siteIDList[i];
                        //returnModel.SiteName = siteModel == null ? siteNameList[i] : siteModel.Name;
                        returnModel.SiteName = siteModel == null ? "未查到" : siteModel.Name;
                        returnModel.GroupPermissionList = permissionBiz.GetGroupPermission(siteIDList[i]);
                        returnModel.PermissionList = permissionBiz.GetAllPermissionList(siteIDList[i], perIDList: selectPermiIDList);
                        perGroupList.Add(returnModel);
                    }
                }
            }

            ViewBag.ReturnPermission = perGroupList;

            return View();
        }

        /// <summary>
        /// 角色编辑保存
        /// </summary>
        /// <param name="postData">传输参数</param>
        /// <returns>结果</returns>
        [CheckPermission(PermissionList.RoleEdit)]
        public JsonResult PostEdit(string postData)
        {
            bool success = false;
            string err = string.Empty;

            try
            {
                var role = JsonConvert.DeserializeObject<Role>(postData, settings);

                if (role.SiteIDList.Contains(0))
                {
                    role.SiteIDList.Remove(0);
                }

                var iscopy = Request.Form["iscopy"] == "1";
                if (iscopy) role.ID = 0;

                if (role.ID < 1)//新增
                {
                    if (string.IsNullOrEmpty(role.Name))
                    {
                        err = "角色名称不能为空";
                        return Json(new { success = success, err = err });
                    }
                    if (userBiz.RoleNameIsExists(role.Name))
                    {
                        err = "角色名称已存在，请更换角色名";
                    }
                    else
                    {
                        role.CmsUserID = currentUser.ID;
                        role.CmsUserName = currentUser.Name;
                        role.UpdatorID = currentUser.ID;
                        role.Updator = currentUser.Name;
                        success = userBiz.RoleAdd(role);
                    }
                }
                else//编辑
                {
                    if (string.IsNullOrEmpty(role.Name))
                    {
                        err = "角色名称不能为空";
                        return Json(new { success = success, err = err });
                    }

                    if (userBiz.IsNameExistsByID(role.ID, role.Name))
                    {
                        err = "角色名称已存在，请更换角色名";
                    }
                    else
                    {
                        var oRole = userBiz.GetRoleEntity(role.ID);

                        if (oRole == null)
                        {
                            err = "参数错误，不存在该数据";
                        }
                        else
                        {
                            oRole.Desc = role.Desc;
                            oRole.Name = role.Name;
                            oRole.RoleType = role.RoleType;
                            oRole.MallID = role.MallID;
                            oRole.MallName = role.MallName;
                            oRole.MallGroupID = role.MallGroupID;
                            oRole.MallGroupName = role.MallGroupName;
                            oRole.SiteIDList = role.SiteIDList;
                            oRole.PermissionIDList = role.PermissionIDList;
                            oRole.UpdateTime = DateTime.Now;
                            oRole.Updator = currentUser.Name;
                            oRole.UpdatorID = currentUser.ID;
                            success = userBiz.UpdateRole(oRole);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return Json(new { success = success, err = err });
        }
    }
}