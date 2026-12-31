using Mc.Custom.OpenAPI.HostCore.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Controllers;
using Mc.Custom.OpenAPI.ContractModel;
using Mc.Custom.OpenAPI.HostCore.Config;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;

namespace Mc.Custom.OpenAPI.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class YSParamCheckAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// 参数校验
        /// </summary>
        /// <param name="actionContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            CommonRequestModel reqModel = null;
            if (actionContext.ActionArguments.Count > 0)
            {
                foreach (var dic in actionContext.ActionArguments)
                {
                    reqModel = dic.Value as CommonRequestModel;
                    if (reqModel != null)
                    {
                        break;
                    }
                }
            }

            if (reqModel == null && actionContext.Request.Content != null)
            {
                reqModel = await actionContext.Request.Content.ReadAsAsync<CommonRequestModel>(WebApiConfig.MediaTypeFormatters);
                if (reqModel != null)
                {
                    actionContext.ActionArguments.Add(Guid.NewGuid().ToString("N"), reqModel);
                }
            }
            if(reqModel == null)
            {
                actionContext.Response = actionContext.Request.CreateResponse(BaseApiController.Error("参数不正确!"));
            }
            else
            {
                var timespan = (DateTime.Now.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalMilliseconds;
                if (timespan > (reqModel.Timestamp + 1000*60*10))
                {
                    actionContext.Response = actionContext.Request.CreateResponse(BaseApiController.Error("请求已失效!"));
                }
                else
                {
                    var signKey = await GetInterfaceKey(Util.Config.YS_SIGN_KEY);
                    if(string.IsNullOrEmpty(signKey))
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(BaseApiController.Error("无效的签名key!"));
                    }
                    var sign = Mc.Util.EncryptHelper.MD5EncryptTo32($"{reqModel.Timestamp}||{reqModel.Nonce}||{signKey}");
                    if(reqModel.Sign != sign)
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(BaseApiController.Error("签名不正确!"));
                    }
                }
            }
            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }

        public async Task<string> GetInterfaceKey(string key)
        {
            var config = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigByKeyAsync(new MallExtentionConfigRequest {
                ConfigKey = key
            });
            if(config.Code == 0|| string.IsNullOrEmpty(config.Data?.ConfigValue))
            {
                return "";
            }
            return config.Data.ConfigValue;
        }
    }
}
