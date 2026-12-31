using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.MP
{
    public class CheckUserParam
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// OpenUserID
        /// </summary>
        public string OpenUserID { get; set; }
    }
}
