using Mc.MPUserIdentity.OAuthEntity;
using Mc.MPUserIdentity.OAuthService.OApi.Filters;
using System.Web.Http;

namespace Mc.MPUserIdentity.OAuthService.OApi.Controllers
{
    /// <summary>
    /// 接口父类
    /// </summary>
    [OperateLog]
    public class BaseApiController : ApiController
    {
        /// <summary>
        /// Web应用实体
        /// </summary>
        public WebApplication wa;

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public BaseApiController()
        {

        }
    }
}