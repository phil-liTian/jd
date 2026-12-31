using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.Tuan.MP.WebSite.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers.Api
{
    [CheckLoginAPI]
    [TuanException]
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BasicApiController : ControllerBase, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        #region 初始化

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity
        {
            get;
            set;
        }

        #endregion
    }
}
