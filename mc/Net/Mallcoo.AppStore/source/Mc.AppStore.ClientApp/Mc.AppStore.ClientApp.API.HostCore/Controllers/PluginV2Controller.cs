using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.AppStore.ClientApp.Service;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.AppStore.Entity;

namespace Mc.AppStore.ClientApp.API.HostCore.Controllers
{
	public class PluginV2Controller : BaseApiController
	{
        /// <summary>
        /// 获取基础配置信息(一、二级分类)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BasicConfigResponse> GetBasicConfig()
        {
            return await PluginV2Service.GetBasicConfig();

        }

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PluginListModelResponse> GetPluginV2List(PluginListModelRequest request)
        {
            return await PluginV2Service.GetPluginV2List(request);

        }
    }
}
