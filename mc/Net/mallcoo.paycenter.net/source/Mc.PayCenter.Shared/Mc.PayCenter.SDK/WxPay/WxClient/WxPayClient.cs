using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.SDK.WxPay.WxResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.SDK.WxPay.WxClient
{
    /// <summary>
    /// 微信支付客户端 
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    public class WxPayClient<TRequest, TResponse> where TRequest : WxPayModel where TResponse : WxResult.WxResult
    {
        protected static Log _log = new Log("WxPayClient");

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> ExcuteAsync(TRequest data)
        {
            data.Sign = WxPayDataBuilder.MakeSign(data, data.SignType);
            var xml = WxPayDataBuilder.ToXml(data);
            _log.Info("{0}", xml);
            string response;
            try
            {
                response = await HttpUtil.PostAsync(xml, data.Url);
            }
            catch (System.Exception ex)
            {
                _log.Error(ex, "微信请求接口异常");
                throw new McPayException(Enum.ResponseCode.UnifiedOrderTimeout);
            }

            _log.Info("{0}", response);
            return WxPayDataBuilder.FromXml<TResponse>(response);
        }
        /// <summary>
        /// 执行带证书的请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> ExcuteWithCertAsync(TRequest data)
        {
            data.Sign = WxPayDataBuilder.MakeSign(data);
            var xml = WxPayDataBuilder.ToXml(data);
            _log.Info("{0}", xml);
            var response = await HttpUtil.CertPostAsyncTLS12(xml, data.Url, data.CertBytes, data.CertPwd);
            _log.Info("{0}", response);
            return WxPayDataBuilder.FromXml<TResponse>(response);
        }

        /// <summary>
        /// 执行带证书的请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> ExcuteWithCertAsyncSSL(TRequest data, string mchID)
        {
            data.Sign = WxPayDataBuilder.MakeSign(data);
            var xml = WxPayDataBuilder.ToXml(data);
            _log.Info("{0}", xml);
            var response = await HttpUtil.CertPostAsyncSSL(xml, mchID, data.Url, data.CertBytes, data.CertPwd);
            _log.Info("{0}", response);
            return WxPayDataBuilder.FromXml<TResponse>(response);
        }



        public static async Task<string> ExcuteWithStringAsync(TRequest data, string url)
        {
            data.Sign = WxPayDataBuilder.MakeSign(data);
            var xml = WxPayDataBuilder.ToXml(data);
            _log.Info("{0}", xml);
            string response;
            try
            {
                response = await HttpUtil.PostAsync(xml, url);
            }
            catch (System.Exception)
            {
                throw new McPayException(Enum.ResponseCode.UnifiedOrderTimeout);
            }
            _log.Info("{0}", response);
            return response;
        }


        /// <summary>
        /// 执行请求，加原始请求以及返回参数
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<WxPayInitalResult<TResponse>> ExcuteWithInitalRequestAsync(TRequest data, string url)
        {

            WxPayInitalResult<TResponse> initalResult = new WxPayInitalResult<TResponse>();
            data.Sign = WxPayDataBuilder.MakeSign(data);
            var xml = WxPayDataBuilder.ToXml(data);
            initalResult.RequestInfo = xml;
            string response;
            try
            {
                response = await HttpUtil.PostAsync(xml, url);

                initalResult.ResponseInfo = response;

                initalResult.RspData = WxPayDataBuilder.FromXml<TResponse>(response);
            }
            catch (System.Exception)
            {
                throw new McPayException(Enum.ResponseCode.UnifiedOrderTimeout);
            }
            return initalResult;
        }
    }
}
