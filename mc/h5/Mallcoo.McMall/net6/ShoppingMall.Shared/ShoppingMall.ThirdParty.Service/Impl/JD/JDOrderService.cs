
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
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
    public class JDOrderService: BaseService
    {
        #region GetInstance

        private static Lazy<JDOrderService> _instance = new Lazy<JDOrderService>(() => new JDOrderService());
        public static JDOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public JDOrderService()
        {
        }
        #endregion

        #region 仓储初始化

        /// <summary>
        /// 第三方日志 仓储
        /// </summary>
        public class ThirdPartyApiLogRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyApiLog, long> { }
        ThirdPartyApiLogRepository ThirdPartyApiLogRep
        {
            get { return RepositoryContainer.Resolve<ThirdPartyApiLogRepository>(); }
        }
        #endregion

        /// <summary>
        /// 调用JD接口同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <param name="isRetry"></param>
        /// <param name="retryTime"></param>
        /// <returns></returns>
        public JDResponse<T> InvokeJDAPI<T>(BaseRequest request, string JDAPIMethodUrl,bool isRetry=false, int retryTime=3) where T : class, new()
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
                response = Common.CommonUtil.PostRequestWithHeader<JDResponse<T>>(JDdApi + JDAPIMethodUrl,GetRequestHeaders2(), request, out result);
                response.apiResult = result;
                
                #region 保存第三方接口调用日志
                ThirdPartyApiLog thirdLogModel = new ThirdPartyApiLog()
                {
                    RequestID = JDdApi + JDAPIMethodUrl,
                    RequestInfo = CommonUtil.ToJson(request),
                    ResponseInfo = result,
                    CreateTime = DateTime.Now
                };
                ThirdPartyApiLogRep.Insert(thirdLogModel);
                #endregion

                //加入重试机制
                if (!response.success && isRetry && retryTime > 0)
                {
                    Thread.Sleep(1 / retryTime * 3 * 1000);
                    return InvokeJDAPI<T>(request, JDAPIMethodUrl, true, retryTime - 1);
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.resultMsg = ex.Message;
            }
            return response;
        }

    }
}
