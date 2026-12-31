using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MPUser
{
    /// <summary>
    /// 通过商场查询用户入参
    /// </summary>
    public class GetMpUserByMIDParam : BasePageParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
