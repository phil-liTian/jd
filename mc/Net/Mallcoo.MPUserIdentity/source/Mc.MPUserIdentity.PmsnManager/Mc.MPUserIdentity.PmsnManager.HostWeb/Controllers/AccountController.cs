using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Util;
using Mc.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    [TracingLog]
    public class AccountController : BaseController
    {
        UserBiz userBiz = new UserBiz();
        SPMallBiz spMallBiz = new SPMallBiz();
        BasicDataBiz basicDataBiz = new BasicDataBiz();

        /// <summary>
        /// 开户信息
        /// </summary>
        private OpenUserBiz openUseBiz = new OpenUserBiz();
        static AuthTokenBiz authTokenBiz = new AuthTokenBiz();
        private LoginLogBiz logBiz = new LoginLogBiz();

        private const string DEFAULTPWD = "55143DCA61DF1AA2";

        #region 编辑
        /// <summary>
        /// 账号新增或编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserEdit, PermissionList.CMSUserAdd)]
        public ActionResult Edit(long? id, string name)
        {
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.GroupMallUser || currentUser.IdentityType == CMSUserType.SupplierUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            return RedirectError();

            var user = new CMSUser();
            if (id.HasValue && id.Value > 0)
            {
                user = userBiz.GetMPUser(id.Value);
                if (user != null)
                {
                    user.Password = DEFAULTPWD;
                }
                if (user.IdentityType != CMSUserType.SupplierUser)
                {
                    if (!CheckCMSUserPermission(user))
                    {
                        return RedirectError();
                    }
                }
            }
            if (!user.Name.Equals(name))
            {

            }

            try
            {
                // 判断是否有编辑权限 异常不影响主逻辑
                if (!HaveEditPermission(currentUser, user))
                {
                    return RedirectError();
                }
            }
            catch { }

            //待选商场列表
            var mallList = new List<Mall.GeneralEntity.Mall>();
            if ((currentUser.IdentityType == CMSUserType.GroupMallUser || currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.OperatingUser) && currentUser.MallIDList.Count > 0)
            {
                List<Mall.GeneralEntity.Mall> mallNameList = spMallBiz.GetMallListByIDList(currentUser.MallIDList);
                mallNameList.ForEach(x =>
                {
                    mallList.Add(new Mall.GeneralEntity.Mall() { ID = x.ID, Name = x.Name });
                });
            }
            //待选商家列表
            var shopList = new List<Mall.GeneralEntity.Shop>();
            if ((currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser) && currentUser.ShopIDList.Count > 0)
            {
                var mallNameList = spMallBiz.GetShopListByIDList(currentUser.ShopIDList);
                mallNameList.ForEach(x =>
                {
                    shopList.Add(new Mall.GeneralEntity.Shop() { ID = x.ID, Name = x.Name });
                });
            }

            //待选城市列表
            var cityList = new List<string>();
            if (currentUser.IdentityType == CMSUserType.InnerUser)
                //cityList = spMallBiz.GetDevelopedCitys().Select(o => o.Name).ToList();
                cityList = spMallBiz.GetRegionList().Select(o => o.Name).ToList();
            else if (!string.IsNullOrEmpty(currentUser.City))
                cityList = currentUser.City.Split(',').ToList();

            //数据初始值设定
            if (!id.HasValue)
            {
                if (cityList.Count > 0)
                    user.City = cityList[0];
            }

            //待选角色列表
            var roleList = new List<RoleModel>();
            long count = 0;
            if (currentUser.IdentityType == CMSUserType.InnerUser && currentUser.RoleIDList.Contains(1))
            {
                roleList = userBiz.GetRoleList3(out count);
            }
            else if (currentUser.IdentityType == CMSUserType.InnerUser)
            {
                roleList = userBiz.GetCurrencyRoleList();
            }
            else if (currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                List<long?> currentMallList = new List<long?>();
                if (user.MallIDList != null && user.MallIDList.Count > 0)
                {
                    foreach (var itemID in user.MallIDList)
                    {
                        currentMallList.Add(itemID);
                    }
                }
                roleList = userBiz.GetRoleList2(out count, currentUser.RoleIDList, currentMallList);
            }
            else
            {
                List<long?> currentMallList = new List<long?>();
                if (user.MallIDList != null && user.MallIDList.Count > 0)
                {
                    foreach (var itemID in user.MallIDList)
                    {
                        currentMallList.Add(itemID);
                    }
                }
                roleList = userBiz.GetRoleListByMallID(out count, currentUser.RoleIDList, currentMallList);
            }

            //选择用户商场Name、商家Name
            if (user.ID > 0)
            {
                if (user.MallIDList != null && user.MallIDList.Count > 0)
                {
                    List<Mall.GeneralEntity.Mall> mallNameList = spMallBiz.GetMallListByIDList(user.MallIDList);
                    if (mallNameList != null)
                    {
                        //ViewBag.SelUserMallName = mallNameList.Select(o => o.Name).ToList();
                        var strList = new List<string>();
                        foreach (var itemName in mallNameList)
                        {
                            strList.Add("[" + itemName.ID + "]" + itemName.Name);
                        }
                        ViewBag.SelUserMallName = strList;
                        user.MallIDList = mallNameList.Select(o => o.ID).ToList();
                    }
                }
                if (user.ShopIDList != null && user.ShopIDList.Count > 0)
                {
                    var shopNameList = spMallBiz.GetShopListByIDList(user.ShopIDList);
                    if (shopNameList != null && shopNameList.Count > 0)
                    {
                        var selUserShopName = new List<string>();
                        shopNameList.ForEach(x =>
                        {
                            var _shopName = string.Format("[{0}]{1}", x.ID, x.Name);
                            selUserShopName.Add(_shopName);
                        });
                        ViewBag.SelUserShopName = selUserShopName;
                        user.ShopIDList = shopNameList.Select(o => o.ID).ToList();
                    }
                }
            }

            ViewBag.roleList = roleList;

            ViewBag.cityList = cityList;
            ViewBag.mallList = mallList;
            ViewBag.shopList = shopList;

            ViewBag.SelUser = user;

            return View();
        }

        /// <summary>
        /// 账号新增或编辑V2
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserEdit, PermissionList.CMSUserAdd)]
        public ActionResult EditV2(long? id, string name)
        {
            //单商户|多商户|供应商用户不提供编辑权限
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.SupplierUser)
            {
                return RedirectError();
            }
            var iscopy = Request.QueryString["iscopy"] == "1";
            var user = new CMSUser();
            var dataPermission = new DataPermissionModel();
            if (id.HasValue && id.Value > 0)
            {
                user = userBiz.GetMPUser(id.Value);
                if (user == null)
                {
                    return RedirectError();
                }
                if (!user.Name.Equals(name))
                {
                    return RedirectError();
                }
                var userDataPermission = userBiz.GetUserDataPermission(id.Value);
                if (userDataPermission != null)
                {
                    dataPermission = ModelConverter.ConvertObject<DataPermission, DataPermissionModel>(userDataPermission);
                }
                user.Password = String.Empty;
                //所编辑的用户如果不是供应商用户需要验证权限
                if (user.IdentityType != CMSUserType.SupplierUser)
                {
                    if (!CheckCMSUserPermission(user))
                    {
                        return RedirectError();
                    }
                }

                try
                {
                    //后端判断编辑权限 判断异常不影响主逻辑
                    if (!HaveEditPermission(currentUser, user))
                    {
                        return RedirectError();
                    }
                }
                catch { }
            }

            //待选集团列表
            var groupList = new List<Mall.Entity.MallGroup>();
            if ((currentUser.IdentityType == CMSUserType.InnerUser || currentUser.IdentityType == CMSUserType.OperatingUser || currentUser.IdentityType == CMSUserType.MallGroupUser) && currentUser.GroupIDList != null && currentUser.GroupIDList.Count > 0)
            {
                groupList = spMallBiz.GetGroup(currentUser.GroupIDList);
            }
            //待选子集团列表
            var subGroupList = new List<Mall.Entity.MallSubGroup>();
            if ((currentUser.IdentityType == CMSUserType.InnerUser || currentUser.IdentityType == CMSUserType.OperatingUser || currentUser.IdentityType == CMSUserType.MallGroupUser) && currentUser.SubGroupIDList != null && currentUser.SubGroupIDList.Count > 0)
            {
                subGroupList = spMallBiz.GetSubGroup(currentUser.SubGroupIDList);
            }
            //待选商场列表
            var mallList = new List<Mall.GeneralEntity.Mall>();
            if ((currentUser.IdentityType == CMSUserType.MallGroupUser || currentUser.IdentityType == CMSUserType.GroupMallUser || currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.OperatingUser) && currentUser.MallIDList.Count > 0)
            {
                List<Mall.GeneralEntity.Mall> mallNameList = spMallBiz.GetMallListByIDList(currentUser.MallIDList);
                mallNameList.ForEach(x =>
                {
                    mallList.Add(new Mall.GeneralEntity.Mall() { ID = x.ID, Name = x.Name });
                });
            }
            //待选商家列表
            var shopList = new List<Mall.GeneralEntity.Shop>();
            if ((currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser) && currentUser.ShopIDList.Count > 0)
            {
                var mallNameList = spMallBiz.GetShopListByIDList(currentUser.ShopIDList);
                mallNameList.ForEach(x =>
                {
                    shopList.Add(new Mall.GeneralEntity.Shop() { ID = x.ID, Name = x.Name });
                });
            }
            //选择用户集团，子集团，商场Name、商家Name
            if (user.ID > 0)
            {
                if (user.GroupIDList != null && user.GroupIDList.Count > 0)
                {
                    List<Mall.Entity.MallGroup> groupNameList = spMallBiz.GetGroup(user.GroupIDList);
                    if (groupNameList != null)
                    {
                        var strList = new List<string>();
                        foreach (var itemName in groupNameList)
                        {
                            strList.Add("[" + itemName.ID + "]" + itemName.Name);
                        }
                        ViewBag.selUserGroupName = strList;
                        user.GroupIDList = groupNameList.Select(o => o.ID).ToList();
                    }
                }
                if (user.SubGroupIDList != null && user.SubGroupIDList.Count > 0)
                {
                    List<Mall.Entity.MallSubGroup> subGroupNameList = spMallBiz.GetSubGroup(user.SubGroupIDList);

                    if (subGroupNameList != null)
                    {
                        var strList = new List<string>();
                        foreach (var itemName in subGroupNameList)
                        {
                            strList.Add("[" + itemName.ID + "]" + itemName.Name);
                        }
                        ViewBag.selUserSubGroupName = strList;
                        user.SubGroupIDList = subGroupNameList.Select(o => o.ID).ToList();
                    }
                }
                if (user.MallIDList != null && user.MallIDList.Count > 0)
                {
                    List<Mall.GeneralEntity.Mall> mallNameList = spMallBiz.GetMallListByIDList(user.MallIDList);
                    if (mallNameList != null)
                    {
                        var strList = new List<string>();
                        foreach (var itemName in mallNameList)
                        {
                            strList.Add("[" + itemName.ID + "]" + itemName.Name);
                        }
                        ViewBag.SelUserMallName = strList;
                        user.MallIDList = mallNameList.Select(o => o.ID).ToList();
                    }
                }
                if (user.ShopIDList != null && user.ShopIDList.Count > 0)
                {
                    var shopNameList = spMallBiz.GetShopListByIDList(user.ShopIDList);
                    if (shopNameList != null && shopNameList.Count > 0)
                    {
                        var selUserShopName = new List<string>();
                        shopNameList.ForEach(x =>
                        {
                            var _shopName = string.Format("[{0}]{1}", x.ID, x.Name);
                            selUserShopName.Add(_shopName);
                        });
                        ViewBag.SelUserShopName = selUserShopName;
                        user.ShopIDList = shopNameList.Select(o => o.ID).ToList();
                    }
                }
            }
            //如果是复制用户，清除用户基本信息，保留组织关系和角色
            if (iscopy)
            {
                ViewBag.CopyUserID = user.ID;
                user.ID = 0;
                user.Name = string.Empty;
                user.NickName = string.Empty;
                user.Password = string.Empty;
                user.RealName = string.Empty;
                user.Mobile = string.Empty;
                user.Company = string.Empty;
                user.Email = string.Empty;
                user.PayType = CMSUserPayType.UnPay;
            }

            //内部用户默认加载通用角色
            if (currentUser.IdentityType == CMSUserType.InnerUser)
            {
                ViewBag.roleList = GetRoleGroupsV2(userBiz.GetCurrencyRoleList());
            }

            ViewBag.mallList = mallList;
            ViewBag.shopList = shopList;
            ViewBag.SelUser = user;
            ViewBag.groupList = groupList;
            ViewBag.subGroupList = subGroupList;
            ViewBag.dataPermission = dataPermission;
            ViewBag.SensitiveFieldList = basicDataBiz.GetSensitiveFieldList(dataPermission.SensitiveFieldList);
            ViewBag.DataControleList = basicDataBiz.GetDataControleList(dataPermission.DataControlList);
            return View();
        }


        [CheckPermission(PermissionList.CMSUserEdit, PermissionList.CMSUserAdd)]
        public JsonResult UnBindSecretKey(long? userID)
        {
            if (userID.HasValue && userID > 0)
            {
                var result = userBiz.UnBindSecretKey(userID.Value, Identity.CMSUser.CreatorID, Identity.CMSUser.Name);
                if (result)
                {
                    return Json(new { code = 1, message = "解绑成功!" });
                }
            }
            return Json(new { code = 0, message = "解绑失败!" });
        }

        /// <summary>
        /// 后端判断编辑权限（防止浏览器直接输入编辑账号，跳过了页面的权限判定）
        /// </summary>
        /// <param name="currentUser">当前登录用户</param>
        /// <param name="editUser">要编辑的用户</param>
        /// <returns></returns>
        private bool HaveEditPermission(CMSUserSModel currentUser, CMSUser editUser)
        {
            //0.单商户|多商户|供应商用户不提供编辑权限
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.SupplierUser)
            {
                return false;
            }
            //1.超级管理员可编辑所有用户
            if (currentUser.IsSupperAdmin)
            {
                return true;
            }
            //2.其他用户不可编辑超级管理员
            if (!currentUser.IsSupperAdmin && editUser.ID == 1)
            {
                return false;
            }

            //3.内部用户(非超管)不可编辑非内部用户和非运营用户
            if (currentUser.IdentityType == CMSUserType.InnerUser && !currentUser.IsSupperAdmin)
            {
                if (editUser.IdentityType != CMSUserType.InnerUser && editUser.IdentityType != CMSUserType.OperatingUser)
                {
                    return false;
                }
            }
            //4.运营用户 不可编辑内部用户 不可编辑非管辖商场下的用户（商场全包含）
            if (currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                if (editUser.IdentityType == CMSUserType.InnerUser)
                {
                    return false;
                }
                return userBiz.MallIdAllInclued(currentUser.MallIDList, editUser.MallIDList);
            }
            //5.集团商场用户可编辑集团下多商场/单商场用户/集团用户
            if (currentUser.IdentityType == CMSUserType.MallGroupUser)
            {
                if (editUser.IdentityType == CMSUserType.InnerUser || editUser.IdentityType == CMSUserType.OperatingUser)
                {
                    return false;
                }
                return userBiz.MallIdAllInclued(currentUser.MallIDList, editUser.MallIDList);
            }
            //6.多商场用户可编辑多商场/单商场用户/商户/多商户用户     不可编辑内部/运营/集团用户
            if (currentUser.IdentityType == CMSUserType.GroupMallUser)
            {
                if (editUser.IdentityType == CMSUserType.InnerUser || editUser.IdentityType == CMSUserType.OperatingUser || editUser.IdentityType == CMSUserType.MallGroupUser)
                {
                    return false;
                }
                return userBiz.MallIdAllInclued(currentUser.MallIDList, editUser.MallIDList);
            }
            //商场用户只可编辑同商场下的单商场用户/单商户用户/连锁商户用户 
            if (currentUser.IdentityType == CMSUserType.MallUser)
            {
                if (editUser.IdentityType == CMSUserType.MallUser || editUser.IdentityType == CMSUserType.ShopUser || editUser.IdentityType == CMSUserType.GroupShopUser)
                {
                    if (currentUser.MallIDList[0] == editUser.MallIDList[0])
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            //所有条件都通过就返回true
            return true;
        }


        /// <summary>
        /// 加载角色
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="selmid">商场ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserEdit)]
        public ActionResult LoddingRole(long? id, long? copyUserId, int? selUserType, List<long> selmid = null)
        {
            //当前所选的商场
            var mallIDList = new List<long>();
            if (selmid != null)
            {
                mallIDList = selmid;
            }
            var currentRoleIDList = new List<long>();
            //当前用户的角色
            if (currentUser.RoleIDList != null)
            {
                currentRoleIDList = currentUser.RoleIDList;
            }
            //根据用户类型选择是否加载集团权限  仅商场/集团用户加载集团权限
            var withGroupType = false;
            if (selUserType == (int)CMSUserType.ShopUser || selUserType == (int)CMSUserType.MallUser || selUserType == (int)CMSUserType.MallGroupUser)
            {
                withGroupType = true;
            }
            //当前编辑的用户
            var user = new CMSUser();
            if (id.HasValue && id.Value > 0)
            {
                user = userBiz.GetMPUser(id.Value);
                //编辑用户时  把所编辑用户的通用角色也查出来
                if (user.RoleIDList != null && user.RoleIDList.Count > 0)
                {
                    currentUser.RoleIDList.AddRange(user.RoleIDList);
                }
            }
            else if (copyUserId.HasValue && copyUserId.Value > 0)
            {
                user = userBiz.GetMPUser(copyUserId.Value);
            }
            var roleList = new List<RoleModel>();
            if (currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                //运营用户加载所有通用角色  所选商场对应的商场角色/集团角色  
                roleList = userBiz.GetOptionUserRole(mallIDList, withGroupType);
            }
            else if (currentUser.IdentityType == CMSUserType.MallGroupUser)
            {
                //集团用户加载自己和所编辑用户的通用角色  加上所选商场对应的商场角色  集团角色
                roleList = userBiz.GetMallGroupUserRole(currentRoleIDList, mallIDList, withGroupType);
            }
            else
            {
                //其他用户加载自己和所编辑用户的通用角色 自己和所编辑用户的集团角色  加上所选商场的商场角色
                roleList = userBiz.GetMallUserRole(currentRoleIDList, mallIDList, withGroupType);
            }
            ViewBag.SelUser = user;
            ViewBag.roleList = GetRoleGroupsV2(roleList);
            return View();
        }

        /// <summary>
        /// 获取当前用户可以选择的角色列表，用于判断是否有权限
        /// </summary>
        /// <param name="selUserType"></param>
        /// <param name="selmid"></param>
        /// <returns></returns>
        public List<RoleGroupV2> GetRoleGroupV2s(CMSUserType? selUserType, List<long> selmid = null)
        {//当前所选的商场
            var mallIDList = new List<long>();
            if (selmid != null)
            {
                mallIDList = selmid;
            }
            //根据用户类型选择是否加载集团权限  仅商场/集团用户加载集团权限
            var withGroupType = false;
            if (selUserType == CMSUserType.ShopUser || selUserType == CMSUserType.MallUser || selUserType == CMSUserType.MallGroupUser)
            {
                withGroupType = true;
            }
            var currentRoleIDList = new List<long>();
            //当前用户的角色
            if (currentUser.RoleIDList != null)
            {
                currentRoleIDList = currentUser.RoleIDList;
            }
            var roleList = new List<RoleModel>();
            if (currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                //运营用户加载所有通用角色  所选商场对应的商场角色/集团角色  
                roleList = userBiz.GetOptionUserRole(mallIDList, withGroupType);
            }
            else if (currentUser.IdentityType == CMSUserType.MallGroupUser)
            {
                //集团用户加载自己和所编辑用户的通用角色  加上所选商场对应的商场角色  集团角色
                roleList = userBiz.GetMallGroupUserRole(currentRoleIDList, mallIDList, withGroupType);
            }
            else
            {
                //其他用户加载自己和所编辑用户的通用角色 自己和所编辑用户的集团角色  加上所选商场的商场角色
                roleList = userBiz.GetMallUserRole(currentRoleIDList, mallIDList, withGroupType);
            }
            return GetRoleGroupsV2(roleList);
        }

        /// <summary>
        /// 是否p2中的角色都在p1中？
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <returns></returns>
        public bool AreAllRolesInGroups(List<RoleGroupV2> p1, List<long> p2)
        {
            // 将所有角色分组中的角色ID收集到一个集合中
            var allRoleIdsInGroups = new HashSet<long>(
                p1.SelectMany(group => group.roles).Select(role => role.ID)
            );

            // 检查p2中的每个角色是否都在集合中
            foreach (var role in p2)
            {
                if (!allRoleIdsInGroups.Contains(role))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 剔除P2中的不符合要求的角色
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <returns></returns>
        public List<long> FilterRolesNotInGroups(List<RoleGroupV2> p1, List<long> p2)
        {
            // 将所有角色分组中的角色ID收集到一个集合中
            var allRoleIdsInGroups = new HashSet<long>(
                p1.SelectMany(group => group.roles).Select(role => role.ID)
            );

            // 使用LINQ过滤出不在集合中的角色，并返回新的列表
            return p2.Where(role => allRoleIdsInGroups.Contains(role)).ToList();
        }

        /// <summary>
        /// 当前用户是否可以保存当前角色列表
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool canSaveRole(CMSUser user)
        {
            if (user == null) return false;

            var p1 = GetRoleGroupV2s(user.IdentityType, user.MallIDList);
            //var p1= GetRoleGroupsV2(userBiz.GetCurrencyRoleList());
            return AreAllRolesInGroups(p1, user.RoleIDList);
        }

        /// <summary>
        /// 剔除不符合要求的角色
        /// </summary>
        /// <param name="user"></param>
        public List<long> FilterRoles(CMSUser user)
        {
            var p1 = GetRoleGroupV2s(user.IdentityType, user.MallIDList);
            return FilterRolesNotInGroups(p1, user.RoleIDList);
        }

        [CheckPermission(PermissionList.CMSUserEdit)]
        public List<RoleGroup> GetRoleGroups(List<RoleModel> roles)
        {
            var roleGroup = new List<RoleGroup>();
            var malls = roles.Select
                (x =>
                    new
                    {
                        MallID = x.MallID.HasValue ? x.MallID.Value : 0,
                        MallName = !x.MallID.HasValue || x.MallID.Value == 0 ? "通用角色组" :
                        string.IsNullOrWhiteSpace(x.MallName) ? "[" + x.MallID.Value + "]" : x.MallName
                    }
                )
                .Distinct(y => y.MallID)
                .OrderBy(y => y.MallID)
                .ToList();
            malls.ForEach(x =>
            {
                if (x.MallID == 0)
                {
                    roleGroup.Add(new RoleGroup { MallID = x.MallID, MallName = x.MallName, roles = roles.Where(y => y.MallID == 0 || y.MallID == null).Select(role => role).ToList() });
                }
                else
                {
                    roleGroup.Add(new RoleGroup { MallID = x.MallID, MallName = x.MallName, roles = roles.Where(y => x.MallID == y.MallID).Select(role => role).ToList() });
                }
            });
            return roleGroup;
        }
        /// <summary>
        /// 角色分组V2  兼容集团角色
        /// </summary>
        /// <param name="roles"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserEdit)]
        public List<RoleGroupV2> GetRoleGroupsV2(List<RoleModel> roles)
        {
            var roleGroup = roles.Select
                (x =>
                    new RoleGroupV2
                    {
                        ID = x.RoleType == RoleType.Currency ? 0 :
                        (x.RoleType == RoleType.MallGroup ? x.MallGroupID : x.MallID),

                        RoleType = x.RoleType
                    }
                )
                .Distinct(y => y.ID)
                .OrderBy(y => y.ID)
                .ToList();

            var groupids = roleGroup.Where(x => x.RoleType == RoleType.MallGroup && x.ID.HasValue).Select(x => x.ID.Value).ToList();
            var mallids = roleGroup.Where(x => x.RoleType == RoleType.Mall && x.ID.HasValue).Select(x => x.ID.Value).ToList();

            var groups = spMallBiz.GetMallGroupListByIDList(groupids).ToDictionary(x => x.ID, x => x.Name);
            var malls = spMallBiz.GetMallListByIDList(mallids).ToDictionary(x => x.ID, x => x.Name);

            roleGroup.ForEach(x =>
            {
                if (x.RoleType == RoleType.Currency)
                {
                    x.Name = "通用角色组";
                    x.roles = roles.Where(y => y.RoleType == RoleType.Currency).Select(role => role).ToList();
                }
                if (x.RoleType == RoleType.MallGroup)
                {
                    x.Name = "集团角色组：[" + x.ID + "]" + groups[x.ID.Value];
                    x.roles = roles.Where(y => y.RoleType == RoleType.MallGroup && y.MallGroupID == x.ID).Select(role => role).ToList();
                }
                if (x.RoleType == RoleType.Mall)
                {
                    x.Name = "商场角色组：[" + x.ID + "]" + malls[x.ID.Value];
                    x.roles = roles.Where(y => y.RoleType == RoleType.Mall && y.MallID == x.ID).Select(role => role).ToList();
                }
            });
            return roleGroup;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="postData">数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserEdit)]
        public JsonResult PostEdit(string postData)
        {
            var isdeclare = 0;
            bool success = false;
            string err = "错误，操作失败！";
            if (string.IsNullOrWhiteSpace(postData))
            {
                return Json(new { success = success, err, isDeclare = 1 });
            }
            CMSUserSModel suser = JsonConvert.DeserializeObject<CMSUserSModel>(postData, settings);
            CMSUser user = JsonConvert.DeserializeObject<CMSUser>(postData, settings);

            #region 用户类型判断            

            if (user.IdentityType == CMSUserType.MallUser)
            {
                if (user.MallIDList == null || user.MallIDList.Count != 1)
                {
                    return Json(new { success = success, err = "单商场用户不能选择多个商场", isDeclare = 1 });
                }
            }
            else if (user.IdentityType == CMSUserType.GroupShopUser)
            {
                if (user.MallIDList == null || user.MallIDList.Count != 1)
                {
                    return Json(new { success = success, err = "连锁商户用户不能选择多个商场", isDeclare = 1 });
                }
            }
            else if (user.IdentityType == CMSUserType.ShopUser)
            {
                if (user.MallIDList == null || user.MallIDList.Count != 1)
                {
                    return Json(new { success = success, err = "单商家用户不能选择多个商场", isDeclare = 1 });
                }
                if (user.ShopIDList == null || user.ShopIDList.Count != 1)
                {
                    return Json(new { success = success, err = "单商家用户不能选择多个商家", isDeclare = 1 });
                }
            }

            #endregion

            #region 正常流程操作
            var clearToken = false;

            if (user.ID < 1)
            {
                #region 新增 
                if (string.IsNullOrEmpty(user.Name))
                {
                    err = "账号不能为空！";
                    isdeclare = 1;
                }
                else if (user.IdentityType == CMSUserType.SupplierUser)
                {
                    err = "不能新增供应商类型用户！";
                    isdeclare = 1;
                }
                else if (userBiz.UserIsExists(user.Name))
                {
                    err = "账号名已存在，请更换账号名";
                    isdeclare = 1;
                }
                else
                {
                    if (currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.GroupShopUser)
                    {
                        if (user.IdentityType == CMSUserType.ShopUser || user.IdentityType == CMSUserType.GroupShopUser)
                        {
                            user.MallIDList = currentUser.MallIDList;
                        }
                    }
                    if (user.IdentityType == CMSUserType.GroupMallUser || user.IdentityType == CMSUserType.MallUser || user.IdentityType == CMSUserType.OperatingUser)
                    {
                        user.ShopIDList = new List<long>();
                    }
                    if (user.IdentityType == CMSUserType.InnerUser)
                    {
                        user.ShopIDList = new List<long>();
                        user.MallIDList = new List<long>();
                    }
                    // 修改成，非集团用户，集团信息通过接口设置
                    //if (user.MallIDList != null && user.MallIDList.Count > 0 && (user.GroupIDList == null || user.GroupIDList.Count == 0 || user.SubGroupIDList == null || user.SubGroupIDList.Count == 0))
                    if (user.MallIDList != null && user.MallIDList.Count > 0 && (user.IdentityType != CMSUserType.MallGroupUser || (user.GroupIDList == null || user.GroupIDList.Count == 0) || (user.SubGroupIDList == null || user.SubGroupIDList.Count == 0)))
                    {
                        // 商场id转化集团子集团id
                        var mallGroupLevel = spMallBiz.GetMallGroupLevel(user.MallIDList);
                        var groupID = mallGroupLevel.Where(x => x.ID != null && x.Level == 1).Select(x => x.ID.Value).ToList();
                        var subGroupID = mallGroupLevel.Where(x => x.ID != null && x.Level == 2).Select(x => x.ID.Value).ToList();
                        user.GroupIDList = groupID;
                        user.SubGroupIDList = subGroupID;
                    }
                    var _userPwd = user.Password;
                    user.Password = CommomBLL.GetPassword(user.Password);
                    user.Createtime = DateTime.Now;
                    user.Creator = currentUser.Name;
                    user.CreatorID = currentUser.ID;
                    user.IsActivation = 1;
                    user.Flag = 1;
                    user.ModifyPasswordTime = DateTime.Now;

                    //剔除不符合要求的角色，暂时拿掉这个过滤，后面再说
                    //user.RoleIDList = FilterRoles(user);

                    success = userBiz.UserAdd(user);

                    #region 新增数据权限
                    if (success && suser.DataPermission != null)
                    {
                        DataPermission userDataPermission = new DataPermission
                        {
                            RefID = user.ID,
                            RefType = 1,
                            IsDataControl = suser.DataPermission.IsDataControl,
                            DataControlList = suser.DataPermission.DataControlList,
                            IsControlQuery = suser.DataPermission.IsControlQuery,
                            IsControlExport = suser.DataPermission.IsControlExport,
                            DataControlByMonth = suser.DataPermission.DataControlByMonth,
                            IsSensitiveFieldControl = suser.DataPermission.IsSensitiveFieldControl,
                            IsSensitiveFieldExport = suser.DataPermission.IsSensitiveFieldExport,
                            IsSensitiveFieldQuery = suser.DataPermission.IsSensitiveFieldQuery,
                            SensitiveFieldList = suser.DataPermission.SensitiveFieldList,
                        };
                        userDataPermission.Updator = userDataPermission.Creator = currentUser.Name;
                        userDataPermission.UpdateTime = userDataPermission.Createtime = DateTime.Now;
                        userDataPermission.UpdatorID = userDataPermission.CreatorID = currentUser.ID;
                        userBiz.AddDataPermission(userDataPermission);
                    }
                    #endregion


                    #region 普通开户商户账号不再提供开户二维码功能。因无法取得明文密码
                    //把新增的商家类型的数据增加数据记录用于打印激活码
                    //if (user.IdentityType == CMSUserType.ShopUser)
                    //{
                    //    OpenUser openUser = new OpenUser();
                    //    openUser.ID = user.ID;
                    //    openUser.GUID = Mc.Util.GUDIHelper.GetBy32();
                    //    openUser.MallID = user.MallIDList[0];
                    //    if (user.ShopIDList.Count > 0)
                    //    {
                    //        var shopEn = spMallBiz.GetShopByID(id: user.ShopIDList[0]);
                    //        if (shopEn != null)
                    //        {
                    //            openUser.Name = shopEn.Name;
                    //        }
                    //    }
                    //    //openUser.UserID = user.ID;
                    //    openUser.UserName = user.Name;
                    //    openUser.UserPwd = _userPwd;
                    //    openUseBiz.Insert_Async(openUser);
                    //} 
                    #endregion

                }
                #endregion 
            }
            else
            {
                var oUser = userBiz.GetMPUser(user.ID);
                try
                {
                    // 判断是否又编辑权限 异常不影响主逻辑
                    if (!HaveEditPermission(currentUser, oUser))
                    {
                        return Json(new { success = false, err = "没有权限", isDeclare = isdeclare });
                    }
                }
                catch { }
                #region 修改
                if (oUser == null)
                {
                    err = "参数错误，不存在该用户";
                }
                else if (oUser.IdentityType == CMSUserType.SupplierUser && user.IdentityType != CMSUserType.SupplierUser)
                {
                    err = "不能把供应商用户更改为其他类型用户";
                }
                else if (oUser.IdentityType != CMSUserType.SupplierUser && user.IdentityType == CMSUserType.SupplierUser)
                {
                    err = "不能把其他类型用户更改为供应商用户";
                }
                else
                {
                    if (!string.IsNullOrEmpty(user.Password))
                    {
                        oUser.Password = user.Password.Substring(8, 16).ToUpper();
                        oUser.ModifyPasswordTime = DateTime.Now;
                        var repeat = CheckPasswordRepeat2(oUser, oUser.Password);
                        if (repeat)
                        {
                            return Json(new { success = false, err = "修改密码不能与之前五次密码重复", isDeclare = 1 });
                        }
                        oUser.Flag = 1;
                        clearToken = true;
                    }
                    oUser.Avatar = user.Avatar;
                    oUser.City = user.City;
                    oUser.Company = user.Company;

                    if (currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.GroupShopUser)
                    {
                        if (user.IdentityType == CMSUserType.ShopUser || user.IdentityType == CMSUserType.GroupShopUser)
                        {
                            oUser.MallIDList = currentUser.MallIDList;
                        }
                    }
                    else
                    {
                        oUser.MallIDList = user.MallIDList;
                    }

                    if (user.MallIDList != null && user.MallIDList.Count > 0)
                    {
                        // 非集团类型根据查的结果
                        // 集团类型，传值的时候用传值，没传值用查的结果
                        if (user.IdentityType != CMSUserType.MallGroupUser || (user.GroupIDList != null || user.GroupIDList.Count > 0) || (user.SubGroupIDList != null || user.SubGroupIDList.Count > 0))
                        {
                            var mallGroupLevel = spMallBiz.GetMallGroupLevel(user.MallIDList);
                            var groupID = mallGroupLevel.Where(x => x.ID != null && x.Level == 1).Select(x => x.ID.Value).ToList();
                            var subGroupID = mallGroupLevel.Where(x => x.ID != null && x.Level == 2).Select(x => x.ID.Value).ToList();
                            oUser.GroupIDList = groupID;
                            oUser.SubGroupIDList = subGroupID;
                        }
                        else
                        {
                            oUser.GroupIDList = user.GroupIDList;
                            oUser.SubGroupIDList = user.SubGroupIDList;
                        }
                    }

                    oUser.ShopIDList = user.ShopIDList;

                    if (user.IdentityType == CMSUserType.InnerUser)
                    {
                        oUser.MallIDList = new List<long>();
                        oUser.ShopIDList = new List<long>();
                    }
                    else if (user.IdentityType == CMSUserType.GroupMallUser || user.IdentityType == CMSUserType.MallUser || user.IdentityType == CMSUserType.OperatingUser)
                    {
                        oUser.ShopIDList = new List<long>();
                    }
                    oUser.IdentityType = user.IdentityType;
                    oUser.Mobile = user.Mobile;
                    oUser.SiteType = user.SiteType;
                    oUser.NickName = user.NickName;
                    oUser.RealName = user.RealName;
                    oUser.RoleIDList = user.RoleIDList;
                    oUser.Email = user.Email;
                    oUser.UpdatorID = currentUser.ID;
                    oUser.Updator = currentUser.Name;
                    oUser.UpdateTime = DateTime.Now;
                    if (currentUser.RoleIDList != null && currentUser.RoleIDList.Contains(1))
                    {
                        oUser.PayType = user.PayType;
                    }
                    user = oUser;

                    //剔除不符合要求的角色，暂时拿掉这个过滤，后面再说
                    //user.RoleIDList = FilterRoles(user);

                    success = userBiz.ModifyMpUser(oUser);

                    #region 更新数据权限

                    if (success)
                    {
                        if (suser.DataPermission == null)
                        {
                            userBiz.ClearDataPermission(oUser.ID);
                        }
                        else
                        {
                            DataPermission userDataPermission = new DataPermission
                            {
                                RefID = user.ID,
                                RefType = 1,
                                IsDataControl = suser.DataPermission.IsDataControl,
                                DataControlList = suser.DataPermission.DataControlList,
                                IsControlQuery = suser.DataPermission.IsControlQuery,
                                IsControlExport = suser.DataPermission.IsControlExport,
                                DataControlByMonth = suser.DataPermission.DataControlByMonth,
                                IsSensitiveFieldControl = suser.DataPermission.IsSensitiveFieldControl,
                                IsSensitiveFieldExport = suser.DataPermission.IsSensitiveFieldExport,
                                IsSensitiveFieldQuery = suser.DataPermission.IsSensitiveFieldQuery,
                                SensitiveFieldList = suser.DataPermission.SensitiveFieldList,
                            };
                            userDataPermission.Updator = currentUser.Name;
                            userDataPermission.UpdateTime = DateTime.Now;
                            userDataPermission.UpdatorID = currentUser.ID;
                            userBiz.UpdateDataPermission(userDataPermission);
                        }
                    }
                    #endregion


                }
                #endregion 
            }

            #endregion

            #region 同步更新组织架构关系(运营、集团、多商场用户且集团和商场不能为空)
            if (user.MallIDList != null && user.MallIDList.Count > 0 && user.GroupIDList != null && user.GroupIDList.Count > 0 &&
                (user.IdentityType == CMSUserType.OperatingUser || user.IdentityType == CMSUserType.MallGroupUser || user.IdentityType == CMSUserType.GroupMallUser))
            {
                userBiz.UpdateUserOrganization(user);
            }
            #endregion
            #region 修改密码清除用户Token
            if (clearToken)
            {
                authTokenBiz.ClearAuthToken(string.Empty, user.ID);
                userBiz.ClearOpenID(user.ID);
            }
            #endregion
            return Json(new { success = success, err = err, isDeclare = isdeclare });
        }

        /// <summary>
        /// 校验密码历史重复
        /// </summary>
        /// <param name="password">md5密码</param>
        /// <returns>true 为重复  false为不重复</returns>
        private bool CheckPasswordRepeat2(CMSUser user, string password)
        {
            //修改密码不能与之前五次密码重复;
            if (user.PasswordHistory == null) user.PasswordHistory = new List<string>();
            if (user.PasswordHistory.Contains(password))
            {
                return true;
            }
            else if (user.PasswordHistory.Count < 5)
            {
                user.PasswordHistory.Add(password);
            }
            else
            {
                //去掉第一个历史密码，添加当前密码为最后一个历史密码
                user.PasswordHistory.RemoveAt(0);
                user.PasswordHistory.Add(password);
            }
            return false;
        }

        public JsonResult CheckPasswordRepeat(long? uid, string pwd)
        {
            if (uid == null)
            {
                uid = currentUser.ID;
            }
            if (!string.IsNullOrEmpty(pwd))
            {
                pwd = CommomBLL.GetPassword(pwd);
            }
            var user = userBiz.GetMPUser(uid.Value);
            var repeat = false;
            if (user.PasswordHistory == null)
            {
                repeat = false;
            }
            else if (user.PasswordHistory.Contains(pwd))
            {
                repeat = true;
            };
            return Json(new { m = 1, d = repeat });
        }
        /// <summary>
        /// 获取密码规则关键字
        /// </summary>
        /// <returns></returns>
        public JsonResult GetPasswordKey()
        {
            var cu = currentUser;
            var result = basicDataBiz.GetBasicDataByCode("26");
            var passwordKey = new List<string>();
            if (result != null && result.Count > 0)
            {
                passwordKey = result.Select(x => x.Name).Distinct().ToList();
            }

            return Json(new { m = 1, d = passwordKey });

        }

        #endregion

        #region 列表
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserList)]
        public ActionResult List()
        {
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.SupplierUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            else
            {
                //待选城市列表
                var cityList = new List<string>();
                if (currentUser.IdentityType == CMSUserType.InnerUser)
                    cityList = spMallBiz.GetRegionList().Select(o => o.Name).ToList();
                else if (!string.IsNullOrEmpty(currentUser.City))
                    cityList = currentUser.City.Split(',').ToList();

                var mallList = new List<Mall.GeneralEntity.Mall>();
                if (currentUser.MallIDList.Count > 0)
                {
                    List<Mall.GeneralEntity.Mall> mallNameList = spMallBiz.GetMallListByIDList(currentUser.MallIDList);
                    mallNameList.ForEach(x =>
                    {
                        mallList.Add(new Mall.GeneralEntity.Mall() { ID = x.ID, Name = x.Name });
                    });
                }
                //待选商家列表
                var shopList = new List<Mall.GeneralEntity.Shop>();
                if ((currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser) && currentUser.ShopIDList.Count > 0)
                {
                    var mallNameList = spMallBiz.GetShopListByIDList(currentUser.ShopIDList);
                    mallNameList.ForEach(x =>
                    {
                        shopList.Add(new Mall.GeneralEntity.Shop() { ID = x.ID, Name = x.Name });
                    });
                }
                ViewBag.MallEntityList = mallList;
                ViewBag.ShopEntityList = shopList;
                ViewBag.cityList = cityList;
                return View();
            }
        }
        /// <summary>
        /// 列表显示
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="shopid">商家ID</param>
        /// <param name="city">城市</param>
        /// <param name="company"></param>
        /// <param name="status"></param>
        /// <param name="keywords"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserList)]
        public ActionResult ListView(long? mid, long? sid, string city, string company, int? status, int? flag, string keywords, Enum.CMSUserType? selIdentityType, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            var mallid = mid;
            long count = 0;
            ContractModel.CMSUserSModel currentUser = ViewBag.user ?? new ContractModel.CMSUserSModel();//当前登录用户
            List<long> msid = new List<long>();
            if (currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.GroupMallUser || currentUser.IdentityType == CMSUserType.OperatingUser || currentUser.IdentityType == CMSUserType.MallGroupUser)
            {
                if (currentUser.MallIDList != null && currentUser.MallIDList.Count > 0)
                {
                    msid = currentUser.MallIDList;
                    if (mid != null && mid.Value > 0 && !msid.Any(x => x == mid.Value))
                    {
                        return View();
                    }
                }

            }
            else if (currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.GroupShopUser)
            {
                if (currentUser.ShopIDList != null && currentUser.ShopIDList.Count > 0)
                {
                    msid = currentUser.ShopIDList;
                    if (sid != null && sid.Value > 0 && !msid.Any(x => x == sid.Value))
                    {
                        return View();
                    }
                }

            }


            //获取用户可查看的用户类型类型
            var typeList = CommomBLL.GetUserTypeList(currentUser.IdentityType);

            //var list = userBiz.GetMPUserList(out count, mallID: mallid, shopID: sid, company: company, city: city, status: status, keword: keywords,typeList:typeList, pageIndex: pageIndex, pageSize: pageSize, ctype: currentUser.IdentityType, msid: msid,selIdentityType: selIdentityType);
            var list = userBiz.GetMPUserList1(out count, mallID: mallid, shopID: sid, status: status, flag: flag, keywords: keywords, typeList: typeList, selIdentityType: selIdentityType, msid: msid, ctype: currentUser.IdentityType, isPadding: true, pageIndex: pageIndex, pageSize: pageSize);
            // 隐私处理
            if (list?.Count > 0)
            {
                var cmsUser = currentUser;
                // 隐私数据处理
                bool isNickName = false;
                if (cmsUser.ID > 0
                    && cmsUser.DataPermission != null
                    && cmsUser.DataPermission.IsSensitiveFieldControl
                    && cmsUser.DataPermission.IsSensitiveFieldQuery
                    && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
                {
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("NickName"))
                    {
                        isNickName = true;
                    }
                }
                if (isNickName)
                {
                    list.ForEach(item =>
                    {
                        item.NickName = CommomBLL.ReplaceWithSpecialChars(item.NickName, 1, 0, isReplace: true);
                    });
                }
            }
            ViewBag.list = list;

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            var roleList = new List<Role>();

            var mallList = new List<Mall.GeneralEntity.Mall>();
            var shopList = new List<Mall.GeneralEntity.Shop>();
            //查询所有角色
            if (list != null && list.Count > 0)
            {
                var roleIDList = new List<long>();
                foreach (var item in list)
                {
                    if (item.RoleIDList != null && item.RoleIDList.Count > 0)
                    {
                        roleIDList.AddRange(item.RoleIDList);
                    }
                }
                roleList = userBiz.GetRoleByIDList(out count, roleIDList);

                //商场、商家ID集合
                var mallIDList = new List<long>();
                var shopIDList = new List<long>();
                //获取商场ID集合
                foreach (var item in list)
                {
                    if (item.MallIDList != null && item.MallIDList.Count > 0)
                    {
                        mallIDList.AddRange(item.MallIDList);
                    }
                    if (item.ShopIDList != null && item.ShopIDList.Count > 0)
                    {
                        shopIDList.AddRange(item.ShopIDList);
                    }
                }

                if (mallIDList.Count > 0)
                {
                    mallList = spMallBiz.GetAllMallListByIDList(mallIDList);
                }
                if (shopIDList.Count > 0)
                {
                    shopList = spMallBiz.GetShopListByIDList(shopIDList);
                }

            }

            ViewBag.mallList = mallList;
            ViewBag.shopList = shopList;
            
            ViewBag.roleList = roleList;

            var freezMallIDList = new List<long>();
            foreach (var mall in mallList)
            {
                if (mall.Status!=Mall.Enum.Status.Normal)
                {
                    freezMallIDList.Add(mall.ID);
                }
            }
            ViewBag.freezMallIDList = freezMallIDList;

            return View();
        }

        /// <summary>
        /// 导出商场会员列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserList)]
        public ActionResult ExportUserListView(long? mid, long? sid, string city, string company, int? status, int? flag, string keywords, string jsFunc, Enum.CMSUserType? selIdentityType)
        {
            long count = 0;
            ContractModel.CMSUserSModel currentUser = ViewBag.user ?? new ContractModel.CMSUserSModel();//当前登录用户
            List<long> msid = new List<long>();
            if (currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.GroupMallUser || currentUser.IdentityType == CMSUserType.MallGroupUser || currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                if (currentUser.MallIDList != null && currentUser.MallIDList.Count > 0)
                {
                    msid = currentUser.MallIDList;
                    if (mid != null && mid.Value > 0 && !msid.Any(x => x == mid.Value))
                    {
                        return null;
                    }
                }
            }
            else if (currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.GroupShopUser)
            {
                if (currentUser.ShopIDList != null && currentUser.ShopIDList.Count > 0)
                {
                    msid = currentUser.ShopIDList;
                    if (sid != null && sid.Value > 0 && !msid.Any(x => x == sid.Value))
                    {
                        return null;
                    }
                }
            }

            //获取用户可查看的用户类型类型
            var typeList = CommomBLL.GetUserTypeList(currentUser.IdentityType);

            //var list1 = userBiz.GetMPUserList(out count, mallID: mid, shopID: sid, company: company, city: city, status: status, keword: keywords, typeList: typeList, pageIndex: 1, pageSize: int.MaxValue, ctype: currentUser.IdentityType, msid: msid);
            var list = userBiz.GetMPUserList1(out count, mallID: mid, shopID: sid, status: status, flag: flag, keywords: keywords, typeList: typeList, selIdentityType: selIdentityType, msid: msid, ctype: currentUser.IdentityType, pageIndex: 1, pageSize: int.MaxValue);

            var roleList = new List<Role>();

            var mallList = new List<Mall.GeneralEntity.Mall>();
            var shopList = new List<Mall.GeneralEntity.Shop>();
            //查询所有角色
            if (list != null && list.Count > 0)
            {
                var roleIDList = new List<long>();
                foreach (var item in list)
                {
                    if (item.RoleIDList != null && item.RoleIDList.Count > 0)
                    {
                        roleIDList.AddRange(item.RoleIDList);
                    }
                }
                roleList = userBiz.GetRoleByIDList(out count, roleIDList);


                //商场、商家ID集合
                var mallIDList = new List<long>();
                var shopIDList = new List<long>();
                //获取商场ID集合
                foreach (var item in list)
                {
                    if (item.MallIDList != null)
                    {
                        mallIDList.AddRange(item.MallIDList);
                    }
                    if (item.ShopIDList != null)
                    {
                        shopIDList.AddRange(item.ShopIDList);
                    }
                }

                if (mallIDList.Count > 0)
                {
                    mallList = spMallBiz.GetMallListByIDList(mallIDList);
                }
                if (shopIDList.Count > 0)
                {
                    shopList = spMallBiz.GetShopListByIDList(shopIDList);
                }
            }

            if (list != null && list.Count() > 0)
            {
                string strName = string.Format("账号信息表{0}_{1}.xls", new Random().Next(99), DateTime.Now.ToString("M月dd日"));
                string strPath = Server.MapPath(string.Format("~/Temp/{0}", strName));
                System.IO.File.Copy(Server.MapPath("~/Templet/商场账号信息列表模板.xls"), strPath, true);

                Mallcoo.Core.Excel.ExcelHelper.WriteExcelByDataTable(strPath, GetAccountExcelDataTable(list, mallList, shopList, roleList, currentUser), "账号信息$");

                return File(strPath, "application/vnd.ms-excel", strName);
            }
            else
            {
                return null;
            }
        }

        #endregion

        #region 用户信息
        /// <summary>
        /// 用户个人信息
        /// </summary>
        /// <returns></returns>
        public ActionResult Info()
        {
            return View();
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <returns></returns>
        public ActionResult Password()
        {
            ViewBag.Name = currentUser.Name;
            return View();
        }

        /// <summary>
        /// 修改昵称、图片
        /// </summary>
        /// <param name="nickName"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SetNickName(string nickName, string avatar)
        {
            bool success = false;
            string err = string.Empty;

            success = userBiz.ModifyNickName(currentUser.ID, nickName, avatar);

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 保存修改密码
        /// </summary>
        /// <param name="oldPwd"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult PostPassword(string oldPwd, string pwd)
        {
            bool success = false;
            var modifyUser = userBiz.GetMPUser(currentUser.ID);
            var oldMd5 = CommomBLL.GetPassword(oldPwd);
            if (modifyUser.Password.Equals(oldMd5))
            {
                var newPwd = CommomBLL.GetPassword(pwd);
                var repeart = CheckPasswordRepeat2(modifyUser, newPwd);
                if (repeart)
                {
                    return Json(new { success = false, err = "修改密码不能与之前五次密码重复" });
                }
                userBiz.ModifyPassWord(currentUser.ID, oldMd5, newPwd, modifyUser.PasswordHistory, currentUser.Name);
                //清除用户登录状态
                string token = System.Web.HttpContext.Current.User.Identity.Name;
                if (string.IsNullOrEmpty(token))
                {
                    token = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();
                }
                if (!string.IsNullOrEmpty(token))
                {
                    authTokenBiz.ClearAuthToken(token);
                    AuthService.Client.HttpContextData.CMSUser = null;
                    userBiz.ClearOpenID(modifyUser.ID);
                }
                FormsAuthentication.SignOut();
                CommomBLL.RemoveSessionInCookie(ControllerContext.HttpContext);
                return Json(new { success = true, err = "" });
            }
            else
            {
                return Json(new { success = success, err = "旧密码错误，请重新输入" });
            }
        }

        /// <summary>
        /// 修改账号状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CMSUserEdit)]
        public JsonResult UpdateStatus(int userID, int status)
        {
            bool success = false;
            string err = "错误，操作失败！";

            if ((status > -2 && status < 2))
            {
                var user = userBiz.GetMPUser(userID);

                if (user != null)
                {
                    //查询当前用户名称是否存在
                    if (status == 1 && userBiz.ModifyUserIsExists(userId: userID, name: user.Name))
                    {
                        err = "用户名称已存在！";
                        return Json(new { success = success, err = err });
                    }
                    if (user.ID == 1)
                    {
                        err = "无权操作该用户";
                    }
                    if (user.Status == 0 && user.Flag == 3)
                    {
                        err = "当前账号密码强度较低或存在泄露的风险。请修改密码后，再解除冻结。";
                    }
                    else if (CheckCMSUserPermission(user))
                    {
                        success = userBiz.ModifyUserStatus(userID, status, updatorId: Identity.CMSUser.ID, updator: Identity.CMSUser.Name);

                        //同步删除第三方用户信息
                        if (status == -1)
                        {
                            try
                            {
                                MC.MPUser.IAuth.Client.APIClient.GetInstance.DeleteThirdUser(new MPUser.IAuth.API.ContractModel.DTO.API.V1.ThirdUser.Param.DeleteUserParam
                                {
                                    CMSUserID = user.ID,
                                    UpdateID = Identity.CMSUser.ID,
                                    UpdateName = Identity.CMSUser.RealName
                                });
                            }
                            catch
                            {
                            }
                        }
                    }
                    else
                    {
                        err = "无权操作该用户";
                    }
                }
            }

            return Json(new { success = success, err = err });
        }


        #endregion

        public DataTable GetAccountExcelDataTable(IEnumerable<CMSUser> mallUserList, List<Mall.GeneralEntity.Mall> mallList, List<Mall.GeneralEntity.Shop> shopList, List<Role> roleList, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("编号", typeof(string));
            dt.Columns.Add("账户", typeof(string));
            dt.Columns.Add("昵称", typeof(string));
            dt.Columns.Add("用户类型", typeof(string));
            dt.Columns.Add("商场权限", typeof(string));
            dt.Columns.Add("店铺权限", typeof(string));
            dt.Columns.Add("功能角色", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            dt.Columns.Add("是否存在安全风险", typeof(string));
            dt.Columns.Add("创建时间", typeof(string));
            dt.Columns.Add("上次登录时间", typeof(string));
            dt.Columns.Add("邮箱", typeof(string));
            dt.Columns.Add("手机号", typeof(string));

            if (mallUserList != null)
            {
                // 隐私数据处理
                bool isSMobile = false;
                bool isSEmail = false;
                bool isNickName = false;
                if (cmsUser.ID > 0
                    && cmsUser.DataPermission != null
                    && cmsUser.DataPermission.IsSensitiveFieldControl
                    && cmsUser.DataPermission.IsSensitiveFieldExport
                    && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
                {
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                    {
                        isSMobile = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                    {
                        isSEmail = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("NickName"))
                    {
                        isNickName = true;
                    }
                }
                foreach (var mallUser in mallUserList)
                {
                    #region 计算

                    var _roleName = "";
                    if (mallUser.RoleIDList != null && mallUser.RoleIDList.Count > 0)
                    {
                        var roleEntityList = roleList.FindAll(x => mallUser.RoleIDList.Contains(x.ID));
                        var nameList = roleEntityList.Select(o => o.Name).ToList();
                        nameList.ForEach(m =>
                        {
                            if (_roleName == "")
                                _roleName = m;
                            else
                                _roleName += "," + m;
                        });
                    }

                    var _mallName = ""; var _shopName = "";
                    if (mallUser.MallIDList != null && mallUser.MallIDList.Count > 0)
                    {
                        var getMallList = mallList.FindAll(x => mallUser.MallIDList.Contains(x.ID));
                        if (getMallList != null && getMallList.Count > 0)
                        {
                            var nameList = getMallList.Select(o => o.Name).ToList();
                            nameList.ForEach(m =>
                            {
                                if (_mallName == "")
                                    _mallName = m;
                                else
                                    _mallName += "," + m;
                            });
                        }
                    }

                    if (shopList != null && shopList.Count > 0 && mallUser.ShopIDList != null && mallUser.ShopIDList.Count > 0)
                    {
                        var getShopList = shopList.FindAll(x => mallUser.ShopIDList.Contains(x.ID));
                        if (getShopList != null && getShopList.Count > 0)
                        {
                            var nameList = getShopList.Select(o => o.Name).ToList();
                            nameList.ForEach(m =>
                            {
                                if (_shopName == "")
                                    _shopName = m;
                                else
                                    _shopName += "," + m;
                            });
                        }
                    }
                    #endregion
                    DataRow dr = dt.NewRow();

                    dr["编号"] = mallUser.ID;
                    dr["账户"] = mallUser.Name;
                    dr["昵称"] = isNickName ? CommomBLL.ReplaceWithSpecialChars(mallUser.NickName, 1, 0, isReplace: true) : mallUser.NickName;
                    dr["用户类型"] = CommomBLL.GetUserType(mallUser.IdentityType);
                    dr["商场权限"] = _mallName;
                    dr["店铺权限"] = _shopName;
                    dr["功能角色"] = _roleName;
                    dr["状态"] = mallUser.IsActivation == 1 ? "未激活" : DataDict.StatusDict[(Status)(mallUser.Status)];
                    dr["是否存在安全风险"] = mallUser.Flag == 3 ? "是" : "否";
                    dr["创建时间"] = mallUser.Createtime.ToLocalTime().ToString();
                    dr["上次登录时间"] = mallUser.LastLoginTime.HasValue ? mallUser.LastLoginTime.Value.ToLocalTime().ToString() : "--";
                    if (isSEmail && !string.IsNullOrEmpty(mallUser.Email))
                    {
                        var emailIndex = mallUser.Email.LastIndexOf("@");
                        var endEmailIndex = 0;
                        if (emailIndex != -1)
                        {
                            endEmailIndex = mallUser.Email.Length - emailIndex;
                        }
                        dr["邮箱"] = CommomBLL.ReplaceWithSpecialChars(mallUser.Email, 3, endEmailIndex, isReplace: true);
                    }
                    else
                    {
                        dr["邮箱"] = mallUser.Email;
                    }
                    dr["手机号"] = isSMobile ? CommomBLL.ReplaceWithSpecialChars(mallUser.Mobile, 3, 4, isReplace: true) : mallUser.Mobile;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #region 弱口令
        /*
        [CheckPermission(PermissionList.WeakPasswordUserList)]
        public ActionResult WeakPasswordUserList()
        {
            //待选城市列表
            var cityList = new List<string>();
            if (currentUser.IdentityType == CMSUserType.InnerUser)
                cityList = spMallBiz.GetRegionList().Select(o => o.Name).ToList();
            else if (!string.IsNullOrEmpty(currentUser.City))
                cityList = currentUser.City.Split(',').ToList();

            ViewBag.cityList = cityList;

            return View();
        }


        /// <summary>
        /// 弱口令的用户列表
        /// </summary>
        /// <returns></returns>
        public ActionResult WeakPasswordUserListView(long? mallID, long? shopID, string city, string company, int? status, string keywords, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            long count = 0;
            #region 筛选出弱口令
            List<Mc.Mall.Entity.WeakPassword> weakList = userBiz.GetWeakPasWordList();
            #endregion
            var list = userBiz.GetMPUserList(out count, mallID, shopID, company, city, status, keywords, weakList, pageIndex, pageSize);
            //var list = userBiz.GetMPUserList(out count, mallID: mallID, shopID: shopID, company: company, city: city, status: status, keword: keywords, weakList: weakList, pageIndex: pageIndex, pageSize: pageSize);
            ViewBag.list = list;

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            var roleList = new List<Role>();

            var mallList = new List<Mc.MPUserIdentity.Entity.Mall>();
            var shopList = new List<Shop>();
            //查询所有角色
            if (list != null && list.Count > 0)
            {
                var roleIDList = new List<long>();
                foreach (var item in list)
                {
                    if (item.RoleIDList != null && item.RoleIDList.Count > 0)
                    {
                        roleIDList.AddRange(item.RoleIDList);
                    }
                }
                roleList = userBiz.GetRoleByIDList(out count, roleIDList);

                //商场、商家ID集合
                var mallIDList = new List<long>();
                var shopIDList = new List<long>();
                //获取商场ID集合
                foreach (var item in list)
                {
                    mallIDList.AddRange(item.MallIDList);
                    shopIDList.AddRange(item.ShopIDList);
                }

                if (mallIDList.Count > 0)
                {
                    mallList = spMallBiz.GetMallListByIDList(mallIDList);
                }
                if (shopIDList.Count > 0)
                {
                    shopList = spMallBiz.GetShopListByIDList(shopIDList);
                }
            }

            ViewBag.mallList = mallList;
            ViewBag.shopList = shopList;
            ViewBag.roleList = roleList;


            return View();
        }

        #region 导出弱口令
        /// <summary>
        /// 导出商场会员列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportListView)]
        public ActionResult ExportListView(long? mallID, long? shopID, string city, string company, int? status, string keywords, string jsFunc)
        {
            long count = 0;
            #region 筛选出弱口令
            var weakList = userBiz.GetWeakPasWordList();
            #endregion
            var list = userBiz.GetMPUserList(out count, mallID, shopID, company, city, status, keywords, weakList, 1, int.MaxValue, false);

            var roleList = new List<Role>();

            var mallList = new List<Mc.MPUserIdentity.Entity.Mall>();
            var shopList = new List<Shop>();
            //查询所有角色
            if (list != null && list.Count > 0)
            {
                var roleIDList = new List<long>();
                foreach (var item in list)
                {
                    if (item.RoleIDList != null && item.RoleIDList.Count > 0)
                    {
                        roleIDList.AddRange(item.RoleIDList);
                    }
                }
                roleList = userBiz.GetRoleByIDList(out count, roleIDList);

                //商场、商家ID集合
                var mallIDList = new List<long>();
                var shopIDList = new List<long>();
                //获取商场ID集合
                foreach (var item in list)
                {
                    mallIDList.AddRange(item.MallIDList);
                    shopIDList.AddRange(item.ShopIDList);
                }

                if (mallIDList.Count > 0)
                {
                    mallList = spMallBiz.GetMallListByIDList(mallIDList);
                }
                if (shopIDList.Count > 0)
                {
                    shopList = spMallBiz.GetShopListByIDList(shopIDList);
                }
            }

            if (list != null && list.Count() > 0)
            {
                string strName = string.Format("账号信息表{0}_{1}.xls", new Random().Next(99), DateTime.Now.ToString("M月dd日"));
                string strPath = Server.MapPath(string.Format("~/Temp/{0}", strName));
                if (!System.IO.Directory.Exists(strPath))
                {
                    System.IO.Directory.CreateDirectory(strPath);
                }
                System.IO.File.Copy(Server.MapPath("~/Templet/商场账号信息列表模板.xls"), strPath, true);

                Mallcoo.Core.Excel.ExcelHelper.WriteExcelByDataTable(strPath, GetAccountExcelDataTable(list, mallList, shopList, roleList), "账号信息$");

                return File(strPath, "application/vnd.ms-excel", strName);
            }
            else
            {
                return null;
            }
        }


        #region 强化弱口令
        /// <summary>
        /// 将所有弱口令账号的密码重置为随机强口令
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.StrengthenPwd)]
        public JsonResult StrengthenPwd(long? mallID, long? shopID, string city, string company, int? status, string keywords, string jsFunc)
        {

            bool success = false;
            string err = "错误，操作失败！";

            long count = 0;
            #region 筛选出弱口令
            List<Mc.Mall.Entity.WeakPassword> weakList = userBiz.GetWeakPasWordList();
            #endregion
            var list = userBiz.GetMPUserList(out count, mallID, shopID, company, city, status, keywords, weakList, 1, int.MaxValue);


            //重置所有弱口令
            string newPwd = "";
            foreach (var model in list)
            {
                newPwd = CommomBLL.StrToMd5(Guid.NewGuid().ToString());
                userBiz.ResetPassWord(model.ID, newPwd);
            }

            success = true;
            return Json(new { success = success, err = err });
        }
        #endregion 

        #region 导入
        /// <summary>
        /// 导入弱口令集
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeakPasswordImport)]
        public ActionResult WeakPasswordImport()
        {
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.WeakPasswordImport)]
        public JsonResult WeakPasswordImportDo()
        {
            bool success = false;
            string err = string.Empty;
            var weakList = userBiz.GetWeakPasWordList();
            HttpPostedFileBase upLoadFile = Request.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            string file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            upLoadFile.SaveAs(file);         //保存文件
            DataSet ds = Mallcoo.Core.Excel.ExcelHelper.GetExcelToDataSet(file, false, false);//有两标题行（第二标题行在下面作为数据行略过）
            DataTable dt = null;
            StringBuilder sb = null;
            StringBuilder sbError = new StringBuilder();
            Mc.Mall.Entity.WeakPassword newModel = null;
            List<string> addedList = new List<string>();
            int nI = 2;//行号
            if (ds.Tables.Count > 0)
            {
                dt = ds.Tables["弱口令集$"];
            }
            if (dt == null)
            {
                success = false;
                err = "找不到table[弱口令集]，请检查模板或重新下载模板";
                //清除临时文件
                if (System.IO.File.Exists(file))
                {
                    System.IO.File.Delete(file);
                }
                return Json(new { success = success, err = err });
            }
            foreach (DataRow row in dt.Rows)
            {
                if (nI == 2)//略过第二标题行
                {
                    nI++;
                    continue;
                }

                string weakPwd = row["weakPwd"].ToString();
                //已存在则continue
                if (weakList != null && weakList.Count > 0 && weakList.Count(t => t.WeakPwd == weakPwd) > 0 || addedList.Count(t => t == weakPwd) > 0)
                {
                    nI++;
                    err = "存在重复数据";
                    continue;
                }

                //新增
                newModel = new Mc.Mall.Entity.WeakPassword();
                newModel.WeakPwd = weakPwd;
                newModel.MallcooMD5 = CommomBLL.StrToMd5(weakPwd);
                userBiz.WeakPassInsert(newModel);
                addedList.Add(weakPwd);//刚刚新增过的，用于防止重复
                nI++;
            }

            //清除临时文件
            if (System.IO.File.Exists(file))
            {
                System.IO.File.Delete(file);
            }
            success = true;
            return Json(new { IsSuccess = success, err = err });
        }

        #endregion
    
        */
        #endregion

        #region 查询

        /// <summary>
        /// 增加商家用户
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="roleId">角色iD</param>
        /// <param name="isDefault">是否默认数据(帐号商家ID、密码strValue)</param>
        /// <param name="strValue">密码</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CMSUserEdit)]
        public JsonResult AddShopUser(long mallid = 0, long roleId = 0, bool isDefault = true, string strValue = "123qwe")
        {
            //通过商场ID查询所有正常商户
            if (mallid > 0 && roleId > 0 && currentUser.ID == 7144)
            {
                var mall = spMallBiz.GetMallByID(id: mallid);
                if (mall != null)
                {
                    var shopList = spMallBiz.GetShopList(mallId: mallid, name: "", limit: Int32.MaxValue);
                    if (shopList != null && shopList.Count > 0)
                    {
                        var index = shopList.Count;
                        foreach (var item in shopList)
                        {
                            var password = "";
                            var loginName = "";
                            if (isDefault)
                            {
                                password = strValue;
                                loginName = item.ID + "";
                            }
                            else
                            {
                                var spCode = Mc.MPUserIdentity.PmsnManager.HostWeb.Core.CharSpellCode.GetSpellCode(CnStr: item.Name.Replace(" ", ""));
                                spCode = spCode.ToLower();
                                password = spCode + "1234a";
                                loginName = string.Format("{0}{1}", spCode, item.ID);
                            }
                            var cmsUser = new Mc.MPUserIdentity.Entity.CMSUser();
                            cmsUser.City = mall.City;
                            cmsUser.Company = item.Name;
                            cmsUser.Createtime = DateTime.Now;
                            cmsUser.IdentityType = Mc.MPUserIdentity.Enum.CMSUserType.ShopUser;
                            cmsUser.MallIDList = new List<long>() { mall.ID };
                            cmsUser.MallName = mall.Name;
                            cmsUser.Name = loginName;
                            cmsUser.Password = Mc.MPUserIdentity.PmsnManager.HostWeb.Util.CommomBLL.StrToMd5(password);
                            cmsUser.NickName = item.Name + "管理员";
                            cmsUser.RealName = cmsUser.NickName;
                            cmsUser.ShopIDList = new List<long>() { item.ID };
                            cmsUser.ShopName = item.Name;
                            cmsUser.Status = 1;
                            cmsUser.UpdatorID = 0;
                            cmsUser.Updator = "批量新增";
                            cmsUser.RoleIDList = new List<long>();
                            cmsUser.RoleIDList.Add(roleId);
                            cmsUser.IsActivation = 1;

                            //判断帐号是否已经存在
                            if (!userBiz.UserIsExists(cmsUser.Name))
                            {
                                userBiz.UserAdd(cmsUser);
                            }
                            else
                            {
                                index--;
                            }

                        }
                        return Json(new { mess = "增加商户帐号数量：" + index }, JsonRequestBehavior.DenyGet);
                    }
                    else
                    {
                        return Json(new { mess = "商场下没有正常的商户信息" }, JsonRequestBehavior.DenyGet);
                    }
                }
                else
                {
                    return Json(new { mess = "商场不存在" }, JsonRequestBehavior.DenyGet);
                }
            }
            else
            {
                return Json(new { mess = "参数错误" }, JsonRequestBehavior.DenyGet);
            }

        }


        #endregion

        #region 登录日志列表
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.LoginLogList)]
        public ActionResult LoginLogList()
        {
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.SupplierUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            else
            {
                ViewBag.user = currentUser;
                return View();
            }
        }
        public ActionResult LoginLogSelfList()
        {
            if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.SupplierUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            else
            {
                ViewBag.user = currentUser;
                return View();
            }
        }
        /// <summary>
        /// 列表显示
        /// </summary>
        /// <param name="mallName">商场名称</param>
        /// <param name="userId">登录人id</param>
        /// <param name="userName">登录人名称</param>
        /// <param name="logType">日志类型  1登录  2退出</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LoginLogList)]
        public ActionResult LoginLogListView(long mallId, long userId, string userName, int? logType, DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            var list = logBiz.GetPageList(out count, mallId, userId, userName, null, null, logType, startTime, endTime, pageIndex, pageSize, currentUser.MallIDList);

            ViewBag.list = list;

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 个人日志列表显示
        /// </summary>
        /// <param name="mallName">商场名称</param>
        /// <param name="userId">登录人id</param>
        /// <param name="userName">登录人名称</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LoginLogList)]
        public ActionResult LoginLogSelfListView(DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            var list = logBiz.GetPageList(out count, currentUser.ID, startTime, endTime, pageIndex, pageSize);

            ViewBag.list = list;

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View();
        }

        #endregion

    }
}