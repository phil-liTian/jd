using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.User
{
    public class GetUserByOpenUserIDModel
    {
        /// <summary>
        /// 平安付refreshtoken
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 猫酷用户的openuid
        /// </summary>
        public string Mid { get; set; }
    }
}
