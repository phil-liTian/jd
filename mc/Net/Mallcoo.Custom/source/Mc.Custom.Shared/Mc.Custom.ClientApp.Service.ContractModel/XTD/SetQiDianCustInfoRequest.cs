using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 更新企点用户信息
    /// </summary>
    public class SetQiDianCustInfoRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 企点客服ID
        /// </summary>
        public string BID { get; set; }
        /// <summary>
        /// 通道用户信息
        /// </summary>
        public string CID { get; set; }
        /// <summary>
        /// 通道来源
        /// </summary>
        public string Channel { get; set; }
    }

}
