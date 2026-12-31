using Mc.MPUserIdentity.AuthService.HostCore.Filters;
using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostCore.Controllers
{
    public class UserController : BaseApiController
    {
        private static AuthTokenService authTokenSer = new AuthTokenService();
        private static CMSUserService cmsUserSer = new CMSUserService();
        private static MallShopService msSer = new MallShopService();
        private static MallGroupService mallgroupService = new MallGroupService();
        private static RoleService roleService = new RoleService();
        private static PermissionService permissionService = new PermissionService();

        #region 通过权限点查用户
        [HttpGet]
        [HttpPost]
        public ResponseModel<List<CMSUserSModel>> GetListByMidAPerName(long mid, int siteID, string perName)
        {
            ResponseModel<List<CMSUserSModel>> result = new ResponseModel<List<CMSUserSModel>>();
            List<CMSUserSModel> returnList = new List<CMSUserSModel>();
            var list = cmsUserSer.GetMallUserByMID(mid: mid, siteID: siteID, perName: perName);
            if (list != null && list.Count > 0)
            {
                foreach (var entity in list)
                {
                    CMSUserSModel model = new CMSUserSModel();
                    model.Avatar = entity.Avatar;
                    model.City = entity.City;
                    model.Company = entity.Company;
                    model.ID = entity.ID;
                    model.IdentityType = entity.IdentityType;
                    model.MallIDList = entity.MallIDList;
                    model.Mobile = entity.Mobile;
                    model.Name = entity.Name;
                    model.NickName = entity.NickName;
                    model.RealName = entity.RealName;
                    model.ShopIDList = entity.ShopIDList;
                    model.Createtime = entity.Createtime;
                    model.PayType = entity.PayType;
                    model.LastLoginTime = entity.LastLoginTime;
                    model.Status = entity.Status;
                    model.ModifyPasswordTime = entity.ModifyPasswordTime;
                    returnList.Add(model);
                }
                result.Data = returnList;
                result.Code = CodeEnum.Success;
            }
            else
            {
                result.Data = returnList;
            }
            return result;
        }
        #endregion

        #region 查询当前登录用户
        /// <summary>
        /// 获取登录用户信息
        /// </summary>
        [HttpGet]
        [HttpPost]
        public ResponseModel<CMSUserSModel> Get()
        {
            ResponseModel<CMSUserSModel> result = new ResponseModel<CMSUserSModel>();
            if (string.IsNullOrEmpty(Token))
            {
                result.Message = "token为空";
                result.Code = CodeEnum.Error;
                return result;
            }
            var userid = authTokenSer.GetUserIDByToken(Token);
            if (userid > 0)
            {
                CMSUser entity = cmsUserSer.GetValidUserByID(userid);
                CMSUserSModel model = new CMSUserSModel();
                if (entity != null)
                {
                    #region 组装用户信息
                    model.Avatar = entity.Avatar;
                    model.City = entity.City;
                    model.Company = entity.Company;
                    model.ID = entity.ID;
                    model.RoleIDList = entity.RoleIDList;
                    model.RoleName = entity.RoleName;
                    model.IdentityType = entity.IdentityType;
                    model.MallIDList = entity.MallIDList;
                    if (entity.MallIDList != null && entity.MallIDList.Count > 0)
                    {
                        List<Mall.GeneralEntity.Mall> mallNameList = msSer.GetMallListByIDList(entity.MallIDList);
                        if (mallNameList != null)
                        {
                            model.MallName = string.Join(",", mallNameList.Select(o => o.Name).ToList());
                            model.MallIDList = mallNameList.Select(o => o.ID).ToList();
                        }
                    }
                    model.IsSupperAdmin = entity.RoleIDList.Contains(1) ? true : false;
                    model.Mobile = entity.Mobile;
                    model.Name = entity.Name;
                    model.NickName = entity.NickName;
                    model.RealName = entity.RealName;
                    model.Shortcuts = entity.Shortcuts;
                    model.ShortcutsUrl = entity.ShortcutsUrl;
                    model.WeiXinOpenID = entity.WeiXinOpenID;
                    model.WeiXinLiteOpenID = entity.WeiXinLiteOpenID;
                    model.WeiXinUnionID = entity.WeiXinUnionID;
                    model.UpdateTime = entity.UpdateTime;
                    model.ShopIDList = entity.ShopIDList;
                    model.ModifyPasswordTime = entity.ModifyPasswordTime;
                    if (entity.ShopIDList != null && entity.ShopIDList.Count > 0)
                    {
                        var shopNameList = msSer.GetShopListByIDList(entity.ShopIDList);
                        if (shopNameList != null && shopNameList.Count > 0)
                        {
                            model.ShopName = string.Join(",", shopNameList.Select(o => o.Name).ToList());
                            model.ShopIDList = shopNameList.Select(o => o.ID).ToList();
                        }
                    }
                    model.Createtime = entity.Createtime;
                    model.PayType = entity.PayType;
                    model.LastLoginTime = entity.LastLoginTime;
                    model.Status = entity.Status;
                    model.LastLoginIP = entity.LastLoginIP;
                    model.LoginCount = entity.LoginCount;
                    model.GroupIDList = entity.GroupIDList;
                    model.SubGroupIDList = entity.SubGroupIDList;
                    model.Creator = entity.Creator;
                    model.AuthType = entity.AuthType;
                    model.AuthID = entity.AuthID;
                    #endregion

                    #region 组装数据权限
                    try
                    {
                        var dataPermission = cmsUserSer.GetUserDataPermission(entity.ID);
                        if (dataPermission != null)
                        {
                            model.DataPermission = ModelConverter.ConvertObject<DataPermission, DataPermissionModel>(dataPermission);
                            model.DataPermission.SensitiveFieldNameList = cmsUserSer.GetUserSensitiveFieldList(model.DataPermission.SensitiveFieldList);
                        }

                    }
                    catch { }

                    #endregion

                    result.Data = model;
                }
                else
                {
                    result.Code = CodeEnum.Error;
                }
            }
            else
            {
                result.Message = "token错误" + Token;
                result.Code = CodeEnum.Error;
            }
            return result;
        }
        #endregion

        #region 判断Token是否有效
        /// <summary>
        /// 判断Token是否有效
        /// </summary>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> IsEffective()
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = true;
            if (string.IsNullOrEmpty(Token))
            {
                result.Message = "token为空";
                result.Code = CodeEnum.Error;
                return result;
            }
            var userid = authTokenSer.GetUserIDByToken(Token);
            if (userid < 1)
            {
                result.Message = "token错误";
                result.Code = CodeEnum.Error;
                return result;
            }
            return result;
        }
        #endregion

        #region 修改用户快捷方式
        /// <summary>
        /// 修改用户快捷方式
        /// </summary>
        /// <param name="shortCustModel"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> ModifyShortcuts(ShortcutsModel shortCustModel)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            if (shortCustModel != null && shortCustModel.UserID.HasValue && shortCustModel.UserID.Value > 0)
            {
                cmsUserSer.ModifyShortcuts(shortCustModel);
                result.Data = true;
            }
            else
            {
                result.Message = "参数错误";
                result.Data = false;
            }
            return result;
        }
        #endregion

        #region 根据用户ID修改WeiXinOpenID
        /// <summary>
        /// 根据用户ID修改WeiXinOpenID
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="weiXinOpenID"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> ModifyWeiXinOpenID(long uid, string weiXinOpenID, string lastLoginIP = "")
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            if (uid > 0)
            {
                cmsUserSer.ModifyWeiXinOpenID(uid, weiXinOpenID, lastLoginIP);
                result.Data = true;
            }
            else
            {
                result.Message = "用户ID需大于0";
                result.Data = false;
            }
            return result;
        }
        #endregion

        #region 用户ID查询
        /// <summary>
        /// 根据用户ID查询用户信息
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<CMSUserSModel> GetByID(long userid)
        {
            ResponseModel<CMSUserSModel> result = new ResponseModel<CMSUserSModel>();
            //var userid = authTokenSer.GetUserIDByToken(Token);
            if (userid > 0)
            {
                CMSUser entity = cmsUserSer.GetValidUserByID(userid);
                CMSUserSModel model = new CMSUserSModel();
                if (entity != null)
                {
                    model.Avatar = entity.Avatar;
                    model.City = entity.City;
                    model.Company = entity.Company;
                    model.ID = entity.ID;
                    model.IdentityType = entity.IdentityType;
                    model.GroupIDList = entity.GroupIDList;
                    model.MallIDList = entity.MallIDList;
                    if (entity.MallIDList != null && entity.MallIDList.Count > 0)
                    {
                        List<Mall.GeneralEntity.Mall> mallNameList = msSer.GetMallListByIDList(entity.MallIDList);
                        if (mallNameList != null)
                        {
                            model.MallName = string.Join(",", mallNameList.Select(o => o.Name).ToList());
                            model.MallIDList = mallNameList.Select(o => o.ID).ToList();
                        }
                    }
                    model.IsSupperAdmin = entity.RoleIDList.Contains(1) ? true : false;
                    model.RoleIDList = entity.RoleIDList;
                    model.RoleName = entity.RoleName;
                    model.Mobile = entity.Mobile;
                    model.Name = entity.Name;
                    model.NickName = entity.NickName;
                    model.RealName = entity.RealName;
                    model.ShopIDList = entity.ShopIDList;
                    model.ModifyPasswordTime = entity.ModifyPasswordTime;
                    if (entity.ShopIDList != null && entity.ShopIDList.Count > 0)
                    {
                        var shopNameList = msSer.GetShopListByIDList(entity.ShopIDList);
                        if (shopNameList != null && shopNameList.Count > 0)
                        {
                            model.ShopName = string.Join(",", shopNameList.Select(o => o.Name).ToList());
                            model.ShopIDList = shopNameList.Select(o => o.ID).ToList();
                        }
                    }
                    model.Createtime = entity.Createtime;
                    model.LastLoginTime = entity.LastLoginTime;
                    model.PayType = entity.PayType;
                    model.WeiXinOpenID = entity.WeiXinOpenID;
                    model.WeiXinLiteOpenID = entity.WeiXinLiteOpenID;
                    model.WeiXinUnionID = entity.WeiXinUnionID;
                    model.Status = entity.Status;
                    result.Data = model;
                }
                else
                {
                    result.Code = CodeEnum.Error;
                }
            }
            else
            {
                result.Message = "用户ID大于0";
                result.Code = CodeEnum.Error;
            }
            return result;
        }
        #endregion

        #region 用户ID查询，包含角色、权限信息
        /// <summary>
        /// 根据用户ID查询用户详细信息，包含角色、权限信息
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<CMSUserDetailModel> GetUserDetail(long userid)
        {
            ResponseModel<CMSUserDetailModel> result = new ResponseModel<CMSUserDetailModel>();
            if (userid <= 0)
            {
                result.Message = "请传入正确的用户ID";
                result.Code = CodeEnum.ParameterError;
                return result;
            }

            CMSUser entity = cmsUserSer.GetValidUserByID(userid);
            if (entity == null)
            {
                result.Message = "查无用户";
                result.Code = CodeEnum.Error;
                return result;
            }
            result.Data = Mc.Util.ModelConverter.ConvertObject<CMSUser, CMSUserDetailModel>(entity);
            result.Data.IsSupperAdmin = entity.RoleIDList.Contains(1) ? true : false;

            #region 商场商户
            if (entity.MallIDList != null && entity.MallIDList.Count > 0)
            {
                List<Mall.GeneralEntity.Mall> mallNameList = msSer.GetMallListByIDList(entity.MallIDList);
                if (mallNameList != null && mallNameList.Count > 0)
                {
                    result.Data.MallName = string.Join(",", mallNameList.Select(o => o.Name).ToList());
                    result.Data.MallIDList = mallNameList.Select(o => o.ID).ToList();
                }
            }
            if (entity.ShopIDList != null && entity.ShopIDList.Count > 0)
            {
                var shopNameList = msSer.GetShopListByIDList(entity.ShopIDList);
                if (shopNameList != null && shopNameList.Count > 0)
                {
                    result.Data.ShopName = string.Join(",", shopNameList.Select(o => o.Name).ToList());
                    result.Data.ShopIDList = shopNameList.Select(o => o.ID).ToList();
                }
            }
            #endregion

            #region 权限角色
            if (entity.RoleIDList != null && entity.RoleIDList.Count > 0)
            {
                var roleList = roleService.GetListByIds(entity.RoleIDList);
                if (roleList != null && roleList.Count > 0)
                {
                    result.Data.RoleName = string.Join(",", roleList.Select(o => o.Name).ToList());
                    result.Data.RoleIDList = roleList.Select(o => o.ID).ToList();
                }
                var permissionIdList = new List<long>();
                foreach (var role in roleList)
                {
                    if (role.PermissionIDList != null)
                    {
                        permissionIdList = permissionIdList.Union(role.PermissionIDList).ToList();
                    }
                }
                var permissionList = permissionService.GetListByIds(permissionIdList);
                if (permissionList != null && permissionList.Count > 0)
                {
                    result.Data.PermissionList = Mc.Util.ModelConverter.ConvertObject<List<Permission>, List<PermissionsModel>>(permissionList);
                }
            }
            #endregion

            return result;
        }
        #endregion

        #region 判断用户业务数据是否受限接口
        /// <summary>
        /// 判断用户业务数据是否受限接口
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public bool IsDataControl(long uid, int businessId)
        {
            return cmsUserSer.IsDataControl(uid, businessId);
        }
        #endregion

        #region 账号密码查询（登录）
        /// <summary>
        /// 账号密码登录
        /// </summary>
        [HttpGet]
        [HttpPost]
        public ResponseModel<CMSUserSModel> LoginIn(string userName, string pwd)
        {
            ResponseModel<CMSUserSModel> result = new ResponseModel<CMSUserSModel>();
            var entity = cmsUserSer.GetMPUserByNameAPWord(name: userName, pwd: pwd);
            if (entity != null)
            {
                CMSUserSModel model = new CMSUserSModel();
                model.Avatar = entity.Avatar;
                model.City = entity.City;
                model.Company = entity.Company;
                model.ID = entity.ID;
                model.IdentityType = entity.IdentityType;
                model.MallIDList = entity.MallIDList;
                if (entity.MallIDList != null && entity.MallIDList.Count > 0)
                {
                    List<Mall.GeneralEntity.Mall> mallNameList = msSer.GetMallListByIDList(entity.MallIDList);
                    if (mallNameList != null)
                    {
                        model.MallName = string.Join(",", mallNameList.Select(o => o.Name).ToList());
                        model.MallIDList = mallNameList.Select(o => o.ID).ToList();
                    }
                }
                model.IsSupperAdmin = entity.RoleIDList.Contains(1) ? true : false;
                model.Mobile = entity.Mobile;
                model.Name = entity.Name;
                model.NickName = entity.NickName;
                model.RealName = entity.RealName;
                model.ShopIDList = entity.ShopIDList;
                model.ModifyPasswordTime = entity.ModifyPasswordTime;
                if (entity.ShopIDList != null && entity.ShopIDList.Count > 0)
                {
                    var shopNameList = msSer.GetShopListByIDList(entity.ShopIDList);
                    if (shopNameList != null && shopNameList.Count > 0)
                    {
                        model.ShopName = string.Join(",", shopNameList.Select(o => o.Name).ToList());
                        model.ShopIDList = shopNameList.Select(o => o.ID).ToList();
                    }
                }
                model.Createtime = entity.Createtime;
                model.PayType = entity.PayType;
                model.LastLoginTime = entity.LastLoginTime;
                model.Status = entity.Status;

                result.Data = model;
            }
            else
            {
                result.Code = CodeEnum.Error;
                result.Message = "用户不存在或用户名密码错误！";
            }
            return result;

        }
        #endregion

        #region 判断是否超级用户
        /// <summary>
        /// 判断是否超级用户
        /// </summary>
        /// <param name="userid">用户ID</param>
        /// <param name="rid">角色ID</param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> IsSuperAdmin(long userid, long rid = 0)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = cmsUserSer.IsSuperModelAdmin(uid: userid, rid: rid);
            return result;
        }
        #endregion

        #region 用户名查询
        /// <summary>
        /// 根据用户名称查询
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<CMSUserSModel> GetUserByName(string userName)
        {
            ResponseModel<CMSUserSModel> result = new ResponseModel<CMSUserSModel>();
            CMSUser entity = cmsUserSer.GetUserByName(userName);
            CMSUserSModel model = new CMSUserSModel();
            if (entity != null)
            {
                model.Avatar = entity.Avatar;
                model.City = entity.City;
                model.Company = entity.Company;
                model.ID = entity.ID;
                model.IdentityType = entity.IdentityType;
                model.MallIDList = entity.MallIDList;
                model.Mobile = entity.Mobile;
                model.Name = entity.Name;
                model.NickName = entity.NickName;
                model.RealName = entity.RealName;
                model.PayType = entity.PayType;
                model.ShopIDList = entity.ShopIDList;
                model.Createtime = entity.Createtime;
                model.LastLoginTime = entity.LastLoginTime;
                model.ModifyPasswordTime = entity.ModifyPasswordTime;
                //model.RoleIDList = entity.RoleIDList;
                model.Status = entity.Status;
                result.Data = model;
            }
            else
            {
                result.Data = model;
            }
            return result;
        }
        #endregion

        #region 判断用户名是否存在
        /// <summary>
        /// 判断用户名是否存在
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> IsUserNameExist(string userName)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            CMSUser entity = cmsUserSer.GetUserByName(userName);
            if (entity != null)
            {
                result.Data = true;
            }
            else
            {
                result.Code = CodeEnum.Error;
            }
            return result;
        }
        #endregion

        #region 根据用户名查询所有用户（所有状态）
        /// <summary>
        /// 根据用户名查询所有用户
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<List<CMSUserSModel>> GetAllUserByName(string userName)
        {
            ResponseModel<List<CMSUserSModel>> result = new ResponseModel<List<CMSUserSModel>>();
            var list = cmsUserSer.GetAllUserByName(userName);
            List<CMSUserSModel> returnList = new List<CMSUserSModel>();
            if (list != null && list.Count > 0)
            {
                foreach (var entity in list)
                {
                    CMSUserSModel model = new CMSUserSModel();
                    model.Avatar = entity.Avatar;
                    model.City = entity.City;
                    model.Company = entity.Company;
                    model.ID = entity.ID;
                    model.IdentityType = entity.IdentityType;
                    model.MallIDList = entity.MallIDList;
                    model.Mobile = entity.Mobile;
                    model.Name = entity.Name;
                    model.NickName = entity.NickName;
                    model.RealName = entity.RealName;
                    model.ShopIDList = entity.ShopIDList;
                    model.Createtime = entity.Createtime;
                    model.PayType = entity.PayType;
                    model.LastLoginTime = entity.LastLoginTime;
                    model.ModifyPasswordTime = entity.ModifyPasswordTime;
                    model.Status = entity.Status;
                    returnList.Add(model);
                }
                result.Data = returnList;
                result.Code = CodeEnum.Success;
            }
            else
            {
                result.Data = returnList;
            }
            return result;
        }
        #endregion

        #region 根据手机号查询所有用户（所有状态）
        /// <summary>
        /// 根据手机号查询所有用户
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<List<CMSUserSModel>> GetAllUserByMobile(string mobile)
        {
            ResponseModel<List<CMSUserSModel>> result = new ResponseModel<List<CMSUserSModel>>();
            var list = cmsUserSer.GetAllUserByMobile(mobile);
            List<CMSUserSModel> returnList = new List<CMSUserSModel>();
            if (list != null && list.Count > 0)
            {
                foreach (var entity in list)
                {
                    CMSUserSModel model = new CMSUserSModel();
                    model.Avatar = entity.Avatar;
                    model.City = entity.City;
                    model.Company = entity.Company;
                    model.ID = entity.ID;
                    model.IdentityType = entity.IdentityType;
                    model.MallIDList = entity.MallIDList;
                    model.Mobile = entity.Mobile;
                    model.Name = entity.Name;
                    model.NickName = entity.NickName;
                    model.PayType = entity.PayType;
                    model.RealName = entity.RealName;
                    model.ShopIDList = entity.ShopIDList;
                    model.Createtime = entity.Createtime;
                    model.LastLoginTime = entity.LastLoginTime;
                    model.ModifyPasswordTime = entity.ModifyPasswordTime;
                    model.Status = entity.Status;
                    returnList.Add(model);
                }
                result.Data = returnList;
                result.Code = CodeEnum.Success;
            }
            else
            {
                result.Data = returnList;
            }
            return result;
        }
        #endregion

        #region 判断手机号是否存在
        /// <summary>
        /// 判断手机号是否存在
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> IsUserMobileExists(string mobile)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = cmsUserSer.IsUserMobileExists(mobile);
            return result;
        }
        #endregion

        #region 新增用户
        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> CmsUserAdd(CMSUserSModel cmsUser)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = false;

            //判断用户名是否已经存在
            var searchUser = cmsUserSer.GetUserByName(cmsUser.Name);
            if (searchUser != null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "用户名已存在";
                return result;
            }

            if (cmsUser != null)
            {
                try
                {
                    CMSUser user = new CMSUser();
                    user.Avatar = cmsUser.Avatar;
                    user.City = cmsUser.City;
                    user.Company = cmsUser.Company;
                    user.IdentityType = cmsUser.IdentityType;
                    user.LastLoginTime = cmsUser.LastLoginTime;
                    user.MallIDList = cmsUser.MallIDList;
                    user.Mobile = cmsUser.Mobile;
                    user.Name = cmsUser.Name;
                    user.NickName = cmsUser.NickName;
                    user.RealName = cmsUser.RealName;
                    user.Password = cmsUser.UserAddPassword;
                    user.PayType = cmsUser.PayType;
                    user.ShopIDList = cmsUser.ShopIDList;
                    user.Status = cmsUser.Status;
                    user.RoleIDList = cmsUser.RoleIDList;
                    user.ModifyPasswordTime = DateTime.Now;

                    cmsUserSer.CmsUserAdd(cmsUser: user);

                    result.Data = true;
                }
                catch
                {
                    result.Code = CodeEnum.Error;
                }
            }
            else
            {
                result.Code = CodeEnum.Error;
            }

            return result;
        }
        #endregion

        #region 20160718add 应用于活动平台供应商用户新增
        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<CMSUserSModel> SupplierUserInsert(CMSUserSModel cmsUser)
        {
            ResponseModel<CMSUserSModel> result = new ResponseModel<CMSUserSModel>();

            //判断用户名是否已经存在
            var searchUser = cmsUserSer.GetUserByName(cmsUser.Name);
            if (searchUser != null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "用户名已存在";
                return result;
            }

            if (cmsUser != null)
            {
                try
                {
                    CMSUser user = new CMSUser();
                    user.Avatar = cmsUser.Avatar;
                    user.City = cmsUser.City;
                    user.Company = cmsUser.Company;
                    user.IdentityType = cmsUser.IdentityType;
                    user.LastLoginTime = cmsUser.LastLoginTime;
                    user.MallIDList = cmsUser.MallIDList;
                    user.Mobile = cmsUser.Mobile;
                    user.Name = cmsUser.Name;
                    user.NickName = cmsUser.NickName;
                    user.RealName = cmsUser.RealName;
                    user.Password = cmsUser.UserAddPassword;
                    user.PayType = cmsUser.PayType;
                    user.ShopIDList = cmsUser.ShopIDList;
                    user.Status = cmsUser.Status;
                    user.RoleIDList = cmsUser.RoleIDList;
                    user.UpdateTime = cmsUser.UpdateTime;

                    cmsUserSer.CmsUserAdd(cmsUser: user);

                    cmsUser.ID = user.ID;
                    result.Data = cmsUser;
                }
                catch
                {
                    result.Code = CodeEnum.Error;
                }
            }
            else
            {
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 注销供应商用户
        /// </summary>
        /// <param name="sid">供应商ID</param>
        /// <param name="delOrRecover">注销还是恢复,默认删除</param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> SupplierDel(long sid, bool delOrRecover = true)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = false;
            if (string.IsNullOrEmpty(Token))
            {
                result.Message = "token为空";
                result.Code = CodeEnum.Error;
                return result;
            }
            var userid = authTokenSer.GetUserIDByToken(Token);
            if (userid <= 0)
            {
                result.Message = "token错误" + Token;
                result.Code = CodeEnum.Error;
                return result;
            }
            CMSUser entity = cmsUserSer.GetValidUserByID(userid);
            if (entity == null)
            {
                result.Message = "找不到相关用户";
                result.Code = CodeEnum.Error;
                return result;
            }
            result.Data = cmsUserSer.DelSupplier(sid: sid, opid: entity.ID, opuser: entity.Name, delOrRecover: delOrRecover);

            return result;
        }

        #endregion

        #region 新增商场时插入数据
        /// <summary>
        ///  
        /// </summary>
        /// <param name="uName"></param>
        /// <param name="pwd"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> MallUserAdd(CMSUserSModel cmsUser)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = false;

            var roleIDStr = ConfigurationManager.AppSettings["MallRoleID"];
            if (string.IsNullOrEmpty(roleIDStr))
            {
                result.Code = CodeEnum.Error;
                result.Message = "缺少角色配置";
                return result;
            }
            if (!validateNum(roleIDStr))
            {
                result.Code = CodeEnum.Error;
                result.Message = "角色配置错误";
                return result;
            }
            if (string.IsNullOrEmpty(cmsUser.Name) || string.IsNullOrEmpty(cmsUser.UserAddPassword) || cmsUser.MallIDList == null || cmsUser.MallIDList.Count == 0 || (cmsUser.MallIDList.Count == 1 && cmsUser.MallIDList.Contains(0)))
            {
                result.Code = CodeEnum.Error;
                result.Message = "参数错误";
                return result;
            }
            //判断用户名是否已经存在
            var searchUser = cmsUserSer.GetUserByName(cmsUser.Name);
            if (searchUser != null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "用户名已存在";
                return result;
            }
            //var mallIDList=new List<long>();
            //mallIDList.Add(mid);

            var roleIDList = new List<long>();
            roleIDList.Add(Convert.ToInt64(roleIDStr));

            CMSUser user = new CMSUser();
            user.IdentityType = Enum.CMSUserType.MallUser;
            user.MallIDList = cmsUser.MallIDList;
            user.Name = cmsUser.Name;
            user.Password = cmsUser.UserAddPassword;
            user.RoleIDList = roleIDList;

            cmsUserSer.CmsUserAdd(cmsUser: user);
            result.Data = true;
            return result;
        }

        #endregion 

        #region 验证文本框输入为整数
        /// <summary>
        /// 验证文本框输入为整数
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool validateNum(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, "^[0-9]*$");
        }
        #endregion 

        #region 根据角色名称查询角色

        /// <summary>
        /// 根据角色名称查询
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<RoleModel> GetRoleByName(string roleName)
        {
            ResponseModel<RoleModel> result = new ResponseModel<RoleModel>();
            Role role = cmsUserSer.GetRoleByName(roleName: roleName);
            if (role != null)
            {
                RoleModel roleModel = new RoleModel();
                roleModel.ID = role.ID;
                roleModel.CreateTime = role.CreateTime;
                roleModel.CmsUserID = role.CmsUserID;
                roleModel.CmsUserName = role.CmsUserName;
                roleModel.Desc = role.Desc;
                roleModel.MallID = role.MallID;
                roleModel.Name = role.Name;
                roleModel.PermissionIDList = role.PermissionIDList;
                roleModel.UpdateTime = role.UpdateTime;
                result.Data = roleModel;
            }
            else
            {
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        #endregion

        #region 清除Token
        /// <summary>
        /// 清除Token
        /// </summary>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> ClearToken()
        {
            var result = new ResponseModel<bool>();
            try
            {
                result.Data = authTokenSer.ClearAuthToken(Token);
            }
            catch
            {
                result.Code = CodeEnum.Error;
                result.Data = false;
            }
            return result;
        }
        #endregion

        #region 查询商场/商家名称
        /// <summary>
        /// 查询商场/商家名称
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="shopID">商家</param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<string> GetNameByID(long mallID = 0, long shopID = 0)
        {
            ResponseModel<string> result = new ResponseModel<string>();
            result.Data = msSer.GetNameByID(mallID: mallID, shopID: shopID);
            return result;
        }
        #endregion

        #region 获取授权登录地址
        /// <summary>
        /// 获取授权登录地址
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public string GetAcceptUrl()
        {
            return ConfigurationManager.AppSettings["SiteDomain_CMSAuthWebSite"].ToString() + "Home/AcceptCode";
        }
        #endregion

        #region  修改用户信息

        #region 用户头像修改，用户真实姓名修改，用户手机号码修改
        /// <summary>
        /// 修改用户信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> ModifyUserInfo(UserParam param)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            if (param.ParaType < 1 || string.IsNullOrEmpty(param.ParaValue) || param.UserID < 1)
            {
                result.Message = "参数错误";
                result.Code = CodeEnum.ParameterError;
                return result;
            }
            if (string.IsNullOrEmpty(Token))
            {
                result.Message = "获取token错误";
                result.Code = CodeEnum.Error;
                return result;
            }
            var userid = authTokenSer.GetUserIDByToken(Token);
            if (userid != param.UserID)
            {
                result.Message = "用户ID不匹配";
                result.Code = CodeEnum.Error;
                return result;
            }
            if (param.ParaType > 3)
            {
                result.Message = "参数类型错误";
                result.Code = CodeEnum.Error;
                return result;
            }
            if (param.ParaType == 3)
            {
                /* 判断是否手机号 */
            }
            switch (param.ParaType) //1：修改用户图像，2：用户真是姓名修改，3：用户手机号修改
            {
                case 1:
                    result.Data = cmsUserSer.ModifyAvatar(userId: userid, avatar: param.ParaValue);
                    break;
                case 2:
                    result.Data = cmsUserSer.ModifyRealName(userId: userid, realName: param.ParaValue);
                    break;
                case 3:
                    result.Data = cmsUserSer.ModifyMobile(userId: userid, mobile: param.ParaValue);
                    break;
            }
            if (result.Data == false)
            {
                result.Message = "修改失败";
                result.Code = CodeEnum.Error;
                return result;
            }
            result.Code = CodeEnum.Success;
            return result;
        }

        /// <summary>
        /// 修改用户信息(手机号与真实姓名)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> ModifyCMSUser(UserInfoParam param)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            if (param.UserID < 1)
            {
                result.Message = "参数错误";
                result.Code = CodeEnum.Error;
                return result;
            }
            result.Data = cmsUserSer.ModifyRealNameAPhone(userId: param.UserID, mobile: param.Mobile, realName: param.RealName);

            if (result.Data == false)
            {
                result.Message = "修改失败";
                result.Code = CodeEnum.Error;
                return result;
            }
            result.Code = CodeEnum.Success;
            return result;
        }


        #endregion

        #endregion

        #region 第三方认证新增用户
        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<long> CmsUserAdd2(CMSUserSModel cmsUser)
        {
            ResponseModel<long> result = new ResponseModel<long>();

            if (cmsUser != null)
            {
                try
                {
                    CMSUser user = new CMSUser
                    {

                        Name = cmsUser.Name,
                        NickName = cmsUser.NickName,
                        RealName = cmsUser.RealName,
                        Password = cmsUser.UserAddPassword,
                        Mobile = cmsUser.Mobile,
                        Avatar = cmsUser.Avatar,
                        City = cmsUser.City,
                        Company = cmsUser.Company,
                        IdentityType = cmsUser.IdentityType,
                        LastLoginTime = DateTime.Now,
                        MallIDList = cmsUser.MallIDList,
                        MallName = cmsUser.MallName,
                        GroupIDList = cmsUser.GroupIDList,
                        SubGroupIDList = cmsUser.SubGroupIDList,
                        ShopIDList = cmsUser.ShopIDList,
                        ShopName = cmsUser.ShopName,
                        SiteType = cmsUser.SiteType,
                        RoleName = cmsUser.RoleName,
                        PayType = cmsUser.PayType,
                        Status = cmsUser.Status,
                        RoleIDList = cmsUser.RoleIDList,
                        IsActivation = cmsUser.IsActivation,
                        AuthType = cmsUser.AuthType,
                        AuthID = cmsUser.AuthID,
                        Email = cmsUser.Email,
                        Creator = cmsUser.Creator,
                        CreatorID = cmsUser.CreatorID,
                        Createtime = DateTime.Now,
                        Updator = cmsUser.Updator,
                        UpdatorID = cmsUser.UpdatorID,
                        UpdateTime = DateTime.Now,
                        ModifyPasswordTime = DateTime.Now,
                        Flag = 1
                       
                    };
                    cmsUserSer.CmsUserAdd(cmsUser: user);
                    result.Data = user.ID;
                }
                catch
                {
                    result.Code = CodeEnum.Error;
                }
            }
            else
            {
                result.Code = CodeEnum.Error;
            }

            return result;
        }
        #endregion

        #region 后台用户列表查询
        [HttpPost]
        public ResponseModel<BasePageModel<CMSUserSModel>> GetUserListByMID(GetUserListByMIDParam request)
        {
            if (request == null || (request.MallID <= 0 && request.ShopID <= 0))
            {
                return new ResponseModel<BasePageModel<CMSUserSModel>>
                {
                    Code = CodeEnum.ParameterError,
                    Message = CodeEnum.ParameterError.GetDescription()
                };
            }
            var userResult = cmsUserSer.GetListByMID(request.MallID, request.ShopID, request.Status, request.PageSize, request.PageIndex);
            if (userResult == null || userResult.Item1 == null || userResult.Item1.Count == 0 || userResult.Item2 == 0)
            {
                return new ResponseModel<BasePageModel<CMSUserSModel>>
                {
                    Code = CodeEnum.DataIsNull,
                    Message = CodeEnum.DataIsNull.GetDescription()
                };
            }
            var mallName = msSer.GetNameByID(mallID: request.MallID);
            var modelList = ConvertListModel(userResult.Item1);
            if (!string.IsNullOrWhiteSpace(mallName))
            {
                modelList.ForEach(x => { x.MallName = mallName; });
            }
            return new ResponseModel<BasePageModel<CMSUserSModel>>
            {
                Code = CodeEnum.Success,
                Message = CodeEnum.Success.GetDescription(),
                Data = new BasePageModel<CMSUserSModel>
                {
                    DataList = modelList,
                    TotalCount = userResult.Item2
                }
            };
        }
        #endregion

        #region 后台用户模糊搜索【开放平台特需接口】
        [HttpPost]
        public ResponseModel<List<CMSUserSModel>> SearchUser(SearchUserParam request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Key))
            {
                return new ResponseModel<List<CMSUserSModel>>
                {
                    Code = CodeEnum.ParameterError,
                    Message = CodeEnum.ParameterError.GetDescription()
                };
            }
            var userList = cmsUserSer.SearchUser(request.Key, request.SearchCount);
            return new ResponseModel<List<CMSUserSModel>>
            {
                Code = CodeEnum.Success,
                Data = ConvertListModel(userList)
            };
        }
        #endregion 

        #region private  类型转换

        private CMSUserSModel ConvertModel(CMSUser user)
        {
            if (user != null)
            {
                return Mc.Util.ModelConverter.ConvertObject<CMSUser, CMSUserSModel>(user);
            }
            else
            {
                return null;
            }
        }
        private List<CMSUserSModel> ConvertListModel(List<CMSUser> userlist)
        {
            if (userlist != null && userlist.Count > 0)
            {
                return Mc.Util.ModelConverter.ConvertObject<List<CMSUser>, List<CMSUserSModel>>(userlist);
            }
            else
            {
                return null;
            }
        }
        #endregion
    }
}
