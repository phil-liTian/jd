using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [通过Ticket获取OpenUserID和用户信息接口]参数
    /// </summary>
    public class GetOpenUserIDParam : BaseParam
    {
        /// <summary>
        /// Ticket
        /// </summary>
        public string Ticket { get; set; }
    }
}
