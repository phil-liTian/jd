using Mc.PayCenter.Entity;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合增开签约相关请求参数
    /// </summary>
    public class JdaApplyAddtionalProductSignData : JdaBaseRequestModel
    {
        /// <summary>
        /// 签署跳转链接
        /// </summary>
        [JsonProperty("backUrl")]
        public string BackUrl { get; set; }

        public JdaApplyAddtionalProductSignData(JdaShopApplyMentsInfo info, Entity.Apply.JdaApplyAccount account)
        {
            BackUrl = Util.GlobalConfigContainerUtil.Instance().JdaMerchantSignBackUrl;
            CustomerNum = info.CustomerNum;
            AgentNum = account.AgentNum;
        }
    }
}
