using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;

namespace Mc.MPUserIdentity.AuthService.Client
{
    public class AuthAPIClient
    {
        #region 初始化
        private static AuthAPIClient _instance = null;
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
        private RpcHttpClient _client;
        public Raven.Rpc.IContractModel.RequestModel requestModel
        {
            get { return new Raven.Rpc.IContractModel.RequestModel(); }
        }
        private AuthAPIClient(RpcHttpClient client)
        {
            _client = client;
            _client.DefaultUrlParametersHandler += _instance_DefaultUrlParametersHandler;
            _client.ErrorResponseHandler += _instance_ErrorResponseHandler;
        }
        #endregion

        #region  查询
        /// <summary>
        /// 获取Token
        /// </summary>
        public string GetTokenByTicket(string ticket)
        {
            var data = new Dictionary<string, string>();
            data["ticket"] = ticket;
            var result = _client.Post<ResponseModel<string>>(AuthAPIUrlConfig.AuthToken_GetByTicket, data);
            return result.Data;
        }
        /// <summary>
        /// 获取用户Token
        /// </summary>
        public string GetUserToken(long uid, int siteID)
        {
            string url = string.Format(AuthAPIUrlConfig.AuthToken_GetUserToken, uid, siteID);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<string>>(url, requestModel);
            return result.Data;
        }
        /// <summary>
        /// 验证用户Token
        /// </summary>
        public string CheckUserToken(long uid)
        {
            string url = string.Format(AuthAPIUrlConfig.AuthToken_CheckUserToken, uid);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<string>>(url, requestModel);
            return result.Data;
        }
        /// <summary>
        /// 获取后台用户
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCMSUser(string token)
        {
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(AuthAPIUrlConfig.User_Get, requestModel);
            return result.Data;
        }

        /// <summary>
        /// 判断Token 是否有效
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool TokenIsEffective(string token)
        {
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel>(AuthAPIUrlConfig.User_IsEffective, requestModel);
            return result.Code == CodeEnum.Success;
        }

        /// <summary>
        /// 登录方法
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel LoginCMSUser(string userName, string pwd)
        {
            string url = string.Format(AuthAPIUrlConfig.User_LoginIn, userName, pwd);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(url, requestModel);
            return result.Data;
        }
        /// <summary>
        /// 修改用户快捷方式
        /// </summary>
        /// <param name="shortCustModel"></param>
        /// <returns></returns>
        public bool ModifyShortcuts(ShortcutsModel shortCustModel)
        {
            var result = _client.Post<ShortcutsModel, ResponseModel>(AuthAPIUrlConfig.User_Modify_Shortcuts, shortCustModel);
            return result.Code == CodeEnum.Success;
        }
        /// <summary>
        /// 通过后台用户ID查询后台用户
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCmsUserByID(long userId)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Get_ID, userId);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(url, requestModel);
            return result.Data;

        }
        /// <summary>
        /// 通过后台用户ID查询后台用户（包含权限）
        /// </summary>
        /// <returns></returns>
        public CMSUserDetailModel GetCmsUserDetailByID(long userId)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Get_Detail, userId);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserDetailModel>>(url, requestModel);
            return result.Data;
        }
        /// <summary>
        /// 获取CMSUser通过Name
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCMSUserByName(string userName)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Get_Name, userName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<CMSUserSModel>>(url, requestModel);
            return result.Data;
        }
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
            return result.Data;
        }
        /// <summary>
        /// 通过用户名查询用户
        /// </summary>
        /// <returns></returns>
        public List<CMSUserSModel> GetAllCMSUserByName(string userName)
        {
            string url = string.Format(AuthAPIUrlConfig.AllUser_Get_Name, userName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<CMSUserSModel>>>(url, requestModel);
            return result.Data;
            /**/
        }

        /// <summary>
        /// 判断用户名称是否存在
        /// </summary>
        /// <returns></returns>
        public bool UserNameIsExists(string userName)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Dclare_Name, userName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            return result.Data;
        }

        /// <summary>
        /// 获取所有CMSUser通过Mobile
        /// </summary>
        /// <returns></returns>
        public List<CMSUserSModel> GetAllCMSUserByMobile(string mobile)
        {
            string url = string.Format(AuthAPIUrlConfig.AllUser_Get_Mobile, mobile);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<CMSUserSModel>>>(url, requestModel);
            return result.Data;
            /**/
        }

        /// <summary>
        /// 判断用户手机是否存在
        /// </summary>
        /// <returns></returns>
        public bool UserMobileIsExists(string mobile)
        {
            string url = string.Format(AuthAPIUrlConfig.User_Dclare_Mobile, mobile);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel>(url, requestModel);
            return result.Code == CodeEnum.Success;
            /**/
        }

        /// <summary>
        /// 角色名称查询
        /// </summary>
        /// <returns></returns>
        public RoleModel GetRoleByName(string roleName)
        {
            string url = string.Format(AuthAPIUrlConfig.Dclare_RoleName, roleName);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<RoleModel>>(url, requestModel);
            return result.Data;
            /**/
        }

        /// <summary>
        /// 插入用户数据
        /// </summary>
        /// <returns></returns>
        public bool CmsUserInsert(CMSUserSModel cmsUser)
        {
            var result = _client.Post<CMSUserSModel, ResponseModel<long>>(AuthAPIUrlConfig.User_Insert, cmsUser);
            return result.Data > 0;
        }
        /// <summary>
        /// 插入用户数据
        /// </summary>
        /// <returns></returns>
        public ResponseModel<long> User_Insert2(CMSUserSModel cmsUser)
        {
            var result = _client.Post<CMSUserSModel, ResponseModel<long>>(AuthAPIUrlConfig.User_Insert, cmsUser);
            return result;
        }

        /// <summary>
        /// 插入用户数据并返回message
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public ResponseModel<bool> UserInsert(CMSUserSModel cmsUser)
        {
            var result = _client.Post<CMSUserSModel, ResponseModel<long>>(AuthAPIUrlConfig.User_Insert, cmsUser);

            return new ResponseModel<bool> { Code = result.Code, Data = result.Data > 0, Message = result.Message };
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
            return result.Data;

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
            string url = string.Format(AuthAPIUrlConfig.Name_List_Get, permissionList, siteID);
            var result = _client.Post<ResponseModel<List<string>>>(url, data);
            return result.Data;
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
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel>(url, requestModel);
            return result.Code == CodeEnum.Success;
        }

        /// <summary>
        /// 判断用户密码是否有效
        /// </summary>
        /// <param name="getAuthConfigModel"></param>
        /// <returns></returns>
        public bool IsPasswordEffect(GetAuthConfigModel getAuthConfigModel)
        {
            var result = _client.Post<GetAuthConfigModel, ResponseModel<bool>>(AuthAPIUrlConfig.DeclareUserIsPassInValidCycle, getAuthConfigModel);
            return result.Data;
        }

        /// <summary>
        /// 退出登录
        /// </summary>
        /// <returns></returns>
        public bool Logout()
        {
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel>(AuthAPIUrlConfig.Logout_Usert, requestModel);
            return result.Code == CodeEnum.Success;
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
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel>(url, requestModel);
            return result.Code == CodeEnum.Success;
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
            return result.Data;
        }
        /// <summary>
        /// 查询用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<BasePageModel<CMSUserSModel>> GetUserListByMID(GetUserListByMIDParam request)
        {
            string url = AuthAPIUrlConfig.GetUserListByMID;
            return _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<BasePageModel<CMSUserSModel>>>(url, request);
        }
        #endregion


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
            return result.Data;

        }

        #region 修改用户相关信息
        /// <summary>
        /// 修改用户微信ID
        /// </summary>
        public bool ModifyWeiXinOpenID(long uid, string openid, string lastLoginIP = "")
        {
            string url = string.Format(AuthAPIUrlConfig.User_Modify_WXOpenID, uid, openid, lastLoginIP);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel>(url, requestModel);
            return result.Code == CodeEnum.Success;
        }
        /// <summary>
        /// 修改用户字段
        /// </summary>
        /// <param name="param">用户参数</param>
        /// <returns></returns>
        public ResponseModel<bool> ModifyUserInfo(UserParam param)
        {
            var result = _client.Post<UserParam, ResponseModel>(AuthAPIUrlConfig.Modify_UserInfo, param);
            return new ResponseModel<bool> { Code = result.Code, Data = result.Code == CodeEnum.Success, Message = result.Message };
        }

        /// <summary>
        /// 修改用户姓名手机号
        /// </summary>
        public ResponseModel<bool> ModifyCMSUser(UserInfoParam param)
        {
            var result = _client.Post<UserInfoParam, ResponseModel>(AuthAPIUrlConfig.Modify_CmsUser, param);
            return new ResponseModel<bool> { Code = result.Code, Data = result.Code == CodeEnum.Success, Message = result.Message };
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
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            return result;
        }

        /// <summary>
        /// 判断用户数据权限对某业务数据是否受限接口
        /// </summary>
        public bool IsDataControl(long uid, int businessId)
        {
            string url = string.Format(AuthAPIUrlConfig.CheckDataControl, uid, businessId);
            var result = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<bool>>(url, requestModel);
            return result.Data;
        }
    }
}
