using Mc.Mall.Enum;
using Mc.Redeem.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.ClientApp.Service.ContractModel
{
    public class RedeemRequest : RequestModel
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("c")]
        public string Code { get; set; }

        [JsonProperty("_s")]
        public int DataSource { get; set; }

        [JsonProperty("uid")]
        public long UID { get; set; }

        [JsonProperty("oid")]
        public string OpenId { get; set; }
    }

    public class RedeemResponse : ResponseModel<RedeemResponseModel>
    {

    }

    public class RedeemResponseModel 
    {
        /// <summary>
        /// 备注
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string PageUrl { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public RedeemType Type { get; set; }
    }
}
