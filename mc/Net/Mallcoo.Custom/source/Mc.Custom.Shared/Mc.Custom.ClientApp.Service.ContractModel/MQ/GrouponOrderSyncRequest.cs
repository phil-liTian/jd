using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 团购订单请求
    /// </summary>
    public class GrouponOrderSyncRequest : MQ.MQBaseRequest<GrouponOrderSyncModel>, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{this.Data?.MallID},UserId:{this.Data.UserId},MallType:{this.MallType}";
        }
    }

    /// <summary>
    /// 团购订单MQ消息体模板
    /// </summary>
    public class GrouponOrderSyncModel : IMQMessageModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TuanType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PayTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int BuyCount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TotalPrice { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PayCash { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ScorePrice { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string UsedScore { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetMallID()
        {
            return MallID;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetUID()
        {
            return UserId;
        }
    }
}
