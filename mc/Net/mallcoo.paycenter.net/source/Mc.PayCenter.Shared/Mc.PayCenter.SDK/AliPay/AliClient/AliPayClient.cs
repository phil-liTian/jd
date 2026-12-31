using System.Threading.Tasks;
using System.Web;
using Mc.PayCenter.SDK.AliPay.AliEncrypt;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.PayCenter.SDK.AliPay.AliClient
{
    /// <summary>
    /// 支付宝支付客户端
    /// </summary>
    /// <typeparam name="TRequest">请求参数实体类型</typeparam>
    /// <typeparam name="TResponse">响应参数实体类型</typeparam>
    public class AliPayClient<TRequest, TResponse> where TRequest : AliData where TResponse : AliResponse, new()
    {
        static Log _log = new Log("AliPayClient");
        /// <summary>
        /// 支付宝接口网关地址，所有接口都是同一个地址，不同接口传不同的"method"参数
        /// </summary>
        const string AliPayUrl = "https://openapi.alipay.com/gateway.do";
        /// <summary>
        /// 沙箱应用测试链接
        /// </summary>
        const string AliTestUrl = "https://openapi.alipaydev.com/gateway.do";

        /// <summary>
        /// 无感测试地址
        /// </summary>
        const string AliNoSecPayUrl = "http://openapi.stable.dl.alipaydev.com/gateway.do";

        /// <summary>
        /// 执行到支付宝的请求
        /// </summary>
        /// <param name="request">请求参数实体</param>
        /// <param name="signType"></param>
        /// <returns></returns>
        public static async Task<TResponse> ExecuteAsync(TRequest request, string signType = "RSA")
        {
            //request.SetSign(AliPayDataBuilder.MakeSign(request));
            //将请求参数实体转为 Form表单提交格式字符串
            var data = AliPayDataBuilder.ToUrlData(request);
            _log.Info($"Ali请求:{data}");
            //调用httpclient发起请求
            var response = await HttpUtil.PostAsync(data, AliPayUrl, "application/x-www-form-urlencoded");
            _log.Info($"Ali响应:{response}");
            var jobj = JObject.Parse(response);
            var result = new TResponse();
            //对请求结果验签
            var signContent = JsonConvert.SerializeObject(jobj[result.ResponseName]);
            var sign = (string)jobj["sign"];
            if (!string.IsNullOrWhiteSpace(sign) && !RSAFromPkcs8.SignCheck(signContent, sign, request.PublicKey, signType))
                throw new AliPayException($"同步请求验签失败，结果:{response}");
            var responseStr = jobj[result.ResponseName];
            if (responseStr==null)
                return result;
            //将响应序列化为响应类型的实体
            return JsonConvert.DeserializeObject<TResponse>(responseStr.ToString());
        }

        
        /// <summary>
        /// 执行到支付宝的请求
        /// </summary>
        /// <param name="request">请求参数实体</param>
        /// <returns></returns>
        public static async Task<TResponse> ExecuteTestAsync(TRequest request, string signType = "RSA")
        {
            //request.SetSign(AliPayDataBuilder.MakeSign(request));
            //将请求参数实体转为 Form表单提交格式字符串
            var data = AliPayDataBuilder.ToUrlData(request);
            //调用httpclient发起请求
            var response = await HttpUtil.PostAsync(data, AliPreUrl, "application/x-www-form-urlencoded");
            var jobj = JObject.Parse(response);
            var result = new TResponse();
            //对请求结果验签
            var signContent = JsonConvert.SerializeObject(jobj[result.ResponseName]);
            var sign = jobj["sign"].ToString();
            if (!RSAFromPkcs8.SignCheck(signContent, sign, request.PublicKey, signType))
                throw new AliPayException($"同步请求验签失败，结果:{response}");
            //将响应序列化为响应类型的实体
            return JsonConvert.DeserializeObject<TResponse>(jobj[result.ResponseName].ToString());
        }

        const string AliPreUrl = "https://openapi.alipay-p.com/gateway.do";
    }
}
