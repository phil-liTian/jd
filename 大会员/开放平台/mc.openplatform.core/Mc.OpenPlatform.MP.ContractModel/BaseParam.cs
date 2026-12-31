using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel
{
    /// <summary>
    /// 基础参数
    /// </summary>
    public class BaseParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatingID { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string OperatingName { get; set; }
    }
}
