using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService
{
    /// <summary>
    /// 用户Service
    /// </summary>
    public class CMSUserService
    {

        #region 仓储
        /// <summary>
        /// 用户信息
        /// </summary>
        MPUserRepo mpUserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }

        /// <summary>
        /// 角色
        /// </summary>
        RoleRepo roleRep
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }
        /// <summary>
        /// 权限
        /// </summary>
        PermissionRepo permissionRep
        {
            get { return RepositoryContainer.Resolve<PermissionRepo>(); }
        }

        /// <summary>
        /// 数据权限
        /// </summary>
        DataPermissionRepo dataDermissionRep
        {
            get { return RepositoryContainer.Resolve<DataPermissionRepo>(); }
        }
        /// <summary>
        /// 基础数据仓储
        /// </summary>
        BasicDataRepo basicDataRepo
        {
            get { return RepositoryContainer.Resolve<BasicDataRepo>(); }
        }
        #endregion

        /// <summary>
        /// 根据用户id和权限名称判断用户是否有该权限
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="permissionName">权限名称</param>
        /// <returns></returns>
        public bool HavePermission(long userID, string permissionName, int? siteID = 0)
        {
            var user = GetValidUserByID(userID);
            return HavePermission(user, permissionName, siteID);
        }

        /// <summary>
        /// 通过权限点名称组查询(传递数组与siteID)
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="permissionNameList"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public List<string> GetByPNameList(long userID, string permissionNameList, int? siteID = 0)
        {
            List<string> returnList = new List<string>();//返回的数据
            var user = GetValidUserByID(userID); //查找用户
            if (user != null)
            {
                var nameList = permissionNameList.Split(',');//传过来的权限点名称
                var list = GetByIDListAndSiteID(user, siteID);//查询用户的所有权限点
                if (list != null)
                {
                    foreach (var item in nameList)
                    {
                        var selModel = list.Find(x => x.Name == item);
                        if (selModel != null)
                        {
                            returnList.Add(item);
                        }
                    }
                }
            }
            return returnList;
        }

        /// <summary>
        /// 修改微信
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="weiXinOpenID">微信</param>
        public void ModifyWeiXinOpenID(long uid, string weiXinOpenID, string lastLoginIP = "")
        {
            mpUserRep.ModifyWeiXinOpenID(uid, weiXinOpenID, lastLoginIP);
        }

        /// <summary>
        /// 查找商场下面所有单商场用户
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="siteID"></param>
        /// <param name="perName"></param>
        /// <returns></returns>
        public List<CMSUser> GetMallUserByMID(long mid, int siteID, string perName)
        {
            var mallUserList = mpUserRep.GetMallUserByMID(mid: mid);
            if (string.IsNullOrEmpty(perName))
            {
                return mallUserList;
            }
            var pid = permissionRep.GetIDByName(siteid: siteID, perName: perName);
            if (mallUserList == null || mallUserList.Count <= 0 || pid <= 0)
                return new List<CMSUser>();
            return HavePermission(userList: mallUserList, perID: pid);
        }

        /// <summary>
        /// 返回用户包含某个权限的列表
        /// </summary>
        /// <param name="userList"></param>
        /// <param name="perID"></param>
        /// <returns></returns>
        public List<CMSUser> HavePermission(List<CMSUser> userList, long perID)
        {
            List<CMSUser> retUser = new List<CMSUser>();//返回数据
            List<CMSUser> selUser = new List<CMSUser>();//不是超级管理员用户
            List<long> rolIDList = new List<long>();//角色ID
            if (userList == null || userList.Count <= 0)
                return retUser;
            foreach (var user in userList)
            {
                if (IsSuperAdmin(user))
                {
                    retUser.Add(user);
                }
                else
                {
                    if (user.RoleIDList != null && user.RoleIDList.Count > 0)
                    {
                        selUser.Add(user);
                        rolIDList.AddRange(user.RoleIDList);
                    }
                }
            }

            if (rolIDList.Count > 0)
            {
                //查找所有包含该权限点的角色
                var roleList = roleRep.GetRoleListBExists(idList: rolIDList, pid: perID);
                foreach (var item in selUser)
                {
                    if (roleList.Find(x => item.RoleIDList.Contains(x.ID)) != null)
                    {
                        retUser.Add(item);
                    }
                }
            }


            return retUser;

        }


        /// <summary>
        /// 修改快捷方式
        /// </summary>
        /// <param name="shortCustModel"></param>
        public void ModifyShortcuts(ShortcutsModel shortCustModel)
        {
            mpUserRep.ModifyShortcuts(shortCustModel.UserID.Value, shortCustModel.ShortcutsUrl, shortCustModel.Shortcuts);
        }

        /// <summary>
        /// 根据用户ID获取有效的用户实体
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns></returns>
        public CMSUser GetValidUserByID(long id)
        {
            return mpUserRep.GetUserByID(id);
        }

        #region 用户登录
        /// <summary>
        /// 通过用户名密码查询实体
        /// </summary>
        /// <param name="name">用户名</param>
        /// <param name="pwd">密码(md5加密)</param>
        /// <returns>用户实体</returns>
        public CMSUser GetMPUserByNameAPWord(string name, string pwd)
        {
            return mpUserRep.LoginMPUserByNameAPWord(name: name, pwd: pwd);
        }

        #endregion

        /// <summary>
        /// 判断用户是超级管理员或是运营管理员(rid=0：超级管理 or 运营管理; rid=1:超级管理员; rid=2:运营管理员)
        /// </summary>
        /// <param name="user">用户</param>
        /// <param name="rid">角色ID</param>
        /// <returns></returns>
        public bool IsSuperAdmin(CMSUser user, long rid = 0)
        {
            if (user.Status == 1)
            {
                //var userRoleEn = userRoleRep.GetUserRoleByUserID(user.ID, siteID);
                if (user != null && user.RoleIDList != null && user.RoleIDList.Count > 0)
                {
                    if ((user.RoleIDList.Contains(1) || user.RoleIDList.Contains(2)) && rid == 0)//超级管理 or 运营管理员
                    {
                        return true;
                    }
                    if (user.RoleIDList.Contains(1) && rid == 1)//超级管理员
                    {
                        return true;
                    }
                    if (user.RoleIDList.Contains(2) && rid == 2)//运营管理员
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 判断用户是超级管理员或是运营管理员(rid=0：超级管理 or 运营管理; rid=1:超级管理员; rid=2:运营管理员)
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="rid">角色ID</param>
        /// <returns></returns>
        public bool IsSuperModelAdmin(long uid, long rid = 0)
        {
            var mpUsrEn = mpUserRep.Get(id: uid);
            if (mpUsrEn != null && mpUsrEn.RoleIDList != null && mpUsrEn.RoleIDList.Count > 0)
            {
                if ((mpUsrEn.RoleIDList.Contains(1) || mpUsrEn.RoleIDList.Contains(2)) && rid == 0)//超级管理 or 运营管理员
                {
                    return true;
                }
                if (mpUsrEn.RoleIDList.Contains(1) && rid == 1)//超级管理员
                {
                    return true;
                }
                if (mpUsrEn.RoleIDList.Contains(2) && rid == 2)//运营管理员
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 根据用户与权限点ID查询
        /// </summary>
        /// <param name="user"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        private List<Permission> GetByIDListAndSiteID(CMSUser user, int? siteID = 0)
        {
            long count = 0;
            //获取角色列表
            if (user.RoleIDList == null || user.RoleIDList.Count < 1)
            {
                return new List<Permission>();
            }
            var roleList = roleRep.GetRoleList(out count, user.RoleIDList);
            if (roleList == null || roleList.Count == 0)
            {
                return new List<Permission>();
            }
            //获取权限列表
            var pidList = new List<long>();
            foreach (var role in roleList)
            {
                if (role.PermissionIDList != null && role.PermissionIDList.Count > 0)
                {
                    pidList.AddRange(role.PermissionIDList);
                }
            }
            return permissionRep.GetPermissionList(out count, pidList, siteID: siteID);
        }

        /// <summary>
        /// 根据用户实体和权限名称判断用户是否有该权限
        /// </summary>
        /// <param name="user">用户实体</param>
        /// <param name="permissionName">权限名称</param>
        /// <param name="siteID">站点ID</param>
        /// <returns></returns>
        public bool HavePermission(CMSUser user, string permissionName, int? siteID = 0)
        {
            if (user == null)
                return false;
            if (IsSuperAdmin(user, rid: 1))
                return true;
            if (user.RoleIDList != null && user.RoleIDList.Count > 0)
            {
                var pmList = GetByIDListAndSiteID(user, siteID);
                if (pmList != null && pmList.Count > 0)
                {
                    var pName = permissionName.Split(',');
                    foreach (var pn in pName)
                    {
                        foreach (var pm in pmList)
                        {
                            if (pm.Name.Equals(pn, StringComparison.OrdinalIgnoreCase))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 查询用户是否存在
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public CMSUser GetUserByName(string userName)
        {
            return mpUserRep.GetUserByName(userName: userName);
        }

        /// <summary>
        /// 修改供应商类型状态(注销)
        /// </summary>
        /// <param name="sid">供应商ID</param>
        /// <param name="opid">操作人ID</param>
        /// <param name="opuser">操作人</param>
        /// <param name="delOrRecover">注销还是恢复,默认删除</param>
        /// <returns></returns>
        public bool DelSupplier(long sid, long opid, string opuser, bool delOrRecover = true)
        {
            return mpUserRep.DelSupplier(sid: sid, opid: opid, opuser: opuser, delOrRecover: delOrRecover);
        }

        /// <summary>
        /// 查询所有用户
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public List<CMSUser> GetAllUserByName(string userName)
        {
            return mpUserRep.GetAllUserByName(userName: userName);
        }

        /// <summary>
        /// 判断手机是否存在
        /// </summary>
        /// <param name="userMobile"></param>
        /// <returns></returns>
        public bool IsUserMobileExists(string userMobile)
        {
            return mpUserRep.IsUserMobileExists(mobile: userMobile);
        }

        /// <summary>
        /// 根据手机查询所有相关用户
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public List<CMSUser> GetAllUserByMobile(string mobile)
        {
            return mpUserRep.GetAllUserByMobile(mobile);
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="cmsUser"></param>
        public void CmsUserAdd(CMSUser cmsUser)
        {
            cmsUser.ModifyPasswordTime = DateTime.Now;
            mpUserRep.Insert(cmsUser);
        }

        /// <summary>
        /// 通过用户查询权限
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="siteID">站点ID</param>
        /// <returns></returns>
        public List<Permission> GetPermissionByUseID(long uid, int? siteID = 0)
        {
            var cmsUsrEn = mpUserRep.Get(id: uid);
            if (cmsUsrEn != null && cmsUsrEn.RoleIDList != null && cmsUsrEn.RoleIDList.Count > 0)
            {
                List<long> permissionList = new List<long>();
                long count = 0;
                var rolList = roleRep.GetRoleList(out count, cmsUsrEn.RoleIDList, false);
                if (rolList == null || rolList.Count == 0)
                {
                    return new List<Permission>();
                }
                foreach (var item in rolList)
                {
                    permissionList.AddRange(item.PermissionIDList);
                }
                permissionList = permissionList.Distinct().ToList();

                List<Permission> list = permissionRep.GetPermissionList(out count, permissionList, siteID: siteID);
                return list;
            }
            return null;
        }

        /// <summary>
        /// 角色名称查询
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public Role GetRoleByName(string roleName)
        {
            return roleRep.GetRoleByName(roleName: roleName);
        }

        #region  新增修改方法20170823

        #region 修改图像
        /// <summary>
        /// 修改图像
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="avatar"></param>
        /// <returns></returns>
        public bool ModifyAvatar(long userId, string avatar)
        {
            return mpUserRep.ModifyAvatar(userId: userId, avatar: avatar);
        }
        #endregion

        #region 修改真实姓名
        /// <summary>
        /// 修改真实姓名
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="realName"></param>
        /// <returns></returns>
        public bool ModifyRealName(long userId, string realName)
        {
            return mpUserRep.ModifyRealName(userId: userId, realName: realName);
        }
        #endregion

        /// <summary>
        /// 根据用户ID修改真实姓名、手机号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mobile">手机号</param>
        /// <param name="realName">真实姓名</param>
        /// <returns></returns>
        public bool ModifyRealNameAPhone(long userId, string mobile, string realName)
        {
            return mpUserRep.ModifyRealNameAPhone(userId: userId, mobile: mobile, realName: realName);
        }

        #region 修改手机号
        /// <summary>
        /// 修改手机号
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public bool ModifyMobile(long userId, string mobile)
        {
            return mpUserRep.ModifyMobile(userId: userId, mobile: mobile);
        }
        #endregion

        /// <summary>
        /// 查询当前用户传入的权限是否有
        /// </summary>
        /// <param name="user">当前用户</param>
        /// <param name="param"></param>
        /// <returns></returns>
        public List<AuthorityEntity> GetUserAuthorityList(CMSUser user, AuthorityParam param)
        {
            var list = new List<AuthorityEntity>();
            long count = 0;
            if (user.RoleIDList == null || user.RoleIDList.Count < 1)
            {
                return list;
            }
            //获取角色列表
            var roleList = roleRep.GetRoleList(out count, user.RoleIDList);
            if (roleList == null || roleList.Count == 0)
            {
                return list;
            }
            //获取权限列表
            var pidList = new List<long>();
            foreach (var role in roleList)
            {
                if (role.PermissionIDList != null && role.PermissionIDList.Count > 0)
                {
                    pidList.AddRange(role.PermissionIDList);
                }
            }
            //查询所有权限点
            var perlist = permissionRep.GetUserAuthorityList(param: param, idList: pidList);
            if (perlist.Count > 0)
            {
                AuthorityEntity model;
                foreach (var item in perlist)
                {
                    model = new AuthorityEntity();
                    model.ID = item.ID;
                    model.Name = item.Name;
                    model.SiteID = item.SiteID;
                    list.Add(model);
                }
            }
            return list;
        }

        /// <summary>
        /// 通过站点ID查询用户权限
        /// </summary>
        /// <param name="user"></param>
        /// <param name="siteIDList"></param>
        /// <returns></returns>
        public List<AuthorityEntity> GetUserAuthorityListBySiteIDList(CMSUser user, List<long> siteIDList)
        {
            var list = new List<AuthorityEntity>();
            long count = 0;
            //获取角色列表
            if (user.RoleIDList == null || user.RoleIDList.Count < 1)
            {
                return list;
            }
            var roleList = roleRep.GetRoleList(out count, user.RoleIDList);
            if (roleList == null || roleList.Count == 0)
            {
                return list;
            }
            //获取权限列表
            var pidList = new List<long>();
            foreach (var role in roleList)
            {
                if (role.PermissionIDList != null && role.PermissionIDList.Count > 0)
                {
                    pidList.AddRange(role.PermissionIDList);
                }
            }
            if (pidList.Count > 0)
            {
                var perList = permissionRep.GetUserAuthorityListBySiteIDList(siteIDList: siteIDList, idList: pidList);
                if (perList.Count > 0)
                {
                    AuthorityEntity model;
                    foreach (var item in perList)
                    {
                        model = new AuthorityEntity();
                        model.ID = item.ID;
                        model.Name = item.Name;
                        model.SiteID = item.SiteID;
                        list.Add(model);
                    }
                }
            }
            return list;
        }

        #endregion

        /// <summary>
        /// 后台用户列表查询
        /// </summary>
        /// <returns></returns>
        public Tuple<List<CMSUser>, long> GetListByMID(long mallID, long shopID, int? status, int pageSize, int pageIndex)
        {
            return mpUserRep.GetListByMID(mallID, shopID, status, pageSize, pageIndex);
        }

        #region 数据权限相关
        /// <summary>
        /// 查询用户数据权限
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public DataPermission GetUserDataPermission(long userId)
        {
            return dataDermissionRep.GetByUserId(userId);
        }
        /// <summary>
        /// 获取用户需要隐私的字段
        /// </summary>
        /// <param name="fieldCodes"></param>
        /// <returns></returns>
        public List<string> GetUserSensitiveFieldList(List<int> fieldCodes)
        {
            if (fieldCodes == null || fieldCodes.Count == 0)
            {
                return new List<string>();
            }
            var fieldList = basicDataRepo.GetSensitiveFieldList();
            var fieldNames = fieldList.Where(x => fieldCodes.Contains(Convert.ToInt32(x.Code))).Select(x => x.Desc).ToList();
            return fieldNames;
        }
        /// <summary>
        /// 判断用户业务数据是否受限接口
        /// </summary>
        public bool IsDataControl(long uid, int businessId)
        {
            var dataPermission = dataDermissionRep.GetByUserId(uid);
            if (dataPermission == null)
                return false;
            if (dataPermission.DataControlList == null)
                return false;
            if (dataPermission.DataControlList.Contains(businessId))
                return true;
            //取业务所属系统ID
            var systemId = businessId - businessId % 100;
            //权限包含当前系统ID返回true,并将业务ID更新到用户数据权限信息,不包含则返回false
            if (dataPermission.DataControlList.Contains(systemId))
            {
                dataPermission.DataControlList.Add(businessId);
                dataDermissionRep.UpdateById(dataPermission);
                return true;
            }
            else
                return false;

        }
        #endregion

        #region 模糊搜索后台用户
        /// <summary>
        /// 模糊搜索后台用户
        /// </summary>
        /// <param name="key"></param>
        /// <param name="searchCount"></param>
        /// <returns></returns>
        public List<CMSUser> SearchUser(string key, int searchCount)
        {
            return mpUserRep.SearchUser(key, searchCount);
        }
        #endregion

    }
}
