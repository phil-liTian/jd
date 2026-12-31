using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V2
{
    /// <summary>
    /// C端授权登录相关接口
    /// </summary>
    [Route("User/OAuth/v2")]
    public class OAuthController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        #endregion

        
    }
}
