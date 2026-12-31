using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.SYGJ
{
    /// <summary>
    /// 领取请求报文
    /// </summary>
    public class ReceiveRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 活动唯一编号
        /// </summary>
        public string Code { get; set; }
    }
}
