using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.Promotion.MPAPI.HostCore.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.MPAPI.HostCore.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [CheckLogin]
    [Basic]
    public class BaseController : ControllerBase, IAuthorize
    {
        /// <summary>
        /// 用户身份
        /// </summary>
        public IdentityContext Identity { get; set; }
    }
}
