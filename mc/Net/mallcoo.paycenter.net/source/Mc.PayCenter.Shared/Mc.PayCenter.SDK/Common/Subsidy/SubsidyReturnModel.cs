using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    public class SubsidyReturnModel
    {
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 是否成功，0表示成功
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 渠道补差回退订单号
        /// </summary>
        public string SubsidyRefundNo { get; set; }

        /// <summary>
        /// 补差回退结果
        /// </summary>
        public string Result { get; set; }

        /// <summary>
        /// 补差回退时间
        /// </summary>
        public DateTime SuccessTime { get; set; }
    }
}
