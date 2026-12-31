using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDSendCheck;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;

namespace ShoppingMall.ThirdParty.Service.Impl.JD
{
    public class JDSendService: BaseService
    {
        #region GetInstance

        private static Lazy<JDSendService> _instance = new Lazy<JDSendService>(() => new JDSendService());
        public static JDSendService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public JDSendService()
        {
        }
        #endregion


        /// <summary>
        /// 第三方日志 仓储
        /// </summary>
        public class ThirdPartyApiLogRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyApiLog, long> { }
        ThirdPartyApiLogRepository ThirdPartyApiLogRep
        {
            get { return RepositoryContainer.Resolve<ThirdPartyApiLogRepository>(); }
        }

        /// <summary>
        /// 调用JD接口同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public JDSendResponse<T> InvokeJDSendAPI<T>(BaseRequest request, string JDSendAPIMethod,bool isSpecfiedJson=false) where T : class, new()
        {
            JDSendResponse<T> response = new JDSendResponse<T>();

            if (!request.InvalidParams())
            {
                response.response.content.statusCode = -1;
                response.response.content.statusMessage = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                var requestJson = GetRequestJson(request, isSpecfiedJson);

                //获取公共参数param
                SortedDictionary<string, string> param = GetCommonParamsJDSend(JDSendAPIMethod, requestJson);

                //生成请求url
                var resultUrl = BuildGetUrl(JDSendApi, param);

                response = Common.CommonUtil.PostRequestWithHeader<JDSendResponse<T>>(resultUrl, GetRequestHeadersJDSend(), requestJson, out result);
                response.apiResult = result;


                #region 保存第三方接口调用日志
                ThirdPartyApiLog thirdLogModel = new ThirdPartyApiLog()
                {
                    RequestID = JDSendApi+"/"+ JDSendAPIMethod,
                    RequestInfo = CommonUtil.ToJson(request),
                    ResponseInfo = result,
                    CreateTime = DateTime.Now
                };
                ThirdPartyApiLogRep.Insert(thirdLogModel);
                #endregion
            }
            catch (Exception ex)
            {
                response.response.content.statusCode = -1;
                response.response.content.statusMessage = ex.Message;
                return response;
            }
            return response;

        }


        /// <summary>
        /// 京东速配下单接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public ResultDTO InvokeJDSendRecieveAPI(BaseRequest request, string JDSendAPIMethod, bool isSpecfiedJson = false)
        {
            ResultDTO response = new ResultDTO();

            if (!request.InvalidParams())
            {
                response.response.content.statusCode = -1;
                response.response.content.statusMessage = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                var requestJson = GetRequestJson(request, isSpecfiedJson);

                //获取公共参数param
                SortedDictionary<string, string> param = GetCommonParamsJDSend(JDSendAPIMethod, requestJson);

                //生成请求url
                var resultUrl = BuildGetUrl(JDSendApi, param);

                response = Common.CommonUtil.PostRequestWithHeader<ResultDTO>(resultUrl, GetRequestHeadersJDSend(), requestJson, out result);

                #region 保存第三方接口调用日志
                ThirdPartyApiLog thirdLogModel = new ThirdPartyApiLog()
                {
                    RequestID = JDSendApi + "/" + JDSendAPIMethod,
                    RequestInfo = CommonUtil.ToJson(request),
                    ResponseInfo = result,
                    CreateTime = DateTime.Now
                };
                ThirdPartyApiLogRep.Insert(thirdLogModel);
                #endregion
            }
            catch (Exception ex)
            {
                response.response.content.statusCode = -1;
                response.response.content.statusMessage = ex.Message;
                return response;
            }
            return response;
        }



        /// <summary>
        /// 京东速配运力校验接口、确认收获接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public JDSendResponse2<T> InvokeJDSendAPI2<T>(BaseRequest request, string JDSendAPIMethod, bool isSpecfiedJson = false) where T : class, new()
        {
            JDSendResponse2<T> response = new JDSendResponse2<T>();

            if (!request.InvalidParams())
            {
                response.response.content.resultCode = -1;
                response.response.content.resultMsg = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                var requestJson = GetRequestJson(request, isSpecfiedJson);

                //获取公共参数param
                SortedDictionary<string, string> param = GetCommonParamsJDSend(JDSendAPIMethod, requestJson);

                //生成请求url
                var resultUrl = BuildGetUrl(JDSendApi, param);

                response = Common.CommonUtil.PostRequestWithHeader<JDSendResponse2<T>>(resultUrl, GetRequestHeadersJDSend(), requestJson, out result);
                response.apiResult = result;

                #region 保存第三方接口调用日志
                ThirdPartyApiLog thirdLogModel = new ThirdPartyApiLog()
                {
                    RequestID = JDSendApi + "/" + JDSendAPIMethod,
                    RequestInfo = CommonUtil.ToJson(request),
                    ResponseInfo = result,
                    CreateTime = DateTime.Now
                };
                ThirdPartyApiLogRep.Insert(thirdLogModel);
                #endregion
            }
            catch (Exception ex)
            {
                response.response.content.resultCode = -1;
                response.response.content.resultMsg = ex.Message;
                return response;
            }
            return response;

        }       
    }
}
