using Newtonsoft.Json;

namespace Mc.ClientUser.API.ContractModel.RiskCenter.Model;

public class RiskQueryData
{
    /// <summary>
    /// 业务事件ID
    /// </summary>
    public string businessId { get; set; }

    /// <summary>
    /// 查询ID（EVT_ 前缀的唯一编码）
    /// </summary>
    public string queryId { get; set; }

    /// <summary>
    /// 风险等级（1-5）
    /// </summary>
    public int? riskLevel { get; set; }
}

public class RiskQueryResponse
{
    [JsonProperty("bizCode")]
    public int BizCode { get; set; }

    [JsonProperty("data")]
    public RiskQueryData Data { get; set; }

    [JsonProperty("msg")]
    public string Message { get; set; }
}
