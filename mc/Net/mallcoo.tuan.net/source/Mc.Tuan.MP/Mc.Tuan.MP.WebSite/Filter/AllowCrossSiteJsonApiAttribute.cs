using Microsoft.AspNetCore.Mvc.Filters;
using System.Web;
using HttpContext = System.Web.HttpContext;

namespace Mc.Tuan.MP.WebSite.Filter
{
    /// <summary>
    /// 跨域
    /// </summary>
    public class AllowCrossSiteJsonApiAttribute : ActionFilterAttribute
    {
        private const string Allow_Domain = "mallcoo.cn";
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            var context = new HttpContextWrapper(HttpContext.Current);

            var request = context.Request;
            var response = context.Response;

            if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(Allow_Domain))
            {
                string originUrl = string.Format("{0}://{1}", request.UrlReferrer.Scheme, request.UrlReferrer.Host);
                response.Headers.Add("Access-Control-Allow-Origin", request.Headers.Get("Origin"));
                response.Headers.Add("Access-Control-Allow-Credentials", "true");
                response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
            }
            base.OnActionExecuting(actionContext);
        }
    }
}