using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{

    /// <summary>
    /// 商圈会员待积分状态查询结果
    /// </summary>
    public class WxbcPointCommitStatusResult : WxBusinessCircleBaseResult
    {
        /// <summary>
        /// 用户openid
        /// </summary>
        [JsonProperty("points_commit_status")]
        public string points_commit_status { get; set; }
    }
}
