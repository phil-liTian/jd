using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 
    /// </summary>
    public class GiftGroupRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 分组ID
        /// </summary>
        public string GroupID { get; set; }
    }
}
