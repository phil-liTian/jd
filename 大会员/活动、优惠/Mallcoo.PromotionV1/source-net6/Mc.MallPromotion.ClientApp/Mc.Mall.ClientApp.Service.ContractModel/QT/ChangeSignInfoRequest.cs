using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 修改报名信息
    /// </summary>
    public class ChangeSignInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 身份信息
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDCard { get; set; }
        /// <summary>
        /// 可修改次数【默认1次】
        /// </summary>
        public int Quantity { get; set; } = 1;
    }
}
