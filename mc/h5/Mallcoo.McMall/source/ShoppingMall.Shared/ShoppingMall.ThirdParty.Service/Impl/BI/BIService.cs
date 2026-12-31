using ShoppingMall.ThirdParty.Service.Model.BI;
using ShoppingMall.ThirdParty.Service.Model.JD;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace ShoppingMall.ThirdParty.Service.Impl.BI
{
    public class BIService : BaseService
    {
        #region GetInstance

        private static Lazy<BIService> _instance = new Lazy<BIService>(() => new BIService());
        public static BIService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public BIService()
        {
        }
        #endregion

        /// <summary>
        /// BIBaseUrl
        /// </summary>
        public readonly string BIBaseUrl = ConfigurationManager.AppSettings["BIBaseUrl"].ToString();

        /// <summary>
        /// 调用BI接口同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="BIAPIMethodUrl"></param>
        /// <returns></returns>
        public GetECommerceTrackRecordsResponse InvokeBIAPI<T>(BaseRequest request, string BIAPIMethodUrl) where T : class, new()
        {
            GetECommerceTrackRecordsResponse response = new GetECommerceTrackRecordsResponse();

            if (!request.InvalidParams())
            {
                response.Success = false;
                response.Msg = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                response = Common.CommonUtil.PostRequestWithHeader<GetECommerceTrackRecordsResponse>(BIBaseUrl + BIAPIMethodUrl, new Dictionary<string, string>(), request, out result);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Msg = ex.Message;
                return response;
            }
            return response;

        }

    }
}
