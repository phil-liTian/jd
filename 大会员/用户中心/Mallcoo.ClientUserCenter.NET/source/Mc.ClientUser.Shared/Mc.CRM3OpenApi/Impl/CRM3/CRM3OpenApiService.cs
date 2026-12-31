using Mc.CRM3OpenApi.Common;
using Mc.CRM3OpenApi.Model.CRM3;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Impl.CRM3
{
    public class CRM3OpenApiService
    {
        #region GetInstance

        private static Lazy<CRM3OpenApiService> _instance = new Lazy<CRM3OpenApiService>(() => new CRM3OpenApiService());
        public static CRM3OpenApiService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        public CRM3OpenApiService()
        {
        }
        #endregion

        /// <summary>
        /// 从Raven.Rpc.Tracing.TracingContextData中拷贝而来
        /// </summary>
        private const string RequestHeaderKey = "__raven_RequestHeader";

        /// <summary>
        /// 默认Header - Json格式数据
        /// </summary>
        private const string CONTENT_TYPE_JSON = "application/json";
        /// <summary>
        /// 默认Header - 缓存机制
        /// </summary>
        private const string CACHE_CONTROL_NOCACHE = "no-cache";

        public readonly string CRM3OpenApi_BaseUrl = ConfigurationManager.AppSettings["CRM3OpenApi_BaseUrl"] != null ? ConfigurationManager.AppSettings["CRM3OpenApi_BaseUrl"].ToString() : "";

        public readonly string AiPhotoBonus_BaseUrl = ConfigurationManager.AppSettings["AiPhotoBonus_BaseUrl"] != null ? ConfigurationManager.AppSettings["AiPhotoBonus_BaseUrl"].ToString() : "";

        public CRM3OpenApiBaseResponse<T> InvokeOpenAPI<T>(BaseRequest request, string methodName)
        {
            CRM3OpenApiBaseResponse<T> response = new CRM3OpenApiBaseResponse<T>();

            string result = string.Empty;

            try
            {
                request = PackageRequest(request);

                var requestJson = GetRequestJson(request);

                //生成请求url
                var resultUrl = CRM3OpenApi_BaseUrl+ methodName;

                var postRes = Common.CommonUtil.PostRequestWithHeader<InvokeResponse<T>>(resultUrl, GetRequestHeaders(), requestJson, out result);

                if (postRes.Code != 1 || postRes.Data == null)
                {
                    response.Code = postRes.Code;
                    response.Message = postRes.Message;
                }

                else
                {
                    response.Code = postRes.Data.bizCode;
                    response.Message = postRes.Data.msg;
                    response.Data = postRes.Data.data;
                }
            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = ex.Message;
                return response;
            }
            return response;

        }

        public async Task<CRM3OpenApiBaseResponse<T>> InvokeOpenAPIAsync<T>(BaseRequest request, string methodName)
        {
            CRM3OpenApiBaseResponse<T> response = new CRM3OpenApiBaseResponse<T>();

            try
            {
                request=PackageRequest(request);

                var requestJson = GetRequestJson(request);

                //生成请求url
                var resultUrl = CRM3OpenApi_BaseUrl + methodName;

                var postRes = await Common.CommonUtil.PostRequestToWithHeaderAsync<InvokeResponse<T>>(resultUrl, GetRequestHeaders(), requestJson);

                if (postRes.Code != 1 || postRes.Data == null)
                {
                    response.Code = postRes.Code;
                    response.Message = postRes.Message;
                }

                else 
                {
                    response.Code = postRes.Data.bizCode;
                    response.Message = postRes.Data.msg;
                    response.Data = postRes.Data.data;
                }
               
            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = ex.Message;
                return response;
            }
            return response;

        }

        public async Task<CRM3OpenApiBaseResponse> InvokeOpenAPIAsync(BaseRequest request, string methodName)
        {
            CRM3OpenApiBaseResponse response = new CRM3OpenApiBaseResponse();

            try
            {

                request = PackageRequest(request);

                var requestJson = GetRequestJson(request);

                //生成请求url
                var resultUrl = CRM3OpenApi_BaseUrl + methodName;

                var postRes = await Common.CommonUtil.PostRequestToWithHeaderAsync<InvokeResponse<Object>>(resultUrl, GetRequestHeaders(), requestJson);

                if (postRes.Code != 1 || postRes.Data == null)
                {
                    response.Code = postRes.Code;
                    response.Message = postRes.Message;
                }

                else
                {
                    response.Code = postRes.Data.bizCode;
                    response.Message = postRes.Data.msg;
                }

            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = ex.Message;
                return response;
            }
            return response;

        }

        #region Request 处理
        /// <summary>
        /// Request 处理
        /// </summary>
        /// <typeparam name="TRequest">继承于Raven.Rpc.IContractModel.RequestModel</typeparam>
        /// <param name="request">接口请求入参类别</param>
        /// <returns></returns>
        private static TRequest PackageRequest<TRequest>(TRequest request)
            where TRequest : Raven.Rpc.IContractModel.RequestModel
        {
            if (request == null) { return request; }
            //如果请求中已经有Header了，则此处不再对Header做特殊处理
            if (request.Header != null && !string.IsNullOrEmpty(request.Header.TraceID)) { return request; }

            try
            {
                request.Header = Raven.Rpc.Tracing.Util.TracingContextHelper.GetContextItem<Raven.Rpc.IContractModel.Header>(RequestHeaderKey);
            }
            catch { }

            return request;
        }
        #endregion

        public async Task<InvokeResponse<T>> AIPhotoBonusInvokeOpenAPIAsync<T>(BaseRequest request, string methodName)
        {
            InvokeResponse<T> response = new InvokeResponse<T>();

            try
            {
                var requestJson = GetRequestJson(request);

                //生成请求url
                var resultUrl = AiPhotoBonus_BaseUrl + methodName;

                var postRes = await Common.CommonUtil.PostRequestToWithHeaderAsync<InvokeResponse<T>>(resultUrl, GetRequestHeaders(), requestJson);

                if (postRes.Code != 1 || postRes.Data == null)
                {
                    response.Code = postRes.Code;
                    response.Message = postRes.Message;
                }

                else
                {
                    response.Code = postRes.Code;
                    response.Message = postRes.Message;
                    response.Data = postRes.Data;
                }

            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = ex.Message;
                return response;
            }
            return response;

        }

        #region base methods

        private Dictionary<string, string> GetRequestHeaders()
        {
            Dictionary<string, string> headers = new Dictionary<string, string>();

            return headers;
        }

        private string GetRequestJson(object request)
        {
            var dictionary = CommonUtil.JsonToDictionary(CommonUtil.ToJson(request));

            //var requestJson = "[" + CommonUtil.ToJson(dictionary) + "]";

            var requestJson = CommonUtil.ToJson(dictionary);

            return requestJson;
        }

        #endregion
    }
}
