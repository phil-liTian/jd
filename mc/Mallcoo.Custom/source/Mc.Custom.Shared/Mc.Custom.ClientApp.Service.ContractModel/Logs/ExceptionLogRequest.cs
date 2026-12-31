using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Logs
{
    public class ExceptionLogRequest : RequestModel
    {
        /// <summary>
        /// 业务类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 业务名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string Exception { get; set; }
        /// <summary>
        /// 异常堆栈
        /// </summary>
        public string StackTrace { get; set; }
    }
}
