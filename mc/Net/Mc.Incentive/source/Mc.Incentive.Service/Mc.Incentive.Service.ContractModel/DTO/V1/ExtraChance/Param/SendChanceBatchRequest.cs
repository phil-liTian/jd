using Mc.Incentive.Enum.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance
{
    /// <summary>
    /// 批量新增用户额外参与机会接口入参DTO
    /// </summary>
    public class SendChanceBatchRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 发放渠道【必填】
        /// </summary>
        public ChannelType Channel { get; set; }

        /// <summary>
        /// 发放额外参与机会信息集合【必填】
        /// </summary>
        public List<SendChanceEntity> SendChanceList { get; set; }
    }
}
