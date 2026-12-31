using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Param
{
    /// <summary>
    /// 
    /// </summary>
    public class GetAppListParam:BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

    }
}
