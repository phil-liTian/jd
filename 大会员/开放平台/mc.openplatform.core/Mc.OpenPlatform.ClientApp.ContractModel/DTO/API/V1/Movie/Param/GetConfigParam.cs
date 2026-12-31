using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Param
{
    /// <summary>
    /// 
    /// </summary>
    public class GetConfigParam : BaseParam
    {
        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public long McShopID { get; set; }

    }
}
