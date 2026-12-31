using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.API.Client
{
    /// <summary>
    /// 关于小程序码的相关接口
    /// </summary>
    public partial class LiteAppServiceClient
    {

        /// <summary>
        /// 获取模板列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetTemplateListResponse>> GetTemplateListAsync(GetTemplateListRequest param)
        {
            return await _client.PostAsync<GetTemplateListRequest, APIResponse<GetTemplateListResponse>>(APIUrl.GetTemplateList, param);
        }

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<PluginListModel>> PluginListAsync(PluginListRequest param)
        {
            return await _client.PostAsync<PluginListRequest, APIResponse<PluginListModel>>(APIUrl.PluginList, param);
        }

        /// <summary>
        /// 获取草稿列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetDraftListResponse>> GetDraftListAsync(GetDraftListRequest param)
        {
            return await _client.PostAsync<GetDraftListRequest, APIResponse<GetDraftListResponse>>(APIUrl.GetDraftList, param);
        }

        /// <summary>
        /// 获取模板列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<AddDraftTemplateModel>> AddDraftToTemplateAsync(AddDraftTemplateRequest param)
        {
            return await _client.PostAsync<AddDraftTemplateRequest, APIResponse<AddDraftTemplateModel>>(APIUrl.AddDraftToTemplate, param);
        }
    }
}
