using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    public class SharingOrderStatus
    {
        /// <summary>
        /// 
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 分账单状态
        /// </summary>
        public SharingStatus SharingStatus { get; set; }

        /// <summary>
        /// 关单原因
        /// </summary>
        public string CloseReason { get; set; }

    }
}
