using CMS.Auth.ServiceModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMSUserSModel = global::CMS.Auth.ServiceModel.CMSUserSModel;

namespace ShoppingMall.CMS.Service.HostWeb.Core.APIClient
{
    /// <summary>
    /// 
    /// </summary>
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
        /// 判断是否具有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public ResponseModel<bool> HasPermission(PermissionType permissionName)
        {
            string url = string.Format(AuthAPIUrlConfig.Permission_HasPermission, permissionName);
            var result = AuthAPIClient.GetInstance.Get<ResponseModel<bool>>(url);
            return result; 
        }
    }
}
