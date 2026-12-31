using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Param
{
    /// <summary>
    /// 业态
    /// </summary>
    public class UpdateCommercialListParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        ///public long MallID { get; set; }

        public List<UpdateCommercialModel> CommercialList;
    }
}
