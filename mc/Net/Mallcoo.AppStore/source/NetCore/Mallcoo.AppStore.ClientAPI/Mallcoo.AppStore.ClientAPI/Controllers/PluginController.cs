using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.AppStore.ClientAPI.ContractModel;
using Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Model;
using Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Param;
using Mallcoo.AppStore.ClientAPI.ContractModel.DTO.Base;
using Mallcoo.AppStore.ClientAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.AppStore.ClientAPI.Controllers
{
    [Route("Plugin")]
    public class PluginController : BaseController
    {
        private readonly PluginService _pluginService;
        public PluginController(PluginService pluginService) {
            _pluginService = pluginService;
        }

        /// <summary>
        /// 获取轮播图列表
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetScrollPictureList")]
        public async Task<APIResponse<List<ScrollPictureModel>>> GetScrollPictureList()
        {
            return await _pluginService.GetScrollPictureList();
        }

        /// <summary>
        /// 获取一级、二级分类列表
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetPluginTypeList")]
        public async Task<APIResponse<List<PluginTypeModel>>> GetPluginTypeList()
        {
            return await _pluginService.GetPluginTypeList();
        }

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetPluginList")]
        public async Task<APIResponse<List<PluginModel>>> GetPluginList(PluginListModelParam request)
        {
            return await _pluginService.GetPluginList(request);
        }

        /// <summary>
        /// 获取插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetPluginDetial")]
        public async Task<APIResponse<PluginModel>> GetPluginDetial(PluginDetailParam request)
        {
            return await _pluginService.GetPluginDetial(request);
        }

    }
}