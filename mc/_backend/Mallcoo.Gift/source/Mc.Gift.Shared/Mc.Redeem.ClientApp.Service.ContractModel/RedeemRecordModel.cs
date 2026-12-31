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
    public class RedeemRecordModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 兑换时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public RedeemStatus Status { get; set; }
        /// <summary>
        /// 详情页链接
        /// </summary>
        public string PageUrl { get; set; }
    }
    public class RedeemRecordResponse : ResponseModel<List<RedeemRecordModel>>
    { 
    
    
    }

    public class RedeemRecordRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        [JsonProperty("mid")]
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        [JsonProperty("uid")]
        public long UID { get; set; }
        /// <summary>
        /// openid
        /// </summary>
        [JsonProperty("oid")]
        public string OpenId { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        [JsonProperty("pi")]
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 页容量
        /// </summary>
        [JsonProperty("ps")]
        public int PageSize { get; set; } = 10;
    }
}
