using Mc.Incentive.Enum.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance
{
    /// <summary>
    /// 发放额外参与机会入参DTO
    /// </summary>
    public class SendChanceRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 发放渠道【必填】
        /// </summary>
        public ChannelType Channel { get; set; }

        /// <summary>
        /// 发放额外参与机会信息【必填】
        /// </summary>
        public SendChanceEntity SendChance { get; set; }
    }
}
