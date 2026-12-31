using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;

namespace Mc.MPUserIdentity.AuthService.Client
{
    /// <summary>
    /// AuthAPIClient
    /// </summary>
    public class AuthAPIClient
    {
        #region GetInstance

        //private static Lazy<AuthAPIClient> _instance = new Lazy<AuthAPIClient>(() => new AuthAPIClient(WebConfig.SiteDomain_Auth));
        private static AuthAPIClient _instance = null;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static AuthAPIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行AuthAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Raven.Rpc.IContractModel.RequestModel requestModel
        {
            get { return new Raven.Rpc.IContractModel.RequestModel(); }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private AuthAPIClient(RpcHttpClient client)
        {
            this._client = client;
            this._client.DefaultUrlParametersHandler += _instance_DefaultUrlParametersHandler;
            this._client.ErrorResponseHandler += _instance_ErrorResponseHandler;
        }

        #endregion

        private RpcHttpClient _client;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new AuthAPIClient(client);
        }

        private static void _instance_DefaultUrlParametersHandler(ref IDictionary<string, string> urlParameters)
        {
            urlParameters["_token"] = WebSiteAuth.GetToken();
        }


        private static object _instance_ErrorResponseHandler(Exception ex, RpcContext rpcContext)
        {
            return new ResponseModel() { Code = CodeEnum.Error, Message = ex != null ? ex.Message : "" };
        }

        ///// <summary>
        ///// FurnishDefaultParameters
        ///// </summary>
        ///// <returns></returns>
        //protected override IDictionary<string, string> FurnishDefaultParameters()
        //{
        //    return new Dictionary<string, string> { { "_token", HttpContextData.Token } };
        //}

        ///// <summary>
        ///// ErrorResponseHandler
        ///// </summary>
        ///// <typeparam name="T"></typeparam>
        ///// <param name="result"></param>
        ///// <param name="httpResponse"></param>
        //protected override void ErrorResponseHandler<T>(ref T result, HttpResponseMessage httpResponse)
        //{
        //    result = new ResponseModel() { Code = CodeEnum.Error } as T;
        //    base.ErrorResponseHandler<T>(ref result, httpResponse);
        //}


        #region  查询

        /// <summary>
        /// 获取CMSUser
        /// </summary>
        /// <returns></returns>
        public string GetTokenByTicket(string ticket)
        {
            var data = new Dictionary<string, string>();
            data["ticket"] = ticket;
            var result = _client.Post<ResponseModel<string>>(AuthAPIUrlConfig.AuthToken_GetByTicket, data);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
                return result.Data;
            else
                return null;
        }

        /// <summary>
        /// 获取用户Token
        /// </summary>
        /// <returns></returns>
        public string GetUserToken(long uid, int siteID)
        {
            string url = string.Format(AuthAPIUrlConfig.AuthToken_GetUserToken, uid, siteID);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<string>>(url, requestModel);
            //var result = _client.Post<ResponseModel<string>>(url, data);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
                return result.Data;
            else
                return null;
        }
        /// <summary>
        /// 验证用户Token，返回有效的用户Token
        /// </summary>
        /// <returns></returns>
        public string CheckUserToken(long uid)
        {
            string url = string.Format(AuthAPIUrlConfig.AuthToken_CheckUserToken, uid);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<string>>(url, requestModel);
            return result.Data;

        }


        /// <summary>
        /// 获取CMSUser
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCMSUser(string token)
        {
            var data = new Dictionary<string, string>();
            data["_token"] = token;
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(AuthAPIUrlConfig.User_Get, requestModel);
            //var result = _client.Post<ResponseModel<CMSUserSModel>>(AuthAPIUrlConfig.User_Get, data);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        /// <summary>
        /// 判断Token 是否有效
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool TokenIsEffective(string token)
        {
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(AuthAPIUrlConfig.User_IsEffective, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 判断用户业务数据是否受限
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="businessId">业务ID</param>
        /// <returns></returns>
        public bool IsDataControl(long uid, int businessId)
        {
            string url = string.Format(AuthAPIUrlConfig.User_IsDataControl, uid, businessId);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            if (result.Code == CodeEnum.Success)
                return result.Data;
            else
                return false;
        }

        /// <summary>
        /// 登录方法
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel LoginCMSUser(string userName, string pwd)
        {
            string url = string.Format(AuthAPIUrlConfig.User_LoginIn, userName, pwd);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        /// <summary>
        /// 通过ID修改微信ID
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public bool ModifyWeiXinOpenID(long uid, string openid, string lastLoginIP = "")
        {
            string url = string.Format(AuthAPIUrlConfig.User_Modify_WXOpenID, uid, openid, lastLoginIP);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 通过ID查询商场名称或商户名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <returns></returns>
        public string GetNameByID(long? mallID = 0, long? shopID = 0)
        {
            string url = string.Format(AuthAPIUrlConfig.MOrSName, mallID.Value, shopID.Value);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<string>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return "";
        }

        /// <summary>
        /// 修改用户快捷方式
        /// </summary>
        /// <param name="shortCustModel"></param>
        /// <returns></returns>
        public bool ModifyShortcuts(ShortcutsModel shortCustModel)
        {
            var result = _client.Post<ShortcutsModel, ResponseModel<bool>>(AuthAPIUrlConfig.User_Modify_Shortcuts, shortCustModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        //public bool ModifyShortcuts()
        //{
        //    _client.Put<>
        //}

        /// <summary>
        /// 获取CMSUser通过ID
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCmsUserByID(long userId)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Get_ID, userId);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }
        /// <summary>
        /// 获取CMSUser通过ID（包含权限）
        /// </summary>
        /// <returns></returns>
        public CMSUserDetailModel GetCmsUserDetailByID(long userId)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Get_Detail, userId);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserDetailModel>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }


        /// <summary>
        /// 获取用户列表通过条件
        /// </summary>
        /// <returns></returns>        
        //public CMSUserListModel CmsUserList(UserIncomModel userIncomModel)
        //{
        //    var result = _client.Post<UserIncomModel, ResponseModel<CMSUserListModel>>(AuthAPIUrlConfig.User_list, userIncomModel);
        //    if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
        //    {
        //        return result.Data;
        //    }
        //    else
        //        return null;
        //}


        /// <summary>
        /// 获取CMSUser通过Name
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCMSUserByName(string userName)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Get_Name, userName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        #region 20160822add

        /// <summary>
        /// 查询商场用户
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="perName"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public List<CMSUserSModel> GetMallUser(long mid, string perName, int siteID)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Get_Mid, mid, siteID, perName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<CMSUserSModel>>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        #endregion 

        /// <summary>
        /// 获取所有CMSUser通过Name
        /// </summary>
        /// <returns></returns>
        public List<CMSUserSModel> GetAllCMSUserByName(string userName)
        {
            string url = string.Format(AuthAPIUrlConfig.AllUser_Get_Name, userName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<CMSUserSModel>>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        /// <summary>
        /// 判断用户名称是否存在
        /// </summary>
        /// <returns></returns>
        public bool UserNameIsExists(string userName)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Dclare_Name, userName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 获取所有CMSUser通过Mobile
        /// </summary>
        /// <returns></returns>
        public List<CMSUserSModel> GetAllCMSUserByMobile(string mobile)
        {
            string url = string.Format(AuthAPIUrlConfig.AllUser_Get_Mobile, mobile);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<CMSUserSModel>>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        /// <summary>
        /// 判断用户手机是否存在
        /// </summary>
        /// <returns></returns>
        public bool UserMobileIsExists(string mobile)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Dclare_Mobile, mobile);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 角色名称查询
        /// </summary>
        /// <returns></returns>
        public RoleModel GetRoleByName(string roleName)
        {
            string url = string.Format(AuthAPIUrlConfig.Dclare_RoleName, roleName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<RoleModel>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        /// <summary>
        /// 插入用户数据
        /// </summary>
        /// <returns></returns>
        public bool CmsUserInsert(CMSUserSModel cmsUser)
        {
            var result = _client.Post<CMSUserSModel, ResponseModel<bool>>(AuthAPIUrlConfig.User_Insert, cmsUser);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 插入用户数据并返回message
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public ResponseModel<bool> UserInsert(CMSUserSModel cmsUser)
        {
            return _client.Post<CMSUserSModel, ResponseModel<bool>>(AuthAPIUrlConfig.Mall_UserIns, cmsUser);
        }


        /// <summary>
        /// 第三方认证插入用户
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public ResponseModel<long> User_Insert2(CMSUserSModel cmsUser)
        {
            return _client.Post<CMSUserSModel, ResponseModel<long>>(AuthAPIUrlConfig.User_Insert2, cmsUser);
        }


        /// <summary>
        /// 应用于活动平台供应商用户新增
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public ResponseModel<CMSUserSModel> SupplierUserInsert(CMSUserSModel cmsUser)
        {
            return _client.Post<CMSUserSModel, ResponseModel<CMSUserSModel>>(AuthAPIUrlConfig.User_SupplierUserInsert, cmsUser);
        }

        /// <summary>
        /// 删除供应商(注销)
        /// </summary>
        /// <param name="supplierID"></param>
        /// <param name="delOrRecover">注销还是恢复,默认删除</param>
        /// <returns></returns>
        public ResponseModel<bool> SupplierDel(long supplierID, bool delOrRecover = true)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Del_Supplier, supplierID, delOrRecover);
            return _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
        }


        /// <summary>
        /// 获取用户权限列表
        /// </summary>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public List<PermissionsModel> GetUserPermission(int? siteID = 0)
        {
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<PermissionsModel>>>(string.Format(AuthAPIUrlConfig.Permission_GetUserPermission, siteID), requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        /// <summary>
        /// 数组判断用户权限返回权限名称
        /// </summary>
        /// <param name="permissionList"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public List<string> GetNameListByPermissionName(string permissionList, int? siteID = 0)
        {
            var data = new Dictionary<string, string>();
            //data["permissionName"] = permissionList;
            //data["siteID"] = siteID+"";
            string url = string.Format(AuthAPIUrlConfig.Name_List_Get, permissionList, siteID);

            var result = _client.Post<ResponseModel<List<string>>>(url, data);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }


        /// <summary>
        /// 判断是否超级用户
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="rid"></param>
        /// <returns></returns>
        public bool IsSuperModelAdmin(long userid, long rid = 0)
        {
            string url = string.Format(AuthAPIUrlConfig.IsSupperAdmin, userid, rid);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 判断用户密码是否有效
        /// </summary>
        /// <param name="getAuthConfigModel"></param>
        /// <returns></returns>
        public bool IsPasswordEffect(GetAuthConfigModel getAuthConfigModel)
        {
            var result = _client.Post<GetAuthConfigModel, ResponseModel<bool>>(AuthAPIUrlConfig.DeclareUserIsPassInValidCycle, getAuthConfigModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 清除Cookie(临时Code)
        /// </summary>
        /// <returns></returns>
        public bool Logout()
        {
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(AuthAPIUrlConfig.Logout_Usert, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 判断用户是否有权限
        /// </summary>
        /// <param name="permission"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public bool HavePermission(string permission, int? siteID = 0)
        {
            string url = string.Format(AuthAPIUrlConfig.Has_Permission_Get, permission, siteID);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 判断指定用户是否有权限
        /// </summary>
        /// <param name="permission"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public bool AppointHavePermission(long userID, string permission, int? siteID = 0)
        {
            string url = string.Format(AuthAPIUrlConfig.Appoint_Has_Permission_Get, userID, permission, siteID);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }
        #endregion

        #region 

        /// <summary>
        /// 查询平台信息
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="mgroupId"></param>
        /// <returns></returns>
        public PlatformModel GetPlatformInfo(long? shopId, long? mallId, long? mgroupId)
        {
            string url = string.Format(AuthAPIUrlConfig.Platform_GetInfo, shopId, mallId, mgroupId);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<PlatformModel>>(url, requestModel);
            if (result.Code == global::Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        #endregion

        #region 修改用户相关信息

        /// <summary>
        /// 修改用户快捷方式
        /// </summary>
        /// <param name="param">用户参数</param>
        /// <returns></returns>
        public ResponseModel<bool> ModifyUserInfo(UserParam param)
        {
            var result = _client.Post<UserParam, ResponseModel<bool>>(AuthAPIUrlConfig.Modify_UserInfo, param);
            return result;
        }

        /// <summary>
        /// 修改用户快捷方式
        /// </summary>
        /// <param name="param">用户参数</param>
        /// <returns></returns>
        public ResponseModel<bool> ModifyCMSUser(UserInfoParam param)
        {
            var result = _client.Post<UserInfoParam, ResponseModel<bool>>(AuthAPIUrlConfig.Modify_CmsUser, param);
            return result;
        }
        #endregion

        /// <summary>
        /// 在一定区域内查询用户所拥有的权限点
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public ResponseModel<List<AuthorityEntity>> GetAuthorityList(AuthorityParam param)
        {
            var result = _client.Post<AuthorityParam, ResponseModel<List<AuthorityEntity>>>(AuthAPIUrlConfig.Get_Authority, param);
            return result;
        }

        /// <summary>
        /// 在某些站点下查询用户所拥有的权限点
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public ResponseModel<List<AuthorityEntity>> GetAuthorityListBySiteIDList(AuthorityParam param)
        {
            var result = _client.Post<AuthorityParam, ResponseModel<List<AuthorityEntity>>>(AuthAPIUrlConfig.Get_AuthorityBySiteIDList, param);
            return result;
        }

        /// <summary>
        /// 后台用户扫码
        /// </summary>
        /// <returns></returns>
        public OPService.ContractModel.WeixinContentResponse CallBackScanMPUserCode()
        {
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, OPService.ContractModel.WeixinContentResponse>(AuthAPIUrlConfig.MpUserScanCode, requestModel);
            return result;
        }

        /// <summary>
        /// 根据商场ID查询维保信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ResponseModel<bool> GetMaintenanceByMallID(long mallId)
        {
            string url = string.Format(AuthAPIUrlConfig.GetMaintenanceByMallID, mallId);
            return _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
        }

        /// <summary>
        /// 查询商场、商家用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<BasePageModel<CMSUserSModel>> GetUserListByMID(GetUserListByMIDParam request)
        {
            string url = AuthAPIUrlConfig.GetUserListByMID;
            return _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<BasePageModel<CMSUserSModel>>>(url, request);
        }

        /// <summary>
        /// 查询用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<CMSUserSModel>> SearchUser(SearchUserParam request)
        {
            return _client.Post<SearchUserParam, ResponseModel<List<CMSUserSModel>>>(AuthAPIUrlConfig.SearchUser, request);
        }
    }
}
