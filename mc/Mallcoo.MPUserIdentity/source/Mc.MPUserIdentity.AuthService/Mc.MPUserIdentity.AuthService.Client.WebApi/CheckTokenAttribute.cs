using Mc.MPUserIdentity.AuthService.Client.Auth;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Mc.MPUserIdentity.AuthService.Client.WebApi
{
    /// <summary>
    /// 
    /// </summary>
    public class CheckTokenAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 登录地址
        /// </summary>
        public string LoginUrl { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 当前域
        /// </summary>
        public string CurrentDomain { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool EnableAuthorization { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Func<HttpResponseMessage> MustLoginResponse { get; set; }

        /// <summary>
        /// 跳转的商场ID
        /// </summary>
        public long SelMallID { get; set; }

        private string param_mallId { get; set; }
        private string param_mallGroupId { get; set; }
        private string param_shopId { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mustLoginResponse"></param>
        /// <param name="loginUrl"></param>
        /// <param name="currentDomain">当前站点域</param>
        /// <param name="callbackUrl"></param>
        /// <param name="enableAuthorization"></param>
        public CheckTokenAttribute(Func<HttpResponseMessage> mustLoginResponse, string loginUrl, string currentDomain, string callbackUrl = null, bool enableAuthorization = false)
        {
            this.MustLoginResponse = mustLoginResponse;
            this.LoginUrl = loginUrl;
            this.CurrentDomain = currentDomain;
            this.CallbackUrl = callbackUrl;
            this.EnableAuthorization = enableAuthorization;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            //验证用户登录状态
            bool isLogin = WebSiteAuth.IsLogin();
            if (!isLogin)
            {
                //JsonDataResult result = new JsonDataResult();
                //result.Code = (int)CodeEnum.UserTokenError;
                //result.Message = "请先登录MP后台";
                //filterContext.Result = result;
                RedirectResponse(actionContext);
            }
            else if (EnableAuthorization)
            {
                var authorize = actionContext.ControllerContext.Controller as IAuthorize;
                if (authorize != null)
                {
                    var request = actionContext.ControllerContext.Request;
                    GetParamFromContext(actionContext);
                    //var query = QueryString(request.RequestUri.Query);

                    //string querymgroupid = GetValue(query, "mgroupid");
                    //string querymallid = GetValue(query, "mallid");
                    //string queryshopid = GetValue(query, "shopid");

                    //Init参数  是否验证维保   是否验证商场平台
                    bool isjudge = true, isjudgeMall = true;
                    //判断Action是否加了忽略上产验证的特性
                    var ignoreCheckMall = actionContext.ActionDescriptor.GetCustomAttributes<IgnoreCheckMallAttribute>().Any();

                    #region 之前做过忽略的控制器方法，现在先加上，待所有控制器方法接入IgnoreCheckMallAttribute可删除
                    var IgnoreControllerAction = new Dictionary<string, List<string>>();
                    IgnoreControllerAction.Add("mall", new List<string> { "malltips", "updatemallstatus" });
                    IgnoreControllerAction.Add("mallregapply", new List<string> { "saveauditinfo" });
                    IgnoreControllerAction.Add("maintenance", new List<string> { "list", "listview" });
                    IgnoreControllerAction.Add("shop", new List<string> { "updateshopstatus", "editv2" });
                    IgnoreControllerAction.Add("authconfig", new List<string> { "postedit" });
                    var controllerName = request.GetRouteData().Values["controller"].ToString();
                    var actionName = request.GetRouteData().Values["action"].ToString();
                    var ignoreControllerAndAction = IgnoreControllerAction.Keys.Contains(controllerName) && IgnoreControllerAction[controllerName].Contains(actionName);
                    #endregion

                    if (ignoreCheckMall || ignoreControllerAndAction)
                    {
                        //特殊controller和action不验证商场权限
                        isjudge = false;
                        isjudgeMall = false;
                    }
                    if (!string.IsNullOrWhiteSpace(param_mallGroupId))
                    {
                        //判定为集团层，不验证商场权限
                        long mgroupID = 0;
                        long.TryParse(param_mallGroupId, out mgroupID);
                        if (mgroupID > 0)
                        {
                            isjudge = false;
                            isjudgeMall = false;
                        }
                    }
                    Auth.Authorizer.Init(authorize, param_mallGroupId, param_mallId, param_shopId, RedirectResponse, actionContext, RedirectResponse, RedirectResponse, RedirectResponse, isJudge: isjudge, isJudgeMall: isjudgeMall, loginInRedirectAct: RedirectResponse);

                    #region 为维保验证添加参数
                    try
                    {
                        if (authorize.Identity.CMSUser.IdentityType == Enum.CMSUserType.InnerUser)
                        {
                            //内部用户不添加参数，不校验维保
                            request.Headers.Add("Mallcoo-MallID", authorize.Identity.MallID.ToString());
                            request.Headers.Add("Mallcoo-GroupID", authorize.Identity.GroupID.ToString());
                        }

                    }
                    catch { }
                    #endregion
                }
            }

            base.OnActionExecuting(actionContext);
        }

        private void GetParamFromContext(HttpActionContext actionContext)
        {
            try
            {
                var request = actionContext.ControllerContext.Request;
                var query = QueryString(request.RequestUri.Query);
                param_mallGroupId = GetValue(query, "mgroupid");
                param_mallId = GetValue(query, "mallid");
                param_shopId = GetValue(query, "shopid");
                if (actionContext.ActionArguments.Count > 0)
                {
                    var bosyParam = actionContext.ActionArguments.FirstOrDefault().Value;
                    var bosyStr = JsonConvert.SerializeObject(bosyParam);
                    var commonBody = JsonConvert.DeserializeObject<CommonBody>(bosyStr.ToLower());
                    if (commonBody != null)
                    {
                        if (string.IsNullOrEmpty(param_mallGroupId) && !string.IsNullOrEmpty(commonBody.mallgroupid))
                        {
                            param_mallGroupId = commonBody.mallgroupid;
                        }
                        if (string.IsNullOrEmpty(param_mallId) && !string.IsNullOrEmpty(commonBody.mallid))
                        {
                            param_mallId = commonBody.mallid;
                        }
                        if (string.IsNullOrEmpty(param_shopId) && !string.IsNullOrEmpty(commonBody.shopid))
                        {
                            param_shopId = commonBody.shopid;
                        }
                    }

                }

            }
            catch (Exception)
            {
            }



        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        private void RedirectResponse(object actionContext)
        {
            ((HttpActionContext)actionContext).Response = MustLoginResponse();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private T GetValue<T>(Dictionary<string, T> dict, string key)
        {
            if (dict.ContainsKey(key))
            {
                return dict[key];
            }
            else
            {
                return default(T);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private Dictionary<string, string> QueryString(string query)
        {
            var res = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(query))
            {
                var temp = query.Split('&');
                foreach (var kv in temp)
                {
                    var temp2 = kv.Split('=');
                    if (temp2.Length > 1)
                    {
                        res.Add(temp2[0].ToLower(), temp2[1]);
                    }
                }
            }

            return res;
        }

    }
}
