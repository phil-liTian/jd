using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.HostApi.Extensions;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.HostApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class HenLongThirdCrmAttribute : ActionFilterAttribute
    {
        #region 仓储
        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        } 
        #endregion

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            bool isThirdCRM = true;
            var mallID = filterContext.HttpContext.Request.TryGetValue("mallID");
            var groupID = filterContext.HttpContext.Request.TryGetValue("groupID");
            long mid = 0;
            bool b = long.TryParse(mallID, out mid);
            if (b)
            {
                //Service.ContractModel.MallCardSettingGetRequest request = new Service.ContractModel.MallCardSettingGetRequest()
                //{
                //    MallID = mid
                //};

                //var result = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
                //if (result != null && result.Code == 1 && result.Data.IsThirdCRM == false)
                //{
                //    isThirdCRM = false;
                //}

                var mallCardSetting =mallCardSettingRepo.GetAsync(t => t.MallID == mid).Result;
                if (mallCardSetting != null && mallCardSetting.IsThirdCRM == false)
                {
                    isThirdCRM = false;
                }

                var config = System.Configuration.ConfigurationManager.AppSettings["HenLongMallList"];
                var environmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];
                List<long> mallList = new List<long>();
                if (!string.IsNullOrEmpty(config))
                {
                    mallList = config.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
                }

                if (isThirdCRM && mallList != null && mallList.Count > 0 && mallList.Contains(mid) && environmentType=="2")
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

                base.OnActionExecuting(filterContext);
            }
        }
    }
}