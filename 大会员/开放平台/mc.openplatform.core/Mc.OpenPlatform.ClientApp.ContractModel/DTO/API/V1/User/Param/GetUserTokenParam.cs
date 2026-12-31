using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [获取Token和用户信息接口]入参
    /// </summary>
    public class GetUserTokenParam : BaseParam
    {
        /// <summary>
        /// Ticket
        /// </summary>
        public string Ticket { get; set; }
    }
}
