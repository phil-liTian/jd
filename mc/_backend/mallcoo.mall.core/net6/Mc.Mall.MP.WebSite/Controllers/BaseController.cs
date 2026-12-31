using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Ganss.Xss;

namespace Mc.Mall.MP.WebSite.Controllers
{

    [CheckLogin]
    [Basic]
    public class BaseController :  Controller, IAuthorize
    {

        public virtual JsonResult JsonSuccess(string msg= "操作成功",object obj=null)
        {
            return Json(new { Code = 200, data = obj, msg = msg });
        }

        public virtual JsonResult JsonError(string msg = "操作失败",int code=400, object obj = null)
        {
            return Json(new { Code = code, data = obj, msg = msg });
        }

        /// <summary>
        /// 用户身份
        /// </summary>
        public IdentityContext Identity { get; set; }

        private static ShopRepo shopRepo = new ShopRepo();
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss
            var sanitizer = new HtmlSanitizer();
            ///pageData 忽略因为参数中存在&para 导致XSS 转义成 ¶ 
            var pageIgnoreKeys = new string[] { "pageData","strPageItemList", "resListData", "rowResListData", "bottomResListData", "htmlListData", "remark" };

            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            var ctrlName = filterContext.RouteData.Values["controller"].ToString(); ;
            var actionName = filterContext.RouteData.Values["action"].ToString(); ;
            foreach (var item in filterContext.ActionArguments)
            {

                //TODO：这里为屈博支付宝配置页面有两项配置不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "PayConfig" && actionName == "SaveAlipayConfig" && (item.Key == "privatekeywap" || item.Key == "publickeywap"))
                {
                    continue;
                }

                //TODO：优惠活动详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Promotion" && actionName == "DoMallPromEdit" && (item.Key == "strArticle" || item.Key== "pact" || item.Key== "wxContent"))
                {
                    continue;
                }

                //TODO：优惠活动详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Activity" && actionName== "DoActivityEdit" && (item.Key == "strArticle" || item.Key == "pact" || item.Key == "wxContent"))
                {
                    continue;
                }

                //TODO：商场编辑商场详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Mall" && actionName== "BasicSettingEdit" && item.Key == "Desc")
                {
                    continue;
                }

                //TODO：商家编辑商家详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Shop" && actionName == "DoEdit" && item.Key == "Desc")
                {
                    continue;
                }
                //商家编辑商家详情名称和别名不能使用XSS过滤，有+号的场景
                if (ctrlName == "Shop" && actionName == "DoEdit" && item.Key == "formInfo")
                {
                    continue;
                }
                //商户列表的查询关键字存在加号的情况
                if (ctrlName == "Shop" && actionName == "ListView" && item.Key == "keyword")
                {
                    continue;
                }

                //TODO：公告新闻富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "News" && actionName == "PostNews" && item.Key == "pContent")
                {
                    continue;
                }

                //TODO：商场高级配置用户协议富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Mall" && actionName == "PostMallConfig" && item.Key == "useragreementcontent")
                {
                    continue;
                }

                //选择商户详情的查询关键字存在加号的情况
                if (ctrlName == "Picks" && actionName == "ActivityListView" && item.Key == "keyword")
                {
                    continue;
                }

                //微信底部菜单
                if (ctrlName == "Weixin" && (actionName == "DoMenuSave" && item.Key == "buttonList"))
                {
                    continue;
                }
                if (ctrlName == "Weixin" && ( (actionName == "DoKeywordsSave" || actionName == "DoDefaultReplySave" || actionName == "DoSalutatorysSave") && item.Key == "text"))
                {
                    continue;
                }


                if (ctrlName=="Page" && (actionName == "PageDoEdit" || actionName== "PageDoPublish") && pageIgnoreKeys.Contains(item.Key))
                {
                    continue;
                }

                //TODO：用户注册协议内容富文本框不能使用XSS过滤，所以有啦以下代码
                if ((ctrlName == "Agreement" && actionName == "DoUserAgreementSave" || ctrlName == "GroupAgreement" && actionName == "DoUserAgreementSave") 
                    && (item.Key == "agreementContent" || item.Key == "agreementDiyContent"|| item.Key == "privacyAgreementContent" || item.Key == "customAgreementData"))
                {
                    continue;
                }

                if (item.Value is System.String)
                {
                    paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(sanitizer.Sanitize(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(item.Value as string))))));
                }
            }
            foreach (var item in paraDic)
            {
                filterContext.ActionArguments.Remove(item.Key);
                filterContext.ActionArguments.Add(item.Key, item.Value);
            }
            //}
            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string area = filterContext.RouteData.DataTokens.Keys.Contains("area") ? filterContext.RouteData.DataTokens["area"].ToString() : "";
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();

            #region 消息中心后台跨域调用多图文页面
            if (action.ToLower() == "doarticletemplateget")
            {
                //string msgOrigin = "http://msg.mp-t.mallcoo.cn";
                //if (WebConfig.EnvironmentType == "1")
                //    msgOrigin = "http://msg.mp-p.mallcoo.cn";
                //else if (WebConfig.EnvironmentType == "2")
                //    msgOrigin = "http://msg.mp.mallcoo.cn";
                //response.AddHeader("Access-Control-Allow-Origin", msgOrigin);
                //response.AddHeader("Access-Control-Allow-Credentials", "true");

                //string origin = request.UrlReferrer==null?string.Empty:string.Format("{0}://{1}", request.UrlReferrer.Scheme, request.UrlReferrer.Host);
                string origin= request.Headers["Origin"];

                string[] allows = new string[] { "msg.mp", "ims.mp" };
                var isAllow = false;
                foreach(var allow in allows)
                {
                    if (origin.Contains(allow))
                    {
                        isAllow = true;
                        break;
                    }
                }
                if (isAllow && CommonBLL.IsMPOrigin(origin))
                {
                    response.Headers.Add("Access-Control-Allow-Origin", origin);
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                }
            }
            #endregion

            #region 后台跨域调用系统功能组件
            if (controller.ToLower() == "sysfunction")
            {
                //string origin = request.UrlReferrer == null ? string.Empty : string.Format("{0}://{1}", request.UrlReferrer.Scheme, request.UrlReferrer.Host);
                string origin = request.Headers["Origin"];
                if (CommonBLL.IsMPOrigin(origin))
                {
                    response.Headers.Add("Access-Control-Allow-Origin", origin);
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                }
            }
            #endregion

            #region 
            //if (controller.ToLower() == "mall"&& action.ToLower()== "malltips") {
            //    string origin = request.ServerVariables["HTTP_ORIGIN"];
            //    if (CommonBLL.IsMPOrigin(origin))
            //    {
            //        response.AddHeader("Access-Control-Allow-Origin", origin);
            //        response.AddHeader("Access-Control-Allow-Credentials", "true");
            //    }
            //}
            #endregion

            string its = request.Query["__its"];
            if (!string.IsNullOrEmpty(area))
            {
                ViewBag.currentPagesUrl = area + "/";
            }
            ViewBag.currentPagesUrl += string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (its != null)
            {
                ViewBag.currentPagesUrl += string.Format("{0}/{1}?__its={2}", controller, action, Convert.ToInt32(its));
            }
            #endregion
        }

        /// <summary>
        /// 返回JsonResult
        /// </summary>
        /// <param name="data"></param>
        /// <param name="behavior"></param>
        /// <returns></returns>
        protected JsonResult JsonResult(object data)
        {
            return Json(data);
        }

    }
}