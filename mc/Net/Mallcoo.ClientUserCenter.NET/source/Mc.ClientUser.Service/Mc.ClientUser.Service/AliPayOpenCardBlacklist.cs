using System;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;

namespace Mc.ClientUser.Service
{
    public class AliPayOpenCardBlacklistException : Exception
    {
        public AliPayOpenCardBlacklistException(int interceptCode, string message) : base(message)
        {
            InterceptCode = interceptCode;
        }

        public int InterceptCode { get; }
    }

    public static class AliPayOpenCardBlacklist
    {
        private static RpcHttpClient _client;

        public static void Init(RpcHttpClient client)
        {
            _client = client;
        }

        public static void LogMissingConfig()
        {
            Loger.GetInstance.LogInfo("支付宝3.1开卡黑名单未配置 UserRiskControlService，拦截不会执行");
        }

        public static void InterceptRegister(long mallId, string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return;
            }
            if (_client == null)
            {
                Loger.GetInstance.LogInfo("支付宝3.1开卡黑名单未配置 UserRiskControlService，已跳过拦截。MallID=" + mallId);
                return;
            }
            try
            {
                var res = _client.Post<AliPayOpenCardInterceptRequest, AliPayOpenCardInterceptResponse>("/user/intercept", new AliPayOpenCardInterceptRequest
                {
                    MallID = mallId,
                    Mobile = mobile,
                    SNSType = (int)SNSType.AliPay,
                    UseComponent = false,
                    InterceptPoint = 1
                });
                if (res == null || res.Code != 1 || res.Data == null || res.Data.BizCode != 1 || res.Data.Data == null)
                {
                    return;
                }
                var code = res.Data.Data.InterceptCode;
                if (code == 20 || code == 30 || code == 31)
                {
                    var message = string.IsNullOrWhiteSpace(res.Data.Message) ? "黑名单拦截" : res.Data.Message;
                    throw new AliPayOpenCardBlacklistException(code, message);
                }
            }
            catch (AliPayOpenCardBlacklistException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("支付宝3.1开卡黑名单降级放行：" + ex.Message);
            }
        }
    }

    public class AliPayOpenCardInterceptRequest
    {
        [JsonProperty("mallId")]
        public long MallID { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("snsType")]
        public int SNSType { get; set; }

        [JsonProperty("useComponent")]
        public bool UseComponent { get; set; }

        [JsonProperty("interceptPoint")]
        public int InterceptPoint { get; set; }
    }

    public class AliPayOpenCardInterceptResponse : Mc.ClientUser.Service.ContractModel.ResponseModel<AliPayOpenCardInterceptBizResult>
    {
    }

    public class AliPayOpenCardInterceptBizResult
    {
        [JsonProperty("bizCode")]
        public int BizCode { get; set; }

        [JsonProperty("data")]
        public AliPayOpenCardInterceptData Data { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }
    }

    public class AliPayOpenCardInterceptData
    {
        [JsonProperty("interceptCode")]
        public int InterceptCode { get; set; }
    }
}
