using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 
    /// </summary>
    public class WxMchIdRequest: RequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
    }
}
