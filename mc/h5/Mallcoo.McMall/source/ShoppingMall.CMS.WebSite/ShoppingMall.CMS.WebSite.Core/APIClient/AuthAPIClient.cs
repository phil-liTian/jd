using CMS.Auth.ServiceModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMSUserSModel = global::CMS.Auth.ServiceModel.CMSUserSModel;

namespace ShoppingMall.CMS.WebSite.Core.APIClient
{
    public class AuthAPIClient : APIClient<ResponseModel>
    {
        #region GetInstance

        private static Lazy<AuthAPIClient> _instance = new Lazy<AuthAPIClient>(() => new AuthAPIClient(WebConfig.SiteDomain_CMSAuthService));
        /// <summary>
        /// 获取实例
        /// </summary>
        public static AuthAPIClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private AuthAPIClient(string baseUrl)
            : base(baseUrl)
        { }

        #endregion

        //private readonly static string SiteID = WebConfig.SiteID;

        /// <summary>
        /// 默认参数
        /// </summary>
        protected override IDictionary<string, string> DefaultParameters
        {
            get { return HttpContextData.DefaultParameters; }
        }
        
        private static void _instance_DefaultUrlParametersHandler(ref IDictionary<string, string> urlParameters)
        {
            urlParameters["_token"] =Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();
        }

        public Raven.Rpc.IContractModel.RequestModel requestModel
        {
            get { return new Raven.Rpc.IContractModel.RequestModel(); }
        }

        /// <summary>
        /// 获取CMSUser
        /// </summary>
        /// <returns></returns>
        public string GetToken(string code)
        {
            var data = new Dictionary<string, string>();
            data["code"] = code;
            var result = AuthAPIClient.GetInstance.Get<ResponseModel<string>>(AuthAPIUrlConfig.AuthToken_Get, data);
            if (result.Code == global::CMS.Auth.Code.CodeEnum.Success)
                return result.Data;
            else
                return null;
        }

        /// <summary>
        /// 获取CMSUser
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCMSUser(string token)
        {
            var result = AuthAPIClient.GetInstance.Get<ResponseModel<CMSUserSModel>>(AuthAPIUrlConfig.User_Get);
            if (result.Code == global::CMS.Auth.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
        }

        /// <summary>
        /// 获取用户权限列表
        /// </summary>
        /// <returns></returns>
        public List<PermissionSModel> GetUserPermission()
        {
            var result = AuthAPIClient.GetInstance.Get<ResponseModel<List<PermissionSModel>>>(AuthAPIUrlConfig.Permission_GetUserPermission);
            if (result.Code == global::CMS.Auth.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return null;
 
        }

        /// <summary>
        /// 清除Cookie(临时Code)
        /// </summary>
        /// <returns></returns>
        public bool Logout()
        {
            var result = AuthAPIClient.GetInstance.Get<ResponseModel<bool>>(AuthAPIUrlConfig.Logout_Usert);
            if (result.Code == global::CMS.Auth.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false;
        }

        /// <summary>
        /// 判断用户是否有权限
        /// </summary>
        /// <param name="Permission"></param>
        /// <returns></returns>
        public bool HavePermission(string Permission)
        {
            string url = string.Format(AuthAPIUrlConfig.Has_Permission_Get, Permission);
            var result = AuthAPIClient.GetInstance.Get<ResponseModel<bool>>(url);
            if (result.Code == global::CMS.Auth.Code.CodeEnum.Success)
            {
                return result.Data;
            }
            else
                return false; 
        }

        /// <summary>
        /// 异常信息处理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="result"></param>
        /// <param name="message"></param>
        protected override void ErrorResult<T>(ref T result, string message)
        {
            (result as ResponseModel).Message = message;
            (result as ResponseModel).Code = global::CMS.Auth.Code.CodeEnum.Error;
        }
    }
}
