//using Mc.Mobile.API.Util.Filters;

//namespace Mc.Incentive.ClientApp.WebSite.Filters
//{
//    /// <summary>
//    /// CheckUserToken（没有登陆时不报错）
//    /// </summary>
//    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
//    public class CheckUserToken_NotThrowAttribute : CheckUserTokenAttribute
//    {
//        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
//        {
//            base.IsThrowException = false;
//            await base.OnActionExecutingAsync(actionContext, cancellationToken);
//        }
//    }
//}