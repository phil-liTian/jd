using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecPayClient
    {
        static Log _log = new Log("JdNoSecPayClient");

        public static async Task<TResponse> ExcuteAsync<TResponse>(string data, string requestUrl,string payKey) where TResponse : JdNoSecResultBase, new()
        {
            _log.Info($"京东免密支付请求:{data}");
            var result = new TResponse();
            var response = await HttpUtil.PostAsync(data, requestUrl, "application/x-www-form-urlencoded");
            _log.Info($"京东免密支付响应:{response}");
            var traderesult = JsonConvert.DeserializeObject<JdNoSecTradeResult>(response);
            string algorithm = traderesult.SignType;
            string sign = traderesult.Sign;
            string responseStr = traderesult.Data;
            responseStr = JdNoSecDataBuilder.DecodeBase64(responseStr, "UTF-8");
            bool falg = JdNoSecSignUtil.Verify(sign, algorithm, payKey,traderesult);
            if (!falg)
            {
                throw new Entity.Exceptions.McPayException(Enum.ResponseCode.VerifySignFaild);
            }
            //将响应序列化为响应类型的实体
            return JsonConvert.DeserializeObject<TResponse>(responseStr.ToString());
        }
    }
}
