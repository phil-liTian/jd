using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.PayCenter.MP.Filters;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.PayCenter.MP.Controllers.Api
{
    [CheckLoginAPI]
    [ApiController]
    [Route("api/[controller]/[action]")]
    [EnableCors("Cors")]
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
