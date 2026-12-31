using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostWeb.Controllers
{
    public class UserController : BaseApiController
    {
        private static AuthTokenService authTokenSer = new AuthTokenService();
        private static CMSUserService cmsUserSer = new CMSUserService();
        private static MallShopService msSer = new MallShopService();

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="token">用户token</param>
        /// <returns></returns>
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
                    model.Avatar = entity.Avatar;
                    model.City = entity.City;
                    model.Company = entity.Company;
                    model.ID = entity.ID;
                    model.RoleIDList = entity.RoleIDList;
                    model.RoleName = entity.RoleName;
                    model.IdentityType = entity.IdentityType;
                    model.MallIDList = entity.MallIDList;
                    model.Mobile = entity.Mobile;
                    model.Name = entity.Name;
                    model.NickName = entity.NickName;
                    model.RealName = entity.RealName;
                    model.Shortcuts = entity.Shortcuts;
                    model.ShortcutsUrl = entity.ShortcutsUrl;
                    model.WeiXinOpenID = entity.WeiXinOpenID;
                    model.ShopIDList = entity.ShopIDList;
                    model.Createtime = entity.Createtime;
                    model.PayType = entity.PayType;
                    model.LastLoginTime = entity.LastLoginTime;
                    model.Status = entity.Status;
                    model.LastLoginIP = entity.LastLoginIP;
                    model.LoginCount = entity.LoginCount;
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

        /// <summary>
        /// 修改用户快捷方式
        /// </summary>
        /// <param name="shortCustModel"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 根据用户ID修改WeiXinOpenID
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="weiXinOpenID"></param>
        /// <returns></returns>
        public ResponseModel<bool> ModifyWeiXinOpenID(long uid, string weiXinOpenID,string lastLoginIP="")
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            if (uid > 0)
            {
                cmsUserSer.ModifyWeiXinOpenID(uid, weiXinOpenID,lastLoginIP);
                result.Data= true;
            }
            else
            {
                result.Message = "用户ID需大于0";
                result.Data = false;
            }
            return result;
        }

        /// <summary>
        /// 根据用户ID查询用户信息
        /// </summary>
        /// <param name="uid"></param>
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
                    model.MallIDList = entity.MallIDList;
                    model.Mobile = entity.Mobile;
                    model.Name = entity.Name;
                    model.NickName = entity.NickName;
                    model.RealName = entity.RealName;
                    model.ShopIDList = entity.ShopIDList;
                    model.Createtime = entity.Createtime;
                    model.LastLoginTime = entity.LastLoginTime;
                    model.PayType = entity.PayType;
                    //model.RoleIDList = entity.RoleIDList;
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

        /// <summary>
        /// 根据条件查询用户数据
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="shopId"></param>
        /// <param name="city"></param>
        /// <param name="company"></param>
        /// <param name="status"></param>
        /// <param name="keywords"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        //[HttpPost]
        //public ResponseModel<CMSUserListModel> CmsUserList(UserIncomModel userIncomModel)
        //{
        //    var result = new ResponseModel<CMSUserListModel>();
        //    result.Data=cmsUserSer.PostUserList(userIncomModel);
        //    return result;
        //}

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
                model.Mobile = entity.Mobile;
                model.Name = entity.Name;
                model.NickName = entity.NickName;
                model.RealName = entity.RealName;
                model.ShopIDList = entity.ShopIDList;
                model.Createtime = entity.Createtime;
                model.PayType = entity.PayType;
                model.LastLoginTime = entity.LastLoginTime;
                model.Status = entity.Status;

                result.Data = model;
            }
            return result;

        }

        /// <summary>
        /// 判断是否超级用户
        /// </summary>
        /// <param name="userid">用户ID</param>
        /// <param name="rid">角色ID</param>
        /// <returns></returns>
        [HttpGet]
        public ResponseModel<bool> IsSuperAdmin(long userid,long rid=0)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = cmsUserSer.IsSuperModelAdmin(uid: userid, rid: rid);
            return result;
        }

        /// <summary>
        /// 根据用户名称查询
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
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

        /// <summary>
        /// 判断用户名是否存在
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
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

        /// <summary>
        /// 根据用户名查询所有用户
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        public ResponseModel<List<CMSUserSModel>> GetAllUserByName(string userName)
        {
            ResponseModel<List<CMSUserSModel>> result = new ResponseModel<List<CMSUserSModel>>();
            var list = cmsUserSer.GetAllUserByName(userName);
            List<CMSUserSModel> returnList = new List<CMSUserSModel>();
            if (list != null && list.Count>0)
            {
                foreach(var entity in list)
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

        /// <summary>
        /// 根据用户名查询所有用户
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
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



        /// <summary>
        /// 判断用户手机是否存在
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [HttpGet]
        public ResponseModel<bool> IsUserMobileExists(string mobile)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = cmsUserSer.IsUserMobileExists(mobile);
            return result;
        }

        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<bool> CmsUserAdd(CMSUserSModel cmsUser)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            result.Data = false;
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



        #region 角色

        /// <summary>
        /// 根据角色名称查询
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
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

        /// <summary>
        /// 清除Code
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        [HttpGet]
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

        [HttpGet]
        /// <summary>
        /// 根据ID查询名称(商家或商场)
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="shopID">商家</param>
        /// <returns></returns>
        public ResponseModel<string> GetNameByID(long mallID=0, long shopID=0)
        {
            ResponseModel<string> result = new ResponseModel<string>();
            result.Data = msSer.GetNameByID(mallID: mallID, shopID: shopID);
            return result;
        }

        /// <summary>
        /// 获取授权登录地址
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public string GetAcceptUrl()
        {
            return ConfigurationManager.AppSettings["SiteDomain_CMSAuthWebSite"].ToString() + "Home/AcceptCode";
        }
    }
}
