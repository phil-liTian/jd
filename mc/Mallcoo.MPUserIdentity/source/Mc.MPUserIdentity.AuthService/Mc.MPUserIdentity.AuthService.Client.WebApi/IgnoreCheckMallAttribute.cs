using System.Web.Http.Filters;

namespace Mc.MPUserIdentity.AuthService.Client.WebApi
{
    /// <summary>
    /// 接入之后，该方法不走商场维保过期验证及商户冻结验证
    /// </summary>
    public class IgnoreCheckMallAttribute : ActionFilterAttribute
    {

    }
}
