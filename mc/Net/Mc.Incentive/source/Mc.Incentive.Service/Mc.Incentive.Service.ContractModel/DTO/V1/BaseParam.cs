using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1
{
    /// <summary>
    /// 基础参数
    /// </summary>
    public class BaseParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 验证参数
        /// </summary>
        /// <returns></returns>
        public virtual bool IsValid() => MallID > 0;
    }
}
