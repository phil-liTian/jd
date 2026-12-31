using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    /// <summary>
    /// 发布系统相关接口
    /// </summary>
    [Route("Publish/[action]")]
    public class PublishController : ApiControllerBase
    {
        private PublishService publishService = new PublishService();

        /// <summary>
        /// 获取模板列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GetTemplateListResponse>> GetTemplateList(GetTemplateListRequest request)
        {
            var result = await publishService.GetTemplateList(request);
            return APIResponse<GetTemplateListResponse>.Success(result);
        }

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<PluginListModel>> PluginList(PluginListRequest request)
        {
            var result = await publishService.PluginList(request);
            return APIResponse<PluginListModel>.Success(result);
        }

        /// <summary>
        /// 获取草稿列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GetDraftListResponse>> GetDraftList(GetDraftListRequest request)
        {
            var result = await publishService.GetDraftList(request);
            return APIResponse<GetDraftListResponse>.Success(result);
        }

        /// <summary>
        /// 将草稿箱的草稿选为小程序代码模版
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<AddDraftTemplateModel>> AddDraftToTemplate(AddDraftTemplateRequest request)
        {
            var result = await publishService.AddDraftToTemplate(request);
            return APIResponse<AddDraftTemplateModel>.Success(result);
        }

    }
}
