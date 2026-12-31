using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{

    /// <summary>
    /// 开票测试实体
    /// </summary>
    public class PaymentQueryModel
    {
        public string Id { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PaymentTime { get; set; }
    }
}
