using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.HostApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.HostApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class ThirdCrmAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            bool isThirdCRM = true;
            var mallID = filterContext.HttpContext.Request.TryGetValue("mallID");
            var groupID = filterContext.HttpContext.Request.TryGetValue("groupID");
            long mid = 0;
            bool b = long.TryParse(mallID, out mid);
            if (b)
            {
                ClientUser.Service.ContractModel.MallCardSettingGetRequest request = new ClientUser.Service.ContractModel.MallCardSettingGetRequest()
                {
                    MallID = mid
                };
                var result = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
                if (result != null && result.Code == 1 && result.Data.IsThirdCRM == false)
                {
                    isThirdCRM = false;
                }
                if (isThirdCRM)
                {
                    string PermissionMsg = "登录超时或没有此权限";
                    if (filterContext.HttpContext.Request.IsAjaxRequest())
                    {
                        System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                        System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { success = false, e = PermissionMsg }));
                        System.Web.HttpContext.Current.Response.End();
                        filterContext.Result = new EmptyResult();
                    }
                    else
                    {
                        filterContext.Result = Util.CommonBLL.GotoError(1, PermissionMsg, mallID, groupID);
                    }
                }
            }
            else
            {
                filterContext.Result = Util.CommonBLL.GotoError(2);
            }
            
            base.OnActionExecuting(filterContext);
        }
    }
}