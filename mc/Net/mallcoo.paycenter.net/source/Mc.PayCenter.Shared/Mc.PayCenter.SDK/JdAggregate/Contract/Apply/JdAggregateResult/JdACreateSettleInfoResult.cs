using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 设置结算信息结果集
    /// </summary>
    public class JdACreateSettleinfoResult
    {
        [HttpParam("settleNum")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "settleNum")]
        public string SettleNum { get; set; }
    }
}
