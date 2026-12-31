using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP
{
    /// <summary>
    /// 开关配置
    /// </summary>
    public class SwitchConfigRequest : RequestModel
    {
        /// <summary>
        /// 开关名（用来区分不同的开关）
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 开关状态
        /// </summary>
        public string SwitchState { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
    }
}
