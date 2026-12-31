using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// 分账回退结果
    /// </summary>
    public class SharingReturnResult
    {
        /// <summary>
        /// 结果状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        /// 分账回退结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 渠道分账回退单号
        /// </summary>
        public string ChannelShareReturnId { get; set; }
        /// <summary>
        /// 分账完成时间
        /// </summary>
        public DateTime FinishTime { get; set; }
    }
}
