using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 修改结算信息结果集
    /// </summary>
    public class JdAModifySettleInfoResult
    {
        [HttpParam("settleNum")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "settleNum")]
        public string SettleNum { get; set; }
    }
}
