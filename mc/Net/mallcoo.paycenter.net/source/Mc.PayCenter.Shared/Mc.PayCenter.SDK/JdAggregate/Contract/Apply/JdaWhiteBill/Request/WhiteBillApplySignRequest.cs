using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 请求白条签约参数
    /// </summary>
    public class WhiteBillApplySignRequest
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 代理商编号
        /// </summary>
        [JsonProperty("agentNum")]
        public string AgentNum { get; set; }
        /// <summary>
        /// 签署跳转链接
        /// </summary>
        [JsonProperty("backUrl")]
        public string BackUrl { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        public WhiteBillApplySignRequest(string customerNum, JdaApplyAccount account)
        {
            BackUrl  = GlobalConfigContainerUtil.Instance().JdaMerchantSignBackUrl;
            CustomerNum = customerNum;
            AgentNum = account.AgentNum;
        }
    }
}
