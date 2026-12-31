using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Model
{
    public class OpenUserModel
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// Ticket(5分钟过期)
        /// </summary>
        public string Ticket { get; set; }

    }
}
