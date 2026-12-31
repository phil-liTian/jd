using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Message
{
    /// <summary>
    /// 团购设置开通提醒
    /// </summary>
    public class ApplyTuanMsgV2Request : RequestModel
    {
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 是否取消提醒
        /// </summary>
        public bool Canceled { get; set; }
    }
}
