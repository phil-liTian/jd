using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    public class DiagRequest : RequestModel
    {
        /// <summary>
        /// 性能诊断标签
        /// </summary>
        public bool _diag { get; set; }
    }
}
