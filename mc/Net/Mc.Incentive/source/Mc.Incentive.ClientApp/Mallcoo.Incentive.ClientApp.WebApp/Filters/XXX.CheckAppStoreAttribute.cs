//using Microsoft.AspNetCore.Mvc.Filters;

//namespace Mc.Incentive.ClientApp.WebSite.Filters
//{
//    /// <summary>
//    /// 验证当前商场是否拥有使用“满赠”的权限
//    /// </summary>
//    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
//    public class CheckAppStoreAttribute : ActionFilterAttribute, IActionFilter
//    {
//        public CheckAppStoreAttribute(int order = 10)
//        {
//            Order = order;
//        }
//        //public override void OnActionExecuting(ActionExecutingContext filterContext)
//        //{
//        //    var request = new AppStore.ClientApp.Service.ContractModel.MallPluginIsGrantedRequest()
//        //    {
//        //        MallID = HttpContextData.MallID,
//        //        MallPluginID = WebConfig.MallPluginID
//        //    };
//        //    var response = Mc.AppStore.Client.APIClient.GetInstance.IsMallPluginGranted(request);
//        //    if (response.Code != 1 || !response.Data)
//        //    {
//        //        filterContext.Result = Controllers.BaseController.GotoError("抱歉，此功能未开放，暂无法访问！", hn: "提示", type: 1);
//        //        return;
//        //    }
//        //    base.OnActionExecuting(filterContext);
//        //}
//    }
//}