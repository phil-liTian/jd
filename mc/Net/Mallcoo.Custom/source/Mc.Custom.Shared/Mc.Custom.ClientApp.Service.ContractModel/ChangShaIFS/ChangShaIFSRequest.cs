using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ChangShaIFS
{
    public class ChangShaIFSRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 需要获取配置的key
        /// </summary>
        public string configKey { get; set; }
    }
}
