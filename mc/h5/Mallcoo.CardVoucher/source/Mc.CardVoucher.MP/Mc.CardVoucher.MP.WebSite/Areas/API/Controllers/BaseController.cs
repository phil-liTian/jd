using Mallcoo.AspNetCore.Tracing.Filters;
using Mc.CardVoucher.MP.WebSite.Areas.API.Filters;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Tracing]
    [CrossDomain]
    [CheckLogin]
    [CustomJsonSerializerSettings]
    public class BaseController : ControllerBase, IAuthorize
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