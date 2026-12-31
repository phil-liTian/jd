using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.API.ContractModel.Message
{
    /// <summary>
    /// 预约提醒请求模型
    /// </summary>
    public class ApplyTuanMsgRequest : RequestModel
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
