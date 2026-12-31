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
        /// 生成商场单个小程序码 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetMallWxMiniAppWxaCodeModel>> GetMallWxaCodeAsync(GetMallWxMiniAppWxaCodeRequest param)
        {
            return await _client.PostAsync<GetMallWxMiniAppWxaCodeRequest, APIResponse<GetMallWxMiniAppWxaCodeModel>>(APIUrl.GetMallWxaCode, param);
        }

        /// <summary>
        /// 生成商场单个小程序码 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetMallWxMiniAppWxaCodeModel> GetMallWxaCode(GetMallWxMiniAppWxaCodeRequest param)
        {
            return _client.Post<GetMallWxMiniAppWxaCodeRequest, APIResponse<GetMallWxMiniAppWxaCodeModel>>(APIUrl.GetMallWxaCode, param);
        }

        /// <summary>
        /// 生成单个小程序码 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetWxaCodeAsync(GetWxMiniAppWxaCodeRequest param)
        {
            return await _client.PostAsync<GetWxMiniAppWxaCodeRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetWxaCode, param);
        }

        /// <summary>
        /// 生成单个小程序码 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<WxMiniAppWxaCodeModel> GetWxaCode(GetWxMiniAppWxaCodeRequest param)
        {
            return _client.Post<GetWxMiniAppWxaCodeRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetWxaCode, param);
        }

        /// <summary>
        /// 生成单个小程序码带path 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetPathWxaCodeAsync(GetWxMiniAppWxaCodePathRequest param)
        {
            return await _client.PostAsync<GetWxMiniAppWxaCodePathRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetPathWxaCode, param);
        }

        /// <summary>
        /// 生成单个小程序码带path 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<WxMiniAppWxaCodeModel> GetPathWxaCode(GetWxMiniAppWxaCodePathRequest param)
        {
            return _client.Post<GetWxMiniAppWxaCodePathRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetPathWxaCode, param);
        }

        /// <summary>
        /// 生成商场的所有小程序码 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<MallWxMiniAppWxaCodeModel>>> GetMallWxaCodesAsync(GetMallWxMiniAppWxaCodesRequest param)
        {
            return await _client.PostAsync<GetMallWxMiniAppWxaCodesRequest, APIResponse<List<MallWxMiniAppWxaCodeModel>>>(APIUrl.GetMallWxaCodes, param);
        }

        /// <summary>
        ///  生成商场的所有小程序码 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<List<MallWxMiniAppWxaCodeModel>> GetMallWxaCodes(GetMallWxMiniAppWxaCodesRequest param)
        {
            return _client.Post<GetMallWxMiniAppWxaCodesRequest, APIResponse<List<MallWxMiniAppWxaCodeModel>>>(APIUrl.GetMallWxaCodes, param);
        }


        /// <summary>
        /// 生成单个小程序码带path没有次数限制的 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetPathWxaCodeUnlimitAsync(GetWxMiniAppWxaCodePathRequest param)
        {
            return await _client.PostAsync<GetWxMiniAppWxaCodePathRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetPathWxaCodeUnlimit, param);
        }

        /// <summary>
        /// 生成单个小程序码带path没有次数限制的 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<WxMiniAppWxaCodeModel> GetPathWxaCodeUnlimit(GetWxMiniAppWxaCodePathRequest param)
        {
            return _client.Post<GetWxMiniAppWxaCodePathRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetPathWxaCodeUnlimit, param);
        }


        /// <summary>
        /// 生成单个小程序码带path没有次数限制的 不处理path 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetPathWxaCodeUnlimit2Async(GetWxMiniAppWxaCodePathRequest param)
        {
            return await _client.PostAsync<GetWxMiniAppWxaCodePathRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetPathWxaCodeUnlimit2, param);
        }

        /// <summary>
        /// 生成单个小程序码带path没有次数限制的 不处理path 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<WxMiniAppWxaCodeModel> GetPathWxaCodeUnlimit2(GetWxMiniAppWxaCodePathRequest param)
        {
            return _client.Post<GetWxMiniAppWxaCodePathRequest, APIResponse<WxMiniAppWxaCodeModel>>(APIUrl.GetPathWxaCodeUnlimit2, param);
        }

        /// <summary>
        /// 生成单个小程序码，支持任意长度
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeResponse>> GetWxaShortCodeAsync(GetWxaShortCodeRequest param)
        {
            return await _client.PostAsync<GetWxaShortCodeRequest, APIResponse<GetWxaShortCodeResponse>>(APIUrl.GetWxaShortCode, param);
        }

        /// <summary>
        /// 生成单个小程序码，支持任意长度
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetWxaShortCodeResponse> GetWxaShortCode(GetWxaShortCodeRequest param)
        {
            return _client.Post<GetWxaShortCodeRequest, APIResponse<GetWxaShortCodeResponse>>(APIUrl.GetWxaShortCode, param);
        }

        #region 上传oss
        /// <summary>
        /// 生成单个小程序码，支持任意长度
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeResponse>> GetWxaShortCodeV2Async(GetWxaShortCodeRequest param)
        {
            return await _client.PostAsync<GetWxaShortCodeRequest, APIResponse<GetWxaShortCodeResponse>>(APIUrl.GetWxaShortCodeV2, param);
        }

        /// <summary>
        /// 生成单个小程序码，支持任意长度
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetWxaShortCodeResponse> GetWxaShortCodeV2(GetWxaShortCodeRequest param)
        {
            return _client.Post<GetWxaShortCodeRequest, APIResponse<GetWxaShortCodeResponse>>(APIUrl.GetWxaShortCodeV2, param);
        }
        #endregion
        /// <summary>
        /// 添加小程序短码,不生成微信二维码
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeResponse>> GetShortCodeAsync(GetWxaShortCodeRequest param)
        {
            return await _client.PostAsync<GetWxaShortCodeRequest, APIResponse<GetWxaShortCodeResponse>>(APIUrl.GetShortCode, param);
        }

        /// <summary>
        /// 添加小程序短码,不生成微信二维码
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetWxaShortCodeResponse> GetShortCode(GetWxaShortCodeRequest param)
        {
            return _client.Post<GetWxaShortCodeRequest, APIResponse<GetWxaShortCodeResponse>>(APIUrl.GetShortCode, param);
        }

        /// <summary>
        /// 生成单个小程序码，支持任意长度
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeOrignResponse>> GetWxaShortCodeOrignAsync(GetWxaShortCodeOrignRequest param)
        {
            return await _client.PostAsync<GetWxaShortCodeOrignRequest, APIResponse<GetWxaShortCodeOrignResponse>>(APIUrl.GetWxaShortCodeOrign, param);
        }

        /// <summary>
        /// 生成单个小程序码，支持任意长度
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetWxaShortCodeOrignResponse> GetWxaShortCodeOrign(GetWxaShortCodeOrignRequest param)
        {
            return _client.Post<GetWxaShortCodeOrignRequest, APIResponse<GetWxaShortCodeOrignResponse>>(APIUrl.GetWxaShortCodeOrign, param);
        }

        /// <summary>
        /// 生成小程序Url Schema
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GenerateSchemeResponse>> GenerateSchemeAsync(GenerateSchemeRequest param)
        {
            return await _client.PostAsync<GenerateSchemeRequest, APIResponse<GenerateSchemeResponse>>(APIUrl.GenerateScheme, param);
        }

        /// <summary>
        /// 生成小程序Url Schema
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetWxaShortCodeOrignResponse> GenerateScheme(GenerateSchemeRequest param)
        {
            return _client.Post<GenerateSchemeRequest, APIResponse<GetWxaShortCodeOrignResponse>>(APIUrl.GenerateScheme, param);
        }

        /// <summary>
        /// 查询当前小程序的基本信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetBasicAppMessageModel>> GetBasicAppMessageAsync(GetBasicAppMessageRequest param)
        {
            return await _client.PostAsync<GetBasicAppMessageRequest, APIResponse<GetBasicAppMessageModel>>(APIUrl.GetBasicAppMessage, param);
        }

        /// <summary>
        /// 查询当前小程序的基本信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetBasicAppMessageModel> GetBasicAppMessage(GetBasicAppMessageRequest param)
        {
            return _client.Post<GetBasicAppMessageRequest, APIResponse<GetBasicAppMessageModel>>(APIUrl.GetBasicAppMessage, param);
        }

        /// <summary>
        /// 获取默认通用码地址
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetDefaultCommonCodeModel>> GetDefaultCommonCodeAsync(GetDefaultCommonCodeRequest param)
        {
            return await _client.PostAsync<GetDefaultCommonCodeRequest, APIResponse<GetDefaultCommonCodeModel>>(APIUrl.GetDefaultCommonCode, param);
        }

        /// <summary>
        /// 获取默认通用码地址
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetDefaultCommonCodeModel> GetDefaultCommonCode(GetDefaultCommonCodeRequest param)
        {
            return _client.Post<GetDefaultCommonCodeRequest, APIResponse<GetDefaultCommonCodeModel>>(APIUrl.GetDefaultCommonCode, param);
        }


    }
}
