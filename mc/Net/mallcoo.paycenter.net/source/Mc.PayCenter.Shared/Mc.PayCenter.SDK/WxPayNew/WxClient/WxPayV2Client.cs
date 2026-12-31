using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.SDK.WxPayNew.WxResult;
using Mc.PayCenter.Util;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.PayCenter.SDK.WxPayNew.WxClient
{
    public class WxPayV2Client
    {
        protected static Log _log = new Log("WxPayV2Client");

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> ExcuteAsync<TRequest, TResponse>(TRequest data, string url) where TRequest : WxRequest.WxPayV2Model where TResponse : WxResult.WxV2Result
        {
            data.sign = WxPayV2DataBuilder.MakeSign(data, data.sign_type);
            var xml = WxPayV2DataBuilder.ToXml(data);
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
            return WxPayV2DataBuilder.FromXml<TResponse>(response);
        }


        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<WxPayV2InitalResult<TResponse>> ExcuteWithInitalRequestAsync<TRequest, TResponse>(TRequest data, string url) where TRequest : WxRequest.WxPayV2Model where TResponse : WxResult.WxV2Result
        {

            WxPayV2InitalResult<TResponse> initalResult = new WxPayV2InitalResult<TResponse>();

            data.sign = WxPayV2DataBuilder.MakeSign(data, data.sign_type);
            var xml = WxPayV2DataBuilder.ToXml(data);
            initalResult.RequestInfo = xml;
            string response;
            try
            {
                response = await HttpUtil.PostAsync(xml, url);

                initalResult.ResponseInfo = response;

                initalResult.RspData = WxPayV2DataBuilder.FromXml<TResponse>(response);
            }
            catch (System.Exception)
            {
                throw new McPayException(Enum.ResponseCode.UnifiedOrderTimeout);
            }
            return initalResult;
        }


        public static async Task<string> ExcuteWithStringAsync<TRequest>(TRequest data, string url) where TRequest : WxRequest.WxPayV2Model
        {
            data.sign = WxPayV2DataBuilder.MakeSign(data, data.sign_type);
            var xml = WxPayV2DataBuilder.ToXml(data);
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
    }
}
