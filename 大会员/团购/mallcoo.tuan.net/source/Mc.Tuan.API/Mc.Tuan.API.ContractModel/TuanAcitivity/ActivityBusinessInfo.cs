using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 活动业务信息
    /// </summary>
    public class ActivityBusinessInfo
    {
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string BusinessOrderId { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusinessType { get; set; }
        /// <summary>
        /// 次数
        /// </summary>
        public int Count { get; set; }
    }
}
