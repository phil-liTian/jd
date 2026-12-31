using System;
using System.Reflection;
using System.Threading.Tasks;
using Jd.Api.Domain;
using Mallcoo.PMS.Client;
using Mallcoo.PMS.Code;
using Mallcoo.PMS.Contract.Request;
using Mallcoo.PMS.Contract.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.CMS.WebSite.Controllers;
using ShoppingMall.Web.Util;

namespace ShoppingMall.CMS.WebSite.Filters
{
    public class CheckMaintBatchAttribute : ActionFilterAttribute
    {
        //
        // 摘要:
        //     是否Ajax调用
        private bool is_ajax;

        //
        // 摘要:
        //     环境
        private string env = "";

        //
        // 摘要:
        //     host
        private string host = "//mem-mp.shenyejituan.com";

        //
        // 摘要:
        //     商场ID
        private long mallId;

        //
        // 摘要:
        //     集团ID
        private long groupId;

        //
        // 摘要:
        //     项目ID
        private long projectId;

        //
        // 摘要:
        //     产品ID
        public string ProdCode { get; set; }

        //
        // 摘要:
        //     产品ID
        public string ProdCode1 { get; set; }

        //
        // 摘要:
        //     构造函数
        public CheckMaintBatchAttribute(string prodCode, string prodCode1, int order = 20)
        {
            base.Order = order;
            ProdCode = prodCode;
            ProdCode1 = prodCode1;
        }

        //
        // 摘要:
        //     OnActionExecuting
        //
        // 参数:
        //   filterContext:
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            try
            {
                if (filterContext.HttpContext.IsDefined(typeof(NotCheckMaintAttribute)))
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }

                CheckEnv(filterContext);
                CheckHeader(filterContext);
                //商户层获取不到 mallId
                if (mallId == 0L && groupId == 0L && projectId == 0L)
                {
                    try
                    {
                        var controller = filterContext.Controller;
                        var controllerType = controller.GetType()?.BaseType ?? null;
                        if (controllerType != null)
                        {
                            var fieldInfo = controllerType.GetProperty(nameof(BaseController.MallID), System.Reflection.BindingFlags.Public | BindingFlags.Instance);

                            if (fieldInfo != null)
                            {
                                var fieldValue = fieldInfo.GetValue(controller)?.ToString() ?? "0";
                                mallId = Convert.ToInt64(fieldValue);
                            }

                            //销控不支持商户层，需要处理一下内部账号，不做销控处理
                            var cmsUserObj = controllerType.GetProperty(nameof(BaseController.CurrentCMSUser), System.Reflection.BindingFlags.Public | BindingFlags.Instance);
                            if (cmsUserObj != null)
                            {
                                var cusUser = cmsUserObj.GetValue(controller) as Mc.MPUserIdentity.ContractModel.CMSUserSModel;
                                if (cusUser?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
                                {
                                    mallId = 0;
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        //报错不管
                    }

                }
                if (mallId == 0L && groupId == 0L && projectId == 0L)
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }

                var res = CheckMaint(filterContext, ProdCode);
                if (res.BizCode != CodeEnum.Success)
                {

                    if (string.IsNullOrWhiteSpace(ProdCode1))
                    {
                        GoToError(filterContext, res.BizCode, res.Message, res.Data);
                        return;
                    }
                    var res1 = CheckMaint(filterContext, ProdCode1);
                    if (res1.BizCode != CodeEnum.Success)
                    {
                        GoToError(filterContext, res.BizCode, res.Message, res.Data);
                        return;
                    }
                }
            }
            catch
            {
            }

            base.OnActionExecuting(filterContext);
        }

        private BizResult<object> CheckMaint(ActionExecutingContext filterContext, string _prodCode)
        {
            BizResult<object> result = new BizResult<object>();
            result.BizCode = CodeEnum.Success;
            GetMaintRequest request = new GetMaintRequest(_prodCode, mallId, groupId, projectId);
            ResultVO<object> resultVO = APIClient.GetInstance.Check(request);

            if (resultVO.Code != CodeEnum.Success || resultVO.Data == null)
            {
                //GoToError(filterContext, resultVO.Code, resultVO.Message);
                result.BizCode = resultVO.Code;
                result.Message = resultVO.Message;
                return result;
            }

            if (resultVO.Data.BizCode != CodeEnum.Success)
            {
                //GoToError(filterContext, resultVO.Data.BizCode, resultVO.Data.Message, resultVO.Data.Data);
                return resultVO.Data;
            }
            return result;
        }


        //
        // 摘要:
        //     OnActionExecuting
        //
        // 参数:
        //   filterContext:
        public override async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            try
            {
                if (filterContext.HttpContext.IsDefined(typeof(NotCheckMaintAttribute)))
                {
                    await base.OnActionExecutionAsync(filterContext, next);
                    return;
                }

                CheckEnv(filterContext);
                CheckHeader(filterContext);
                if (mallId == 0L && groupId == 0L && projectId == 0L)
                {
                    await base.OnActionExecutionAsync(filterContext, next);
                    return;
                }

                var res = await CheckMaintAsync(filterContext, next, ProdCode);
                if (res.BizCode != CodeEnum.Success)
                {
                    if (string.IsNullOrWhiteSpace(ProdCode1))
                    {
                        await GoToErrorAsync(filterContext, next, res.BizCode, res.Message, res.Data);
                        return;
                    }
                    var res1 = await CheckMaintAsync(filterContext, next, ProdCode1);
                    if (res1.BizCode != CodeEnum.Success)
                    {
                        await GoToErrorAsync(filterContext, next, res.BizCode, res.Message, res.Data);
                        return;
                    }
                }
            }
            catch
            {
            }

            await base.OnActionExecutionAsync(filterContext, next);
        }

        private async Task<BizResult<object>> CheckMaintAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next, string _prodCode)
        {
            BizResult<object> result = new BizResult<object>();
            result.BizCode = CodeEnum.Success;
            GetMaintRequest request = new GetMaintRequest(_prodCode, mallId, groupId, projectId);
            ResultVO<object> resultVO = await APIClient.GetInstance.CheckAsync(request);

            if (resultVO.Code != CodeEnum.Success || resultVO.Data == null)
            {
                //await GoToErrorAsync(filterContext, next, resultVO.Code, resultVO.Message);
                result.BizCode = resultVO.Code;
                result.Message = resultVO.Message;
                return result;
            }

            if (resultVO.Data.BizCode != CodeEnum.Success)
            {
                //await GoToErrorAsync(filterContext, next, resultVO.Data.BizCode, resultVO.Data.Message, resultVO.Data.Data);
                return resultVO.Data;
            }
            return result;
        }

        //
        // 摘要:
        //     跳转到错误页面
        //
        // 参数:
        //   filterContext:
        //
        //   code:
        //
        //   message:
        //
        //   data:
        private void GoToError(ActionExecutingContext filterContext, CodeEnum code, string message, object data = null)
        {
            if (is_ajax)
            {
                filterContext.Result = new JsonDataResult<object>
                {
                    Code = (int)code,
                    Data = data,
                    Message = message
                };
                base.OnActionExecuting(filterContext);
                return;
            }

            string url = string.Format(host + "/a/commpage/abnormal/?code={1}&msg={2}", env, (int)code, message);
            if (code == CodeEnum.MAINT_EXPIRED_DELAY || code == CodeEnum.MAINT_RELATION_EXPIRED_DELAY)
            {
                url = string.Format(host + "/a/pms/emergency/?id=", env, data);
            }

            if (code < CodeEnum.MAINT_IS_NULL)
            {
                url = string.Format(host + "/a/commpage/systempro/?code={1}&msg={2}", env, (int)code, message);
            }

            filterContext.Result = new RedirectResult(url);
            base.OnActionExecuting(filterContext);
        }

        //
        // 摘要:
        //     跳转到错误页面
        //
        // 参数:
        //   filterContext:
        //
        //   code:
        //
        //   message:
        //
        //   data:
        private async Task GoToErrorAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next, CodeEnum code, string message, object data = null)
        {
            if (is_ajax)
            {
                filterContext.Result = new JsonDataResult<object>
                {
                    Code = (int)code,
                    Data = data,
                    Message = message
                };
                await base.OnActionExecutionAsync(filterContext, next);
                return;
            }

            string url = string.Format(host + "/a/commpage/abnormal/?code={1}&msg={2}", env, (int)code, message);
            if (code == CodeEnum.MAINT_EXPIRED_DELAY || code == CodeEnum.MAINT_RELATION_EXPIRED_DELAY)
            {
                url = string.Format(host + "/a/pms/emergency/?id={1}", env, data);
            }

            if (code < CodeEnum.MAINT_IS_NULL)
            {
                url = string.Format(host + "/a/commpage/systempro/?code={1}&msg={2}", env, (int)code, message);
            }

            filterContext.Result = new RedirectResult(url);
            await base.OnActionExecutionAsync(filterContext, next);
        }

        //
        // 摘要:
        //     校验环境
        //
        // 参数:
        //   filterContext:
        private void CheckEnv(ActionExecutingContext filterContext)
        {
            HttpRequest request = filterContext.HttpContext.Request;
            is_ajax = request.IsAjaxRequest() || !request.Method.Equals("GET", StringComparison.InvariantCultureIgnoreCase);
            string value = request.Host.Value;
            if (value.ToLower().IndexOf("mallcoo.net") > 0)
            {
                host = "//mp.mallcoo.net";
                env = "";
            }
            else if (value.ToLower().IndexOf("-t.shenyejituan.com") > 0)
            {
                host = "//mp-t.shenyejituan.com";
                env = "-t";
            }
            else if (value.ToLower().IndexOf("-uat.shenyejituan.com") > 0)
            {
                host = "//mem-mp-uat.shenyejituan.com";
                env = "-p";
            }
            else
            {
                host = "//mem-mp.shenyejituan.com";
                env = "";
            }
        }

        //
        // 摘要:
        //     检验头部参数
        private void CheckHeader(ActionExecutingContext filterContext)
        {
            HttpRequest request = filterContext.HttpContext.Request;
            long.TryParse(request.Headers["Mallcoo-MallID"], out mallId);
            long.TryParse(request.Headers["Mallcoo-GroupID"], out groupId);
            long.TryParse(request.Headers["Mallcoo-ProjectID"], out projectId);
        }
    }
}
