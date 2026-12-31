using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XHJ
{
    /// <summary>
    /// crmext的返回值
    /// </summary>
    public class MemberAuditResModel
    {
        /// <summary>
        /// code
        /// </summary>
        public int bizCode { get; set; }
        /// <summary>
        /// data
        /// </summary>
        public bool data { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string msg { get; set; }
    }
}
