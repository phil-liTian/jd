//using Microsoft.AspNetCore.Mvc.Filters;

//namespace Mc.Incentive.ClientApp.WebSite.Filters
//{
//    /// <summary>
//    /// 全局异常持久化
//    /// </summary>
//    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
//    public class CustomConfigAttribute : ActionFilterAttribute, IActionFilter
//    {
//        public override void OnActionExecuted(ActionExecutedContext filterContext)
//        {
//            if (filterContext.Exception != null)
//            {
//                string message = string.Format("消息类型：{0}<br>消息内容：{1}<br>引发异常的方法：{2}<br>引发异常的对象：{3}", filterContext.Exception.GetType().Name, filterContext.Exception.Message, filterContext.Exception.TargetSite, filterContext.Exception.Source);
//                Mc.Log.Log4Helper.GetInstance.Error_Sys(message, filterContext.Exception);
//            }

//            base.OnActionExecuted(filterContext);
//        }
//    }
//}