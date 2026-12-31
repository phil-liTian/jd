using Mc.MPUserIdentity.ContractModel;
using Mc.Mall.Entity;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Helper;
using Mc.MPUserIdentity.Repository;
using Mc.MPUserIdentity.ContractModel;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 用户业务
    /// </summary>
    public class UserBiz
    {
        #region 仓储
        /// <summary>
        /// 用户仓储
        /// </summary>
        MPUserRepo mpuserRep
        {
            get

            { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }
        /// <summary>
        /// 角色仓储
        /// </summary>
        RoleRepo roleRep
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }

        /// <summary>
        /// 权限系仓储
        /// </summary>
        PermissionRepo permissionRep
        {
            get { return RepositoryContainer.Resolve<PermissionRepo>(); }
        }

        /// <summary>
        /// 弱口令仓储
        /// </summary>
        Mall.SharedRepository.WeakPasswordRepo weakPassRep
        {
            get { return RepositoryContainer.Resolve<Mall.SharedRepository.WeakPasswordRepo>(); }
        }

        /// <summary>
        /// 用户Token
        /// </summary>
        AuthTokenRepo authRepoRep
        {
            get { return RepositoryContainer.Resolve<AuthTokenRepo>(); }
        }

        DataPermissionRepo dataPermissionRepo
        {
            get { return RepositoryContainer.Resolve<DataPermissionRepo>(); }
        }

        /// <summary>
        /// 组织架构仓储
        /// </summary>
        OrganizationRepository orgRepo
        {
            get { return RepositoryContainer.Resolve<OrganizationRepository>(); }
        }
        #endregion

        #region BIZ层互调

        public static SPMallBiz spmallBiz = new SPMallBiz();

        #endregion

        private int siteID = 0;//默认站点ID为1

        #region 用户表相关查询

        #region 查看用户名是否存在
        /// <summary>
        /// 查看用户名是否存在
        /// </summary>
        /// <param name="name"></param>
        /// <param name="isEdit">更新状态</param>
        /// <returns></returns>
        public bool UserIsExists(string name, bool isEdit = true)
        {
            return mpuserRep.UserIsExists(name: name, isEdit: isEdit);
        }


        /// <summary>
        /// 修改时判断用户是否存在
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="name">用户名</param>
        /// <returns></returns>
        public bool ModifyUserIsExists(long userId, string name)
        {
            return mpuserRep.ModifyUserIsExists(userId: userId, name: name);
        }

        #endregion 

        #region 用户列表查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="company">公司</param>
        /// <param name="city">城市</param>
        /// <param name="status">状态</param>
        /// <param name="keword">关键字</param>
        /// <param name="typeList">用户类型集合（登录用户能查询的用户类型集合）</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页多少行</param>
        /// <param name="isPadding">是否分页</param>
        /// <param name="ctype">用户类型（当前登录用户的类型）</param>
        /// <param name="msid">商场ID集合火商家ID集合</param>
        /// <param name="selIdentityType">查询的用户类型</param>
        public List<CMSUser> GetMPUserList(out long count, long? mallID, long? shopID, string company, string city, int? status, int? flag, string keword, List<CMSUserType> typeList, int pageIndex = 1, int pageSize = 10, bool isPadding = true, Enum.CMSUserType ctype = Enum.CMSUserType.InnerUser, List<long> msid = null, Enum.CMSUserType? selIdentityType = null)
        {
            //return mpuserRep.GetMPUserList(out count, mallID, shopID, company, city, status, keword, pageIndex, pageSize, isPadding,ctype,msid);
            return mpuserRep.GetMPUserList(out count, mallID: mallID, shopID: shopID, company: company, city: city, status: status, flag: flag, keword: keword, typeList: typeList, pageIndex: pageIndex, pageSize: pageSize, isPadding: isPadding, ctype: ctype, msid: msid, selIdentityType: selIdentityType);
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="count">返回记录数</param>
        /// <param name="mallID">商场</param>
        /// <param name="shopID">商家</param>
        /// <param name="status">状态</param>
        /// <param name="keywords">关键字</param>
        /// <param name="typeList">当前用户可以查询的用户类型</param>
        /// <param name="selIdentityType">查询的用户类型</param>
        /// <param name="msid">商场ID集合或商家ID集合</param>
        /// <param name="ctype">当前用户类型</param>
        /// <param name="isPadding">是否分页</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public List<CMSUser> GetMPUserList1(out long count, long? mallID, long? shopID, int? status, int? flag, string keywords, List<CMSUserType> typeList, Enum.CMSUserType? selIdentityType, List<long> msid = null, CMSUserType ctype = Enum.CMSUserType.InnerUser, bool isPadding = true, int pageIndex = 1, int pageSize = 10)
        {
            return mpuserRep.GetMPUserList(out count, mallID: mallID, shopID: shopID, status: status, flag: flag, keywords: keywords, typeList: typeList, selIdentityType: selIdentityType, msid: msid, ctype: ctype, isPadding: isPadding, pageIndex: pageIndex, pageSize: pageSize);
        }

        #endregion 

        #region 查看用户信息
        /// <summary>
        /// 通过用户ID查询
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public CMSUser GetMPUser(long uid)
        {
            return mpuserRep.Get(uid);
        }
        #endregion

        /// <summary>
        /// 查询商场下面的未激活的单商家用户
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public List<CMSUser> GetMPUserList(long mallid)
        {
            return mpuserRep.GetList(x => x.MallIDList.Contains(mallid) && x.IdentityType == CMSUserType.ShopUser && x.Status == 1 && x.IsActivation == 1);
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="identityType">身份类别，1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户</param>
        /// <returns></returns>
        public CMSUser GetUserByUIDAndIdentityType(long uid, CMSUserType identityType = CMSUserType.MallUser)
        {
            return mpuserRep.GetUserByUIDAndIdentityType(uid, identityType);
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
            return mpuserRep.LoginMPUserByNameAPWord(name: name, pwd: pwd);
        }

        /// <summary>
        /// 通过用户名密码查询实体
        /// </summary>
        /// <param name="name">用户名</param>
        /// <param name="pwd">密码</param>
        /// <returns>用户实体</returns>
        public CMSUser LoginUser(string name, string pwd)
        {
            return mpuserRep.GetMPUserByNameAPWord(name: name, pwd: pwd);
        }
        /// <summary>
        /// 通过第三方绑定id查找用户
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public CMSUser LoginByOpenID(Dictionary<string, object> param)
        {
            return mpuserRep.GetUserByOpenID(param);
        }

        #endregion
        /// <summary>
        /// 根据手机号与用户名查找
        /// </summary>
        /// <param name="name">用户登录名称</param>
        /// <param name="mobile">手机号</param>
        /// <returns></returns>
        public CMSUser GetUserByMobile(string name, string mobile)
        {
            return mpuserRep.GetUserByMobile(name: name, mobile: mobile);
        }


        /// <summary>
        /// 根据ID修改密码
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="password">用户密码</param>
        /// <returns></returns>
        public bool ModifyPassWordById(long id, string password)
        {
            return mpuserRep.ModifyPassWordById(id: id, password: password);
        }

        #region 通过用户名查询
        /// <summary>
        /// 通过用户名查询
        /// </summary>
        /// <param name="name">用户名</param>
        /// <returns></returns>
        public CMSUser GetUserByName(string name)
        {
            return mpuserRep.GetUserByName(userName: name, isAll: false);
        }
        #endregion


        #region 修改用户信息
        /// <summary>
        /// 修改用户信息
        /// </summary>
        /// <param name="entity">用户实体</param>
        public bool ModifyMpUser(CMSUser entity)
        {
            return mpuserRep.ModifyMpUser(entity.ID, entity);
        }
        /// <summary>
        /// 绑定用户的secretKey
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="secretKey"></param>
        /// <returns></returns>
        public bool BindSecretKey(long userID, string secretKey)
        {
            return mpuserRep.UpdateSecretKey(userID, secretKey);
        }
        /// <summary>
        /// 解绑用户的secretKey
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="updatorID"></param>
        /// <param name="updatorName"></param>
        /// <returns></returns>
        public bool UnBindSecretKey(long userID, long updatorID, string updatorName)
        {
            return mpuserRep.UpdateSecretKey(userID, updatorID: updatorID, updatorName: updatorName);
        }

        #endregion

        #region 修改用户密码
        /// <summary>
        /// 修改用户密码
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="oldpwd">原来的用户密码</param>
        /// <param name="newpwd">新的密码</param>
        /// <param name="passwordHistory">密码历史记录</param>
        /// <param name="updateUser">修改人姓名</param>
        /// <returns></returns>
        public bool ModifyPassWord(long userId, string oldpwd, string newpwd, List<string> passwordHistory, string updateUser)
        {
            return mpuserRep.ModifyPassWord(userId, oldpwd, newpwd, passwordHistory, updateUser);
        }

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="pwd"></param>
        public void ResetPassWord(long uid, string pwd)
        {
            mpuserRep.ResetPassWord(uid, pwd);
        }

        #endregion

        #region 修改图像
        /// <summary>
        /// 修改图像
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="avatar"></param>
        /// <returns></returns>
        public bool ModifyAvatar(long userId, string avatar)
        {
            return mpuserRep.ModifyAvatar(userId: userId, avatar: avatar);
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
            return mpuserRep.ModifyRealName(userId: userId, realName: realName);
        }
        #endregion

        #region 修改手机号
        /// <summary>
        /// 修改手机号
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public bool ModifyMobile(long userId, string mobile)
        {
            return mpuserRep.ModifyMobile(userId: userId, mobile: mobile);
        }
        #endregion

        #region 修改用户状态

        /// <summary>
        /// 修改用户状态
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="statu"></param>
        /// <param name="updatorId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public bool ModifyUserStatus(long uid, int statu, long updatorId, string updator)
        {
            return mpuserRep.ModifyUserStatus(uid: uid, status: statu, updatorId: updatorId, updator: updator);
        }
        #endregion 

        #region 用户新增
        /// <summary>
        /// 用户新增
        /// </summary>
        /// <param name="cmsUser">用户实体</param>
        /// <returns></returns>
        public bool UserAdd(CMSUser cmsUser)
        {
            mpuserRep.Insert(cmsUser);
            if (cmsUser != null)
            {
                return true;
            }
            else
                return false;
        }
        #endregion 

        #region 获取用户信息通过Cookie
        /// <summary>
        /// 获取有效的登录用户实体
        /// </summary>
        /// <returns></returns>
        public CMSUser LoginUser()
        {
            CMSUser user = null;
            if (System.Web.HttpContext.Current.User != null && System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            {
                long userID = 0;
                long.TryParse(System.Web.HttpContext.Current.User.Identity.Name, out userID);

                //通过Token查询用户ID
                var authTokenModel = authRepoRep.GetAuthTokenByToken(System.Web.HttpContext.Current.User.Identity.Name);
                if (authTokenModel != null)
                    userID = authTokenModel.UID;
                if (userID > 0)
                {
                    user = mpuserRep.Get(userID);
                }
            }
            return user;
        }
        #endregion

        #region 修改用户图片、昵称
        /// <summary>
        /// 修改用户图片、昵称
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="nickName"></param>
        /// <param name="avatar"></param>
        /// <returns></returns>
        public bool ModifyNickName(long userid, string nickName, string avatar)
        {
            return mpuserRep.ModifyNickName(userid, nickName, avatar);
        }
        #endregion

        #region 修改用户第三方关系
        /// <summary>
        /// 修改用户第三方绑定关系
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public bool ModifyOpenID(long userId, Dictionary<string, object> param)
        {
            return mpuserRep.ModifyOpenID(userId, param);
        }
        /// <summary>
        /// 清除所有第三方关系
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ClearOpenID(long userId)
        {
            return mpuserRep.ClearOpenID(userId);
        }
        #endregion

        #endregion

        #region 角色

        #region 通过用户查询角色

        /// <summary>
        /// 通过用户ID查询有效角色列表
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public List<Role> GetRoleByUID(long uid)
        {
            long count = 0;
            var mpUserEn = mpuserRep.Get(id: uid);
            if (mpUserEn != null && mpUserEn.RoleIDList != null && mpUserEn.RoleIDList.Count > 0)
            {
                return roleRep.GetRoleList(out count, mpUserEn.RoleIDList);
            }
            return null;
        }

        /// <summary>
        /// 通过角色ID查询角色列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Role> GetRoleByIDList(out long count, List<long> idList)
        {
            return roleRep.GetRoleList(out count, idList: idList, isDefault: false);
        }

        /// <summary>
        /// 角色IDlist查询权限点
        /// </summary>
        /// <param name="roleIDList"></param>
        /// <returns></returns>
        public List<long> GetRolePermissionList(List<long> roleIDList)
        {
            return roleRep.GetRolePermissionList(roleIDList);
        }

        /// <summary>
        /// 查询用户
        /// </summary>
        /// <param name="count"></param>
        /// <param name="idList"></param>
        /// <param name="mallidList"></param>
        /// <returns></returns>
        public List<RoleModel> GetRoleListByMallID(out long count, List<long> idList, List<long?> mallidList)
        {
            var result = roleRep.GetRoleList(out count, idList: idList, mallidList: mallidList);
            return ModelConverter.ConvertObject<List<Role>, List<RoleModel>>(result);
        }


        /// <summary>
        /// 通过商场ID查询商场角色
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public List<Role> GetRoleListByMallId(long mallId)
        {
            return roleRep.GetRoleListByMallId(mallId: mallId);
        }

        /// <summary>
        /// 模糊查询(内部用户)
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="roleType">角色类型</param>
        /// <param name="mallid">商场id</param>
        /// <param name="groupid">集团id</param>
        /// <param name="keyword">模糊</param>
        /// <param name="ifPadding">是否分页</param>
        /// <param name="pageIndex">页</param>
        /// <param name="pageSize">每页数</param>
        /// <returns>所有角色</returns>
        public List<Role> GetAllRoleList(out long count, int roleType, long? mallid = 0, long? groupid = 0, string keyword = "", bool ifPadding = true, int pageIndex = 1, int pageSize = 20)
        {
            var Filter = RoleRepo.Filter;
            var filter = Filter.Empty;
            if (mallid.HasValue && mallid.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallID == mallid.Value);
            }
            if (groupid.HasValue && groupid.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallGroupID == groupid.Value);
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(keyword) || x.Desc.Contains(keyword));
            }
            if (roleType > 0)
            {
                filter = filter & Filter.Where(x => x.RoleType == (RoleType)roleType);
            }
            var sort = RoleRepo.Sort.Combine(RoleRepo.Sort.Ascending(x => x.RoleType), RoleRepo.Sort.Ascending(x => x.ID));
            return roleRep.GetPageList(out count, filter, isPagging: ifPadding, pageIndex: pageIndex, pageSize: pageSize, sort: sort).ToList();
        }


        /// <summary>
        /// 模糊查询(运营用户  兼容集团用户)
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="roleType">角色类型</param>
        /// <param name="myRoleIdList">当前用户所拥有的角色</param>
        /// <param name="myMallIdList">用户可查商场</param>
        /// <param name="myGroupIdList">用户可查集团</param>
        /// <param name="mallid">商场id</param>
        /// <param name="groupid">集团id</param>
        /// <param name="keyword">模糊</param>
        /// <param name="ifPadding">是否分页</param>
        /// <param name="pageIndex">页</param>
        /// <param name="pageSize">每页数</param>
        public List<Role> GetOptionUserRolePageList(out long count, int roleType, List<long> myRoleIdList, List<long> myGroupIdList, List<long> myMallIdList, long? mallid = 0, long? groupid = 0, string keyword = "", bool ifPadding = true, int pageIndex = 1, int pageSize = 20)
        {
            var Filter = RoleRepo.Filter;
            //运营用户限制条件   通用角色或者所管辖集团商场的角色
            var _groupIdList = new List<long?>();
            var _mallIdList = new List<long?>();
            foreach (var item in myGroupIdList)
            {
                _groupIdList.Add(item);
            }
            foreach (var item in myMallIdList)
            {
                _mallIdList.Add(item);
            }
            var filter = Filter.Where(
                x =>
                (x.RoleType == RoleType.Currency && myRoleIdList.Contains(x.ID)) ||
                (x.RoleType == RoleType.MallGroup && _groupIdList.Contains(x.MallGroupID)) ||
                (x.RoleType == RoleType.Mall && _mallIdList.Contains(x.MallID)));
            if (mallid.HasValue && mallid.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallID == mallid.Value);
            }
            if (groupid.HasValue && groupid.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallGroupID == groupid.Value);
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(keyword) || x.Desc.Contains(keyword));
            }
            if (roleType > 0)
            {
                filter = filter & Filter.Where(x => x.RoleType == (RoleType)roleType);
            }
            var sort = RoleRepo.Sort.Combine(RoleRepo.Sort.Ascending(x => x.RoleType), RoleRepo.Sort.Ascending(x => x.ID));
            return roleRep.GetPageList(out count, filter, isPagging: ifPadding, pageIndex: pageIndex, pageSize: pageSize, sort: sort).ToList();
        }
        /// <summary>
        /// 模糊查询(其他用户)
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="roleType">角色类型</param>
        /// <param name="myRoleIdList">当前用户角色</param>
        /// <param name="mallid">商场id</param>
        /// <param name="groupid">集团id</param>
        /// <param name="myMallIdList">用户可查商场</param>
        /// <param name="keyword">模糊</param>
        /// <param name="ifPadding">是否分页</param>
        /// <param name="pageIndex">页</param>
        /// <param name="pageSize">每页数</param>
        /// <returns>所有角色</returns>
        public List<Role> GetOtherUserRolePageList(out long count, int roleType, List<long> myRoleIdList, List<long> myMallIdList, long? mallid = 0, long? groupid = 0, string keyword = "", bool ifPadding = true, int pageIndex = 1, int pageSize = 20)
        {
            var _mallIdList = new List<long?>();
            foreach (var item in myMallIdList)
            {
                _mallIdList.Add(item);
            }
            var Filter = RoleRepo.Filter;
            var filter = Filter.Where(
                x => (x.RoleType == RoleType.Currency && myRoleIdList.Contains(x.ID)) ||
                (x.RoleType == RoleType.Mall && _mallIdList.Contains(x.MallID)) ||
                x.RoleType == RoleType.MallGroup && myRoleIdList.Contains(x.ID));



            if (mallid.HasValue && mallid.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallID == mallid.Value);
            }
            if (groupid.HasValue && groupid.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallGroupID == groupid.Value);
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(keyword) || x.Desc.Contains(keyword));
            }
            if (roleType > 0)
            {
                filter = filter & Filter.Where(x => x.RoleType == (RoleType)roleType);
            }
            var sort = RoleRepo.Sort.Combine(RoleRepo.Sort.Ascending(x => x.RoleType), RoleRepo.Sort.Ascending(x => x.ID));
            return roleRep.GetPageList(out count, filter, isPagging: ifPadding, pageIndex: pageIndex, pageSize: pageSize, sort: sort).ToList();
        }

        /// <summary>
        /// 获取所有通用角色
        /// </summary>
        /// <returns></returns>
        public List<RoleModel> GetCurrencyRoleList()
        {
            var roles = roleRep.GetCurrencyRoleList();
            return ModelConverter.ConvertObject<List<Role>, List<RoleModel>>(roles);
        }

        /// <summary>
        /// 通过角色ID查询角色列表(通用角色与商场角色(暂时给运营类型的用户使用))
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="idList">角色ID集合</param>
        /// <param name="mallidList">商场ID集合</param>
        /// <returns>角色列表</returns>

        public List<RoleModel> GetRoleList2(out long count, List<long> idList, List<long?> mallidList)
        {
            var result = roleRep.GetRoleList2(out count, idList, mallidList);
            return ModelConverter.ConvertObject<List<Role>, List<RoleModel>>(result);
        }

        /// <summary>
        /// 查询运营用户可以查看的所有角色
        /// </summary>
        /// <param name="mallIdList">商场权限</param>
        /// <param name="withGroupRole">是否包含集团角色</param>
        /// <returns></returns>

        public List<RoleModel> GetOptionUserRole(List<long> mallIdList, bool withGroupRole = true)
        {
            var _groupIdList = new List<long?>();
            var _mallIdList = new List<long?>();
            if (mallIdList != null && mallIdList.Count > 0)
            {
                _mallIdList = mallIdList.Select(id => (long?)id).ToList();
                var groupList = spmallBiz.GetGroupListByMallIDList(mallIdList);
                _groupIdList = groupList.Select(x => (long?)x.ID).Distinct().ToList();
            }
            var Filter = RoleRepo.Filter;
            //（1.可以加载所有的通用角色）
            //（2.可以加载所选集团的的集团角色）
            //（3.可以加载所选商场的商场角色）
            var filter = Filter.Where(
                x => x.RoleType == RoleType.Currency ||
                (x.RoleType == RoleType.Mall && _mallIdList.Contains(x.MallID)));
            if (withGroupRole)
            {
                filter = filter | Filter.Where(x => x.RoleType == RoleType.MallGroup && _groupIdList.Contains(x.MallGroupID));
            }
            var result = roleRep.GetList(filter);
            return ModelConverter.ConvertObject<List<Role>, List<RoleModel>>(result);
        }

        /// <summary>
        /// 查询集团用户可以查看的所有角色
        /// </summary>
        /// <param name="idList">当前用户的角色权限</param>
        /// <param name="mallIdList">当前用户的商场1权限</param>
        /// <param name="withGroupRole">是否包含集团角色</param>
        /// <returns></returns>

        public List<RoleModel> GetMallGroupUserRole(List<long> idList, List<long> mallIdList, bool withGroupRole = true)
        {
            var _groupIdList = new List<long?>();
            var _mallIdList = new List<long?>();
            if (mallIdList != null && mallIdList.Count > 0)
            {
                _mallIdList = mallIdList.Select(id => (long?)id).ToList();
                var groupList = spmallBiz.GetGroupListByMallIDList(mallIdList);
                _groupIdList = groupList.Select(x => (long?)x.ID).Distinct().ToList();
            }
            var Filter = RoleRepo.Filter;
            //（1.可以加载有权限的通用角色）
            //（2.可以加载所选集团的的集团角色）
            //（3.可以加载所选商场的商场角色）
            var filter = Filter.Where(
                x => (idList.Contains(x.ID) && x.RoleType == RoleType.Currency) ||
                (x.RoleType == RoleType.Mall && _mallIdList.Contains(x.MallID)));
            if (withGroupRole)
            {
                filter = filter | Filter.Where(x => x.RoleType == RoleType.MallGroup && _groupIdList.Contains(x.MallGroupID));
            }
            var result = roleRep.GetList(filter);
            return ModelConverter.ConvertObject<List<Role>, List<RoleModel>>(result);
        }

        /// <summary>
        /// 查询商场/多商场用户可以查看的所有角色
        /// </summary>
        /// <param name="idList">当前用户的角色权限</param>
        /// <param name="mallIdList">当前用户的商场权限</param>
        /// <param name="withGroupRole">是否包含集团角色</param>
        /// <returns></returns>

        public List<RoleModel> GetMallUserRole(List<long> idList, List<long> mallIdList, bool withGroupRole = true)
        {
            //所选商场对应的集团
            var _groupIdList = new List<long?>();
            //所选商场
            var _mallIdList = new List<long?>();
            if (mallIdList != null && mallIdList.Count > 0)
            {
                _mallIdList = mallIdList.Select(id => (long?)id).ToList();
                var groupList = spmallBiz.GetGroupListByMallIDList(mallIdList);
                _groupIdList = groupList.Select(x => (long?)x.ID).Distinct().ToList();
            }
            var Filter = RoleRepo.Filter;
            //（1.可以加载有权限的通用角色）
            //（2.可以加载有权限的的集团角色）
            //（3.可以加载所选商场的所有角色）
            var filter = Filter.Where(
                x => (idList.Contains(x.ID) && x.RoleType == RoleType.Currency) ||
                (x.RoleType == RoleType.Mall && _mallIdList.Contains(x.MallID)));
            if (withGroupRole)
            {
                filter = filter | Filter.Where(x => x.RoleType == RoleType.MallGroup && _groupIdList.Contains(x.MallGroupID) && idList.Contains(x.ID));
            }
            var result = roleRep.GetList(filter);
            return ModelConverter.ConvertObject<List<Role>, List<RoleModel>>(result);
        }

        /// <summary>
        /// 查询所有角色(admin)
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <returns>角色列表</returns>

        public List<RoleModel> GetRoleList3(out long count)
        {
            var result = roleRep.GetRoleList3(out count);
            return ModelConverter.ConvertObject<List<Role>, List<RoleModel>>(result);
        }


        /// <summary>
        /// 模糊查询
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="roleType">角色类型</param>
        /// <param name="roleIdList">角色IDlist</param>
        /// <param name="mallidList">商场IDList</param>
        /// <param name="keyword">模糊</param>
        /// <param name="ifPadding">是否分页</param>
        /// <param name="pageIndex">页</param>
        /// <param name="pageSize">每页数</param>
        /// <returns>所有角色</returns>
        public List<Role> GetAllRoleList1(out long count, int roleType, List<long> roleIdList, List<long> mallidList, string keyword = "", bool ifPadding = false, int pageIndex = 1, int pageSize = 20)
        {
            return roleRep.GetRoleList1(out count, roleType, mallidList: mallidList, roleIDList: roleIdList, keyword: keyword, ifPadding: ifPadding, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 通过ID查询角色
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Role GetRoleEntity(long id)
        {
            return roleRep.Get(id);
        }

        /// <summary>
        /// 角色名称是否存在
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <returns>结果</returns>
        public bool RoleNameIsExists(string name)
        {
            return roleRep.IsNameExists(name);
        }

        /// <summary>
        /// 修改用户时判断用户名称是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsNameExistsByID(long id, string name)
        {
            return roleRep.IsNameExistsByID(id, name);
        }

        #endregion 

        #region 角色增加

        /// <summary>
        /// 角色增加
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>结果</returns>
        public bool RoleAdd(Role entity)
        {
            return roleRep.RoleAdd(entity);
        }

        /// <summary>
        /// 角色修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>结果</returns>
        public bool UpdateRole(Role entity)
        {
            return roleRep.UpdateRole(entity);
        }

        /// <summary>
        /// 角色删除
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns>结果</returns>
        public bool DelRole(long id)
        {
            return roleRep.DelRole(id);
        }
        #endregion

        #endregion


        #region 判断用户是否有权限
        /// <summary>
        /// 判断用户是否有权限
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public bool IsHasPermission(long uid, string permissionName, int? siteID = 0)
        {
            var roleList = GetRoleByUID(uid);
            if (roleList.Count > 0)
            {
                var permissionIDList = new List<long>();
                foreach (var item in roleList)
                {
                    permissionIDList.AddRange(item.PermissionIDList);
                }
                if (permissionIDList.Count > 0)
                {
                    long count = 0;
                    var list = permissionRep.GetPermissionList(out count, permissionIDList, permissionName, siteID: siteID);
                    if (list != null && list.Count > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        #endregion

        #region 根据用户ID修改用户激活状态
        /// <summary>
        /// 修改激活状态
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="isActivation">1：未激活，2：已激活</param>
        /// <returns></returns>
        public bool ModifyIsActivation(long userId, int isActivation = 2)
        {
            return mpuserRep.ModifyIsActivation(userId: userId, isActivation: isActivation);
        }
        #endregion

        #region  根据用户ID修改用户头像、真实姓名、手机号
        /// <summary>
        /// 根据用户ID修改用户头像、真实姓名、手机号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="avatar">头像</param>
        /// <param name="mobile">手机号</param>
        /// <param name="realName">真实姓名</param>
        /// <returns></returns>
        public bool ModifyAvatarARNameAPhone(long userId, string avatar = null, string realName = null, string mobile = null)
        {
            return mpuserRep.ModifyAvatarARNameAPhone(userId: userId, avatar: avatar, realName: realName, mobile: mobile);
        }

        #endregion

        /// <summary>
        /// 获取弱口令集合
        /// </summary>
        /// <returns></returns>
        public List<Mall.GeneralEntity.WeakPassword> GetWeakPasWordList()
        {
            return weakPassRep.GetList();
        }

        #region 更新所属集团子集团商场数据
        /// <summary>
        /// 更新所属集团子集团商场数据
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="currentId"></param>
        /// <param name="currentName"></param>
        /// <param name="mallIDList">商场id集合</param>
        /// <returns></returns>
        public bool ModifyMallAndGroup(long ID, long currentId, string currentName, List<long> mallIDList)
        {
            if (ID <= 0 || mallIDList == null || mallIDList.Count == 0)
            {
                return false;
            }
            var mallAndGroups = spmallBiz.GetMallGroupLevel(mallIDList);
            if (mallAndGroups == null || mallAndGroups.Count == 0)
            {
                return false;
            }
            List<long> groppIds = mallAndGroups.Where(x => x.Level == 1 && x.ID.HasValue && x.ID.Value > 0).Select(x => x.ID.Value).ToList();
            List<long> subGroupIds = mallAndGroups.Where(x => x.Level == 2 && x.ID.HasValue && x.ID.Value > 0).Select(x => x.ID.Value).ToList();
            if (groppIds.Count == 0 || subGroupIds.Count == 0)
            {
                return false;
            }
            return mpuserRep.ModifyMallAndGroup(ID, currentId, currentName, groppIds, subGroupIds, mallIDList);
        }

        /// <summary>
        /// 获取所有需要更新用户集团子集团的用户
        /// </summary>
        public List<CMSUser> GetSyncGroupMallUser(int type)
        {
            return mpuserRep.GetMPUserListByUserType((CMSUserType)type);
        }
        #endregion

        #region 用户编辑时商场全包含判断
        /// <summary>
        /// 判断商场是否全包含，确认是否有编辑权限（排除1.0商场）
        /// </summary>
        public bool MallIdAllInclued(List<long> currentUserMallIdList, List<long> editUserMallIdList)
        {
            try
            {
                
                //判断时移除编辑用户10000以下的商场编号，防止1.0的商场乱入影响权限逻辑
                //定义一个新变量接收2.0的商场列表，不能直接修改原值
                var editUser20MallIdList = new List<long>();
                if (editUserMallIdList != null)
                {
                    var editUserNomarlMallList = spmallBiz.GetMallListByIDList(editUserMallIdList);
                    var editUserNomarlMallIDList = editUserNomarlMallList.Select(x => x.ID).ToList();
                    editUser20MallIdList = editUserMallIdList.Where(x => x > 10000 && editUserNomarlMallIDList.Contains(x)).ToList();
                }
                if (currentUserMallIdList.Intersect(editUser20MallIdList).Count() < editUser20MallIdList.Count())
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }

        }
        #endregion


        #region 通过用户类型查询所有用户，数据兼容处理专用，其他逻辑请勿使用
        /// <summary>
        /// 通过用户类型查询所有用户
        /// </summary>
        /// <param name="identityType"></param>
        /// <returns></returns>
        public List<CMSUser> GetCMSUserListByUserType(CMSUserType identityType)
        {
            return mpuserRep.GetCMSUserListByUserType(identityType);
        }
        /// <summary>
        /// 批量更新用户组织关系
        /// </summary>
        /// <param name="users"></param>
        /// <returns></returns>
        public Tuple<int, int> SaveUserOrganization(List<CMSUser> users)
        {
            var successCount = 0;
            var failedCount = 0;
            foreach (var user in users)
            {
                var success = mpuserRep.UpdateUserOrganization(user);
                if (success)
                {
                    successCount++;
                }
                else
                {
                    failedCount++;
                }
            }
            return new Tuple<int, int>(successCount, failedCount);
        }

        /// <summary>
        /// 更新用户组织关系
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool UpdateUserOrganization(CMSUser user)
        {
            try
            {
                GetUserOrganization(user);
                return mpuserRep.UpdateUserOrganization(user);
            }
            catch
            {
                //出错不管，组织架构同步失败
                return false;
            }

        }
        #endregion

        #region 数据权限配置
        /// <summary>
        /// 查询用户的数据权限配置
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public DataPermission GetUserDataPermission(long userId)
        {
            var entity = dataPermissionRepo.GetByUserId(userId);
            return entity;
        }

        /// <summary>
        /// 新增数据权限
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public long AddDataPermission(DataPermission entity)
        {
            dataPermissionRepo.Insert(entity);
            return entity.ID;
        }
        /// <summary>
        /// 更新用户数据权限
        /// </summary>
        /// <param name="update"></param>
        /// <returns></returns>
        public long UpdateDataPermission(DataPermission update)
        {
            var entity = dataPermissionRepo.GetByUserId(update.RefID);
            if (entity == null)
            {
                update.Createtime = DateTime.Now;
                update.Creator = update.Updator;
                update.CreatorID = update.UpdatorID;
                dataPermissionRepo.Insert(update);
            }
            else
            {
                update.ID = entity.ID;
                update.Createtime = entity.Createtime;
                update.Creator = entity.Creator;
                update.CreatorID = entity.CreatorID;
                dataPermissionRepo.UpdateById(update);
            }
            return update.ID;
        }

        /// <summary>
        /// 重置用户数据权限（是重置将所有设置去掉，不是删除该条数据）
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ClearDataPermission(long userId)
        {
            var entity = dataPermissionRepo.GetByUserId(userId);
            if (entity == null) return true;
            entity.IsDataControl = false;
            entity.DataControlList = new List<int>();
            entity.IsControlQuery = false;
            entity.IsControlExport = false;
            entity.DataControlByMonth = null;
            entity.IsSensitiveFieldControl = false;
            entity.IsSensitiveFieldExport = false;
            entity.IsSensitiveFieldQuery = false;
            entity.SensitiveFieldList = new List<int>();
            dataPermissionRepo.UpdateById(entity);
            return true;
        }

        private void GetUserOrganization(CMSUser user)
        {
            //查出用户当前即将保存的集团和商场对应的组织架构信息
            var groupOrgs = orgRepo.GetOrgList(user.GroupIDList, 1);
            var mallOrgs = orgRepo.GetOrgList(user.MallIDList, 3);
            var mallOrgIds = mallOrgs.Select(x => x.ID);
            //【situation 1】 用户之前组织架构信息为空。此时直接取出商场对应的组织架构信息存入，无需存入集团组织
            if (user.OrgIDList == null || user.OrgIDList.Count == 0)
            {
                user.OrgIDList = mallOrgs.Select(x => x.ID).ToList();
                user.OrgName = mallOrgs.Select(x => x.Name).ToList().JoinWith(',');
                return;
            }
            //查出用户原有的商场组织信息
            var orginMallOrgs = orgRepo.GetOrgListByIds(user.OrgIDList, 3).ToList();
            var orginMallOrgIds = orginMallOrgs.Select(x => x.ID);

            //【situation 2】如果保存的项目和用户现有的项目无变化（数量和ID完全一样,采用差集计算），则原样保存，无需变化
            if (mallOrgs.Count == orginMallOrgs.Count && mallOrgIds.Except(orginMallOrgIds).Count() == 0)
            {
                return;
            }

            //以下情况代表商场有变化，需更新组织架构信息

            //【situation 4  新增了商场（新的商场包含了所有的原商场并且有多余），则直接加入该商场组织信息保存】
            if (mallOrgIds.Count() > orginMallOrgIds.Count() && mallOrgIds.Intersect(orginMallOrgIds).Count() == orginMallOrgIds.Count())
            {
                //取差集得到多出的项目
                var moreIds = mallOrgIds.Except(orginMallOrgIds);
                var moreOrgs = mallOrgs.FindAll(x => moreIds.Contains(x.ID));
                var moreNames = moreOrgs.Select(x => x.Name).ToList().JoinWith(',');
                user.OrgIDList.AddRange(moreIds);
                user.OrgName += ',' + moreNames;
                return;
            }
            //【situation 5  减少了商场（新的商场并不包含所有的原商场），对应的集团取消集团全选状态，移除该商场组织ID和对应的集团组织ID保存】
            if (mallOrgIds.Intersect(orginMallOrgIds).Count() < orginMallOrgIds.Count())
            {
                //此情况既去除了商场，也有可能增加了别的商场，对于去除的商场，查询出其对应的集团、项目组（递归查找所有的）从组织信息里移除,
                //对于新增的商场直接将商场组织信息加入即可

                //该用户原有的组织
                var userOrginOrgs = orgRepo.GetOrgListByIds(user.OrgIDList);

                //即将被剔除的组织ID
                var reduceIds = orginMallOrgIds.Except(mallOrgIds);
                //即将新增的组织ID
                var moreIds = mallOrgIds.Except(orginMallOrgIds);

                if (reduceIds.Count() > 0)
                {
                    //通过即将被剔除的组织ID，查询并循环查询其对应的父级直到集团那一级的组织，然后剔除这些所有该被剔除的组织
                    var reduceOrgs = orginMallOrgs.FindAll(x => reduceIds.Contains(x.ID));
                    var reduceGroupIds = reduceOrgs.Select(x => x.GroupID).ToList();
                    var reduceGroupAllOrgs = orgRepo.GetGroupOrgListExceptMall(reduceGroupIds);
                    var reduceGroupOrgs = new List<Organization>();
                    foreach (var rdOrg in reduceOrgs)
                    {
                        if (rdOrg.ParentID != null && rdOrg.ParentID > 0)
                        {
                            reduceGroupOrgs.AddRange(GetReduceGroupOrgs(rdOrg.ParentID.Value, reduceGroupAllOrgs));
                        }
                    }
                    reduceOrgs.AddRange(reduceGroupOrgs);
                    var reduceOrgIds = reduceOrgs.Select(x => x.ID).ToList();
                    userOrginOrgs = userOrginOrgs.FindAll(x => !reduceOrgIds.Contains(x.ID));
                }
                if (moreIds.Count() > 0)
                {
                    // 加入新增的组织
                    var moreOrgs = orgRepo.GetOrgListByIds(moreIds.ToList(), 3);
                    userOrginOrgs.AddRange(moreOrgs);
                }
                user.OrgIDList = userOrginOrgs.Select(x => x.ID).ToList();
                user.OrgName = userOrginOrgs.Select(x => x.Name).ToList().JoinWith(',');
                return;
            }
        }

        private List<Organization> GetReduceGroupOrgs(long reduceorgId, List<Organization> reduceGroupAllOrgs)
        {
            var orgList = new List<Organization>();
            var parent = reduceGroupAllOrgs.Find(x => x.ID == reduceorgId);
            orgList.Add(parent);
            if (parent.ParentID != null && parent.ParentID > 0)
            {
                orgList.AddRange(GetReduceGroupOrgs(parent.ParentID.Value, reduceGroupAllOrgs));
            }
            return orgList;
        }
        #endregion
    }
}
