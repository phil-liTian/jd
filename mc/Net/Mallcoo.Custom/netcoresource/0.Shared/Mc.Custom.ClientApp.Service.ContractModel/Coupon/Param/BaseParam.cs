using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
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
        /// AppID
        /// </summary>
        public string AppID { get; set; }

        public string AppName { get; set; }

        public long DevID { get; set; }

        public string DevName { get; set; }
    }
}
