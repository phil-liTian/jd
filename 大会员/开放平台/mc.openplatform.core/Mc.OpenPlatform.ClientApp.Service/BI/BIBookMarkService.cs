using Mc.DataAccess.Model.Bookmark.BaseModel;
using Mc.DataAccess.Model.Bookmark.ImplRequest;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Basic;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.BI
{
    /// <summary>
    /// BI数据 访问量非常高
    /// </summary>
    public class BIBookMarkService
    {
        /// <summary>
        /// 事件分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkEventResult(BookmarkEventResultRequest param)
        {
            if (param == null || param.ProjectId == 0 || param.APIId == "" || param.StartDate == null || param.EndDate == "")
            {
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<BaseBookmarkModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetBookmarkEventResultAsync(param);
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetBookmarkEventResultAsync(param);
            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response.Data;
            result.Message = "TraceID:" + param.Header.TraceID + ";" + response.Message;


            return result;
        }

        /// <summary>
        /// 模板分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkTemplateResult(BookmarkTemplateResultRequest param)
        {
            if (param == null || param.ProjectId == 0 || param.APIId== "" || param.StartDate == null || param.EndDate=="")
            {
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<BaseBookmarkModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetBookmarkTemplateResultAsync(param);
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetBookmarkTemplateResultAsync(param);
            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response.Data;
            result.Message = "TraceID:" + param.Header.TraceID + ";" + response.Message;


            return result;
        }

        /// <summary>
        /// 分布分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkScatterResult(BookmarkScatterResultRequest param)
        {
            if (param == null || param.ProjectId == 0 || param.APIId == "" || param.StartDate == null || param.EndDate == "")
            {
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<BaseBookmarkModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetBookmarkScatterResultAsync(param);
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetBookmarkScatterResultAsync(param);
            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response.Data;
            result.Message = "TraceID:" + param.Header.TraceID + ";" + response.Message;


            return result;
        }

        /// <summary>
        /// 留存分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkRetentionResult(BookmarkRetentionResultRequest param)
        {
            if (param == null || param.ProjectId == 0 || param.APIId == "" || param.StartDate == null || param.EndDate == "")
            {
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<BaseBookmarkModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetBookmarkRetentionResultAsync(param);
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetBookmarkRetentionResultAsync(param);
            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response.Data;
            result.Message = "TraceID:" + param.Header.TraceID + ";" + response.Message;


            return result;
        }

        /// <summary>
        /// 漏斗分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkFunnelResult(BookmarkFunnelResultRequest param)
        {
            if (param == null || param.ProjectId == 0 || param.APIId == "" || param.StartDate == null || param.EndDate == "")
            {
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<BaseBookmarkModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetBookmarkFunnelResultAsync(param);
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetBookmarkFunnelResultAsync(param);
            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response.Data;
            result.Message = "TraceID:" + param.Header.TraceID + ";" + response.Message;


            return result;
        }

        /// <summary>
        /// 关联分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkAssociationResult(BookmarkAssociationResultRequest param)
        {
            if (param == null || param.ProjectId == 0 || param.APIId == "" || param.StartDate == null || param.EndDate == "")
            {
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<BaseBookmarkModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetBookmarkAssociationResultAsync(param);
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetBookmarkAssociationResultAsync(param);

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response.Data;
            result.Message = "TraceID:" + param.Header.TraceID + ";" + response.Message;


            return result;
        }

        /// <summary>
        /// 属性分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkAttributeResult(BookmarkAttributeResultRequest param)
        {
            if (param == null || param.ProjectId == 0 || param.APIId == "")
            {
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<BaseBookmarkModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetBookmarkAttributeResultAsync(param);
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetBookmarkAttributeResultAsync(param);

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response.Data;
            result.Message = "TraceID:"+param.Header.TraceID+";" + response.Message;


            return result;
        }


    }

}
