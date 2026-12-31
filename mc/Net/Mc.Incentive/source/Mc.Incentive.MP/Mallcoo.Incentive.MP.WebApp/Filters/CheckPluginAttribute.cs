using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Incentive.MP.WebSite.Filters
{
    /// <summary>
    /// 判断插件是否已经购买
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPluginAttribute : ActionFilterAttribute
    {
        public CheckPluginAttribute()
        {
            Order = 16;
        }

        //public override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    var request = filterContext.HttpContext.Request;
        //    var response = filterContext.HttpContext.Response;
        //    var ViewBag = filterContext.Controller.ViewBag;

        //    var control = filterContext.Controller as BaseController;

        //    #region 登录验证
        //    try
        //    {
        //        var isHasPer = Mc.AppStore.Client.APIClient.GetInstance.IsMallPluginGranted(new AppStore.ClientApp.Service.ContractModel.MallPluginIsGrantedRequest()
        //        {
        //            MallID = control.MallID,
        //            //MallPluginID = WebConfig.PluginID,
        //            SerialNo= WebConfig.PluginNo// "6214848ba4a9418487a0b893427a0f2c"
        //        });
        //        if (!(isHasPer.Code == 1 && isHasPer.Data!=null && isHasPer.Data.IsGranted==true && isHasPer.Data.Status== 2))
        //        {
        //            WebConfig.GoNoPermission(mallID: control.MallID);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        WebConfig.GoNoPermission(mallID: control.MallID);
        //    }
        //    #endregion 

        //}
    }
}