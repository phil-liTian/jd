using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.API
{
    /// <summary>
    /// 支持插件列表调用的接口
    /// </summary>
    public class PluginApiController : BasicApiController
    {
        #region init

        private PluginService pluginService = new PluginService();

        #endregion

        /// <summary>
        /// 获取小程序异常信息列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<GetPluginesPageModel>> GetPlugines(GetPluginesRequest request)
        {
            var result = new ResponseModel<GetPluginesPageModel>()
            {
                Code = 1,
                Data = new GetPluginesPageModel()
            };
            var plugines = await pluginService.GetPageList(request.PageSize, request.PageIndex);
            result.Data = new GetPluginesPageModel()
            {
                 Plugines = new Pager<GetPluginesPageEntity>()
                {
                    Data = new List<GetPluginesPageEntity>(),
                    TotalCount = plugines.Item2,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };

            foreach (var item in plugines.Item1)
            {
                result.Data.Plugines.Data.Add(new GetPluginesPageEntity()
                {
                    ID = item.ID,
                    PluginName = item.PluginName,
                    PluginAppId = item.PluginAppId,
                    Tag = item.Tag,
                    Version = item.Version,
                    IsInternalText = item.IsInternal ? "是" : "否",
                    PluginStateText = item.PluginState.GetDesc(),
                    CreateTime = item.CreateTime,
                    Export=item.Export
                });
            }

            return result;
        }

        /// <summary>
        /// 添加插件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<AddPluginModel>> AddPlugin(Plugin request)
        {
            var result = new ResponseModel<AddPluginModel>()
            {
                Code = 1,
                Data = new AddPluginModel()
            };
            await pluginService.Add(request);
            return result;
        }

        /// <summary>
        /// 修改插件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<AddPluginModel>> UpdatePlugin(Plugin request)
        {
            var result = new ResponseModel<AddPluginModel>()
            {
                Code = 1,
                Data = new AddPluginModel()
            };
            await pluginService.Update(request);
            return result;
        }

        /// <summary>
        /// 获取某个插件的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<PluginModel>> GetPlugin(GetPluginRequest request)
        {
            ResponseModel<PluginModel> result = new ResponseModel<PluginModel>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            var plugin = await pluginService.GetPlugin(request.PluginId);
            result.Data = new PluginModel()
            {
                ID = plugin.ID,
                PluginName = plugin.PluginName,
                Tag = plugin.Tag,
                PluginAppId = plugin.PluginAppId,
                Version = plugin.Version,
                IsInternal = plugin.IsInternal,
                PluginStateValue = (int)plugin.PluginState
            };
            return result;
        }
    }
}