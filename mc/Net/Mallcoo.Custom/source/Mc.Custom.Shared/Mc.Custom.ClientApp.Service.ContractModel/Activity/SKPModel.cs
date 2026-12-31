using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Activity
{
    /// <summary>
    /// 排号查询
    /// </summary>
    public class ArrangingQueryRequest:RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 排队号码
        /// </summary>
        public string NO { get; set; }
    }
}
