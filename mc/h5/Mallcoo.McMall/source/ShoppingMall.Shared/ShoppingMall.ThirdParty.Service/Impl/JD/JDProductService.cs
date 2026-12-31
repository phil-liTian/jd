
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JD
{
    public class JDProductService: BaseService
    {

        #region GetInstance

        private static Lazy<JDProductService> _instance = new Lazy<JDProductService>(() => new JDProductService());
        public static JDProductService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public JDProductService()
        {
        }
        #endregion
        

        /// <summary>
        /// 调用JD接口同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public JDResponse<T> InvokeJDAPI<T>(BaseRequest request, string JDAPIMethodUrl, bool isRetry = false, int retryTime = 3) where T : class, new()
        {
            retryTime = retryTime > 3 ? 3 : retryTime;//最大重试三次

            JDResponse<T> response = new JDResponse<T>();

            if (!request.InvalidParams())
            {
                response.success = false;
                response.resultMsg = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                response = Common.CommonUtil.PostRequestWithHeader<JDResponse<T>>(JDdApi + JDAPIMethodUrl, GetRequestHeaders2(), request, out result);
                response.apiResult = result;

                //加入重试机制
                if (!response.success && isRetry && retryTime > 0)
                {
                    Thread.Sleep(1 / retryTime * 6 * 1000);
                    return InvokeJDAPI<T>(request, JDAPIMethodUrl, true, retryTime - 1);
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.resultMsg = ex.Message;
                return response;
            }
            return response;

        }
        
        /// <summary>
        /// 调用JD接口同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public JDResponse<string> InvokeJDAPIString(BaseRequest request, string JDAPIMethodUrl) 
        {
            JDResponse<string> response = new JDResponse<string>();

            if (!request.InvalidParams())
            {
                response.success = false;
                response.resultMsg = "参数异常";
                return response;
            }

            string result = string.Empty;

            response = Common.CommonUtil.PostRequestWithHeader<JDResponse<string>>(JDdApi + JDAPIMethodUrl, GetRequestHeaders2(), request, out result);
            response.apiResult = result;

            return response;

        }

        /// <summary>
        /// 调用JD接口同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public JDResponse<Dictionary<string,string>> InvokeJDAPIDic(BaseRequest request, string JDAPIMethodUrl)
        {
            JDResponse<Dictionary<string,string>> response = new JDResponse<Dictionary<string, string>> ();

            if (!request.InvalidParams())
            {
                response.success = false;
                response.resultMsg = "参数异常";
                return response;
            }

            string result = string.Empty;

            response = Common.CommonUtil.PostRequestWithHeader<JDResponse<Dictionary<string, string>>>(JDdApi + JDAPIMethodUrl, GetRequestHeaders2(), request, out result);
            response.apiResult = result;

            return response;

        }

        /// <summary>
        /// 异步调用JD接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public async Task<JDResponse<T>> InvokeJDAPIAsync<T>(BaseRequest request, string JDAPIMethodUrl) where T : class, new()
        {
            JDResponse<T> response = new JDResponse<T>();

            if (!request.InvalidParams())
            {
                response.success = false;
                response.resultMsg = "参数异常";
                return response;
            }

            response =await Common.CommonUtil.PostRequestWithHeaderAsync<JDResponse<T>>(JDdApi + JDAPIMethodUrl, GetRequestHeaders2(), request);

            return response;

        }

        /// <summary>
        /// 获取商品组编码接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public JDResponse<List<FindWareGroupsResponse>> FindWareGroups(FindWareGroupsRequest request)
        {
            JDResponse<List<FindWareGroupsResponse>> JDResponse = new JDResponse<List<FindWareGroupsResponse>>();

            #region 1. request基础信息验证

            //该方法无需验证

            #endregion

            #region 2. 请求参数及URL预处理

            var appSecret = "";//配置化处理

            //获取公共参数param
            SortedDictionary<string, string> param = new SortedDictionary<string, string>();
            //SortedDictionary<string, string> param = GetCommonParams("sc.sku.read.findWareGroups");

            //待确认，是否具体接口实际入参，不用签名
            //request.pin = "qqlixiang12";
            //param.Add("pageNo",request.PageNo.ToString());
            //param.Add("pageSize", request.PageSize.ToString());
            //param.Add("pin","qqlixiang12");

            //生成签名
            //string sign = GetSign(param,appSecret);
            //param.Add("sign",sign);

            //生成请求url
            //var resultUrl = BuildGetUrl(jdApi, param);
            var resultUrl = JDdApi + JDUrlConfig.FindWareGroups;

            #endregion

            #region 3. 调用接口

            string result = string.Empty;

            JDResponse = Common.CommonUtil.PostRequestWithHeader<JDResponse<List<FindWareGroupsResponse>>>(resultUrl, GetRequestHeaders2(), request, out result);

            #endregion

            #region 4. 返回数据模型处理

            return JDResponse;

            #endregion
        }

    }
}
