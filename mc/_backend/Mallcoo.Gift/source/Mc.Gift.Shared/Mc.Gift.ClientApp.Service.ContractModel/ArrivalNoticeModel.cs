using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 到货提醒request
    /// </summary>
    public class ArrivalNoticeRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [JsonProperty("mid")]
        public long MallID { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        [JsonProperty("gid")]
        public long GID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [JsonProperty("m")]
        public long UID { get; set; }

        /// <summary>
        /// 设置到货提醒  1：是  0：否
        /// </summary>
        [JsonProperty("ia")]
        public bool IsArrival { get; set; }

        /// <summary>
        /// 订阅授权的Id
        /// </summary>
        public string AuthApplyId { get; set; }
    }
}
