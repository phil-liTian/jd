using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Swashbuckle.AspNetCore.Annotations;
using Mallcoo.AspNetCore.Tracing.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [CustomConfiguration]
    [CheckLogin]
    [CrossDomain]
    [Tracing]
    [Route("[controller]/[action]/{id?}")]
    //[EnableCors("Cors")]
    [ApiController]
    public abstract class BaseApiController : ControllerBase, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {

        protected const string TiktokProdCode = "TiktokShoppingMall";

        /// <summary>
        /// 当前用户
        /// </summary>
        public IdentityContext Identity { get; set; }
        /// <summary>
        /// 当前用户ID
        /// </summary>
        public long CurrentUID
        {
            get
            {
                if (this.CurrentCMSUser != null)
                {

                    return CurrentCMSUser.ID;
                }
                else
                {
                    return 0;
                }
            }
        }

        /// <summary>
        /// 当前用户名称
        /// </summary>
        public string CurrentUName
        {
            get
            {
                if (this.CurrentCMSUser != null)
                {

                    return CurrentCMSUser.Name;
                }
                else
                {
                    return "";
                }
            }
        }

        /// <summary>
        /// 用户信息
        /// </summary>
        public CMSUserSModel CurrentCMSUser
        {
            get
            {
                var _token = Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token;
                var user = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(token: _token);
                if (user != null)
                {
                    return user;
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [SwaggerIgnore]
        public OperatorUser ToUser()
        {
            var _token = Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token;
            var user = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(token: _token);
            if (user != null)
            {
                return new OperatorUser()
                {
                    Name = user.Name,
                    UID = user.ID
                };
            }
            else
            {
                return new OperatorUser() { Name = "", UID = 0 };
            }
        }



        /// <summary>
        /// 没有权限
        /// </summary>
        /// <returns></returns>
        public static Result NotHasPermission(string err = null)
        {
            Result result = new Result();
            result.Code = CodeEnum.PermissionDenied;
            result.Message = err ?? "未知异常";
            return result;
        }

        #region 错误提示

        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static Result Error(Exception ex)
        {
            Result result = new Result();
            result.Code = CodeEnum.Error;
            result.Message = ex.Message;
            return result;
        }

        #endregion
    }
}
