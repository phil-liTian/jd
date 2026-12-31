using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class ConfigKeyRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 定制配置Key
        /// </summary>
        public string ConfigKey { get; set; } = "XCWY_CustomRights";
    }
}
