using Mallcoo.H5.PageRedirect.Filter;
using Mallcoo.H5.PageRedirect.Filter.Apollo;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Service.ContractModel.PageSetting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// h5页面配置
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class PageSettingController : BaseApiController
    {
        /// <summary>
        ///  获取页面重定向配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<ConcurrentDictionary<string, List<PageSettingModel>>>> GetDefaultConfig(GetPageSettingConfigParam request)
        {
            ResponseModel<ConcurrentDictionary<string, List<PageSettingModel>>> response = new ResponseModel<ConcurrentDictionary<string, List<PageSettingModel>>>()
            {
                Data = new ConcurrentDictionary<string, List<PageSettingModel>>()
            };
            //注：这些逻辑不好放到service中去，因为service与host可能版本不一致会导致问题
            //获取默认apollo配置
            ApolloAppConfig apolloConfig = await RedirectManager.GetDefaultConfig();
            if (apolloConfig == null || apolloConfig.IsInvalid())
            {
                return response;
            }

            //没有指定哪个业务时，返回全部配置
            if (request == null || string.IsNullOrWhiteSpace(request.AppID))
            {
                response.Data = apolloConfig.Properties;
                return response;
            }

            //指定了则只返回该业务配置
            string key = request.AppID.ToLower();
            if (apolloConfig.Properties.TryGetValue(request.AppID.ToLower(), out List<PageSettingModel> pageModels))
            {
                response.Data.TryAdd(key, pageModels);
            }

            return response;
        }
    }
}
