using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BasicAttribute : ActionFilterAttribute
    {
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        //ShopConfigRepo shopConfigRepo = UnitOfWork.Resolve<ShopConfigRepo>();

        public BasicAttribute()
        {
            Order = 11;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            var control = filterContext.Controller as BaseController;
            var ViewBag = control?.ViewBag;
            if (control.Identity.MallID != 0 && control.Identity.SubGroupID==0)
            {
                var mall= mallRepo.GetAsync(t => t.ID == control.Identity.MallID, includeFieldExp: t => new { t.SubGroupID }).Result;
                control.Identity.SubGroupID = mall.SubGroupID.HasValue ? mall.SubGroupID.Value : 0; ;
            }
            ViewBag.shopID = control.Identity.ShopID;
            ViewBag.mallID = control.Identity.MallID;
            ViewBag.subGroupID = control.Identity.SubGroupID;
            string strArea = string.Empty;
            if (filterContext.RouteData.DataTokens.ContainsKey("area"))
            {
                foreach (var dict in filterContext.RouteData.DataTokens)
                {
                    if (dict.Key == "area")
                    {
                        strArea = dict.Value.ToString();//TODO 以后需要进行校验是否多层级area域的时候是否需要进行值累加，例如：MMall/MMall
                    }
                }
            }

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();
            string its = request.Query.TryGetValue("__its");

            if (string.IsNullOrEmpty(strArea))
            {
                ViewBag.url = string.Format("/{0}/{1}", controller, action);
            }
            else
            {
                ViewBag.url = string.Format("/{0}/{1}/{2}", strArea, controller, action);
            }

            //处理同一路由不同页面的问题
            if (!string.IsNullOrWhiteSpace(its))
            {
                if (string.IsNullOrEmpty(strArea))
                {
                    ViewBag.url = string.Format("/{0}/{1}?__its={2}", controller, action, Convert.ToInt32(its));
                }
                else
                {
                    ViewBag.url = string.Format("/{0}/{1}/{2}?__its={3}", strArea, controller, action, Convert.ToInt32(its));
                }
            }

            ViewBag.theme = control.Identity.IsMallPlatform ? "default" : "dark";
            var _groupID = request.Query.TryGetValue("groupID");
            ViewBag.groupID = _groupID;

            //判断是否第三方CRM
            bool isThirdCRM = false;
            int crmType = 3;
            try
            {
                Service.ContractModel.MallCardSettingGetRequest crmrequest = new Service.ContractModel.MallCardSettingGetRequest()
                {
                    MallID = control.Identity.MallID
                };
                var result = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(crmrequest);
                if (result != null && result.Code == 1)
                {
                    isThirdCRM = result.Data.IsThirdCRM;
                    crmType = result.Data.CRMType == 0 ? 1 : result.Data.CRMType;
                }
            }
            catch { }
            ViewBag.isThirdCRM = isThirdCRM;
            ViewBag.CRMType = crmType;

            // }

            base.OnActionExecuting(filterContext);
        }
    }
}
