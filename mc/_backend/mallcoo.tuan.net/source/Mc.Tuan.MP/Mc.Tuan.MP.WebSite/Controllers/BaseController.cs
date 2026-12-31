using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.Enum;
using Mc.Tuan.MP.WebSite.Filter;
using Mc.Tuan.MP.WebSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Text.Encodings.Web;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    //[AsyncTimeout(15000)]
    [CheckLogin]
    [Basic]
    public class BaseController : Controller,Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        /// <summary>
        /// 
        /// </summary>
        public IdentityContext Identity{ get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int its { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        /// <summary>
        /// 异常页面
        /// </summary>
        /// <returns></returns>
        public ActionResult RedirectError()
        {
            return Redirect(string.Format("/Home/Error?msg={0}", "你无权访问该页面！"));
        }
        public ActionResult RedirectErrorV2(string mess = "你无权访问该页面！")
        {
            return Redirect(string.Format("/Home/Error?msg={0}", mess));
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss

            //判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            if (filterContext.HasMarkerAttribute<ValidateInputAttribute>())
            {
                var htmlEncoder = filterContext.HttpContext.RequestServices.GetService<HtmlEncoder>();
                Dictionary<string, string> paraDic = new Dictionary<string, string>();
                foreach (var item in filterContext.ActionArguments)
                {
                    if (item.Value is System.String)
                    {
                        paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(htmlEncoder.Encode(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(item.Value as string))))));
                    }
                }
                foreach (var item in paraDic)
                {
                    filterContext.ActionArguments.Remove(item.Key);
                    filterContext.ActionArguments.Add(item.Key, item.Value);
                }
            }

            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString().Trim();
            string action = filterContext.RouteData.Values["action"].ToString().Trim();
            string __its = request.Query["__its"];

            ViewBag.currentPagesUrl = string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (__its != null)
            {
                its = Convert.ToInt32(__its);
                ViewBag.currentPagesUrl = string.Format("{0}/{1}?__its={2}", controller, action, its);
            }
            else
            {
                __its = request.Query["lotteryType"];
                if (__its != null)
                {
                    its = Convert.ToInt32(__its);
                    ViewBag.currentPagesUrl = string.Format("{0}/{1}?lotteryType={2}", controller, action, its);
                }
            }

            #endregion

            MallID = request.TryGetValue("mallID") != null ? Convert.ToInt64(request.TryGetValue("mallID", "0").Trim()) : 0;
            ShopID = request.TryGetValue("shopID") != null ? Convert.ToInt64(request.TryGetValue("shopID", "0").Trim()) : 0;
            ViewBag.mallID = MallID;
            ViewBag.MallID = MallID;
            ViewBag.shopID = ShopID;
            ViewBag.its = its;
            ViewBag.groupID = request.TryGetValue("groupID") != null ? Convert.ToInt64(request.TryGetValue("groupID", "0").Trim()) : 0;

            ViewBag.appID = MallID > 0 ? 5 : 4;
            await base.OnActionExecutionAsync(filterContext, next);
        }

        //protected override void OnException(ExceptionContext filterContext)
        //{
        //    if (filterContext.Exception is System.Web.HttpRequestValidationException)
        //    {
        //        filterContext.Result = Json(new { success = false, err = "操作失败，不允许输入脚本！" });
        //        filterContext.ExceptionHandled = true;
        //    }
        //    base.OnException(filterContext);
        //}
        public bool IsCanOperate(long mallID)
        {
            try
            {
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser)
                {
                    if (Identity.CMSUser.MallIDList.Contains(mallID))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public DesensitizationModel IsHasOperatePermission(bool isExport = false)
        {
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            bool isNickName = false;

            var cmsUser = Identity.CMSUser;
            if (cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                var isDeclare = false;
                if (isExport)
                {
                    if (cmsUser.DataPermission.IsSensitiveFieldExport)
                    {
                        isDeclare = true;
                    }
                }
                else
                {
                    if (cmsUser.DataPermission.IsSensitiveFieldQuery)
                    {
                        isDeclare = true;
                    }
                }
                if (isDeclare)
                {
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Name"))
                    {
                        isSName = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("IdCardNumber"))
                    {
                        isSIdCardNumber = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                    {
                        isSMobile = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("HomeAddress"))
                    {
                        isSHomeAddress = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                    {
                        isSEmail = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("CarNumber"))
                    {
                        isSCarNumber = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("NickName"))
                    {
                        isNickName = true;
                    }
                }
            }
            return new DesensitizationModel
            {
                IsSName = isSName,
                IsSIdCardNumber = isSIdCardNumber,
                IsSMobile = isSMobile,
                IsSHomeAddress = isSHomeAddress,
                IsSEmail = isSEmail,
                IsSCarNumber = isSCarNumber,
                IsNickName = isNickName
            };
        }
    }
}