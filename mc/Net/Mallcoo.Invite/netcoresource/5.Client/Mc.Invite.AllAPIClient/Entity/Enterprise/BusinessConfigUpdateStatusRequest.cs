using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Invite.AllAPIClient.Entity
{
    public class BusinessConfigUpdateStatusRequest : RequestModel
    {
        /// <summary>
        /// 状态 0-初始化 1-激活 2-未激活
        /// </summary>
        public int status { get; set; }
        /// <summary>
        /// 记录更新者id
        /// </summary>
        public long updatorId { get; set; }


        public string updator { get; set; }

        /// <summary>
        /// 商品id
        /// </summary>
        public long businessConfigId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> channelIdList { get; set; }
    }
}
