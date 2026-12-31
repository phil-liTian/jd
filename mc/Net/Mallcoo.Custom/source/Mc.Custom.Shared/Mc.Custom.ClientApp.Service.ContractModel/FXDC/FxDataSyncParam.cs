using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.FXDC
{
    /// <summary>
    /// 
    /// </summary>
    public class FxDataSyncParam
    {
        /// <summary>
        /// 
        /// </summary>
        public string AppKey { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Sercet { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IndustryCode { get; set; }
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool IsEnable { get; set; }
    }
}
