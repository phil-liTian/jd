using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Message
{
    /// <summary>
    /// 预约消息提醒
    /// </summary>
    public class ApplyTuanMsgV2Response
    {
        /// <summary>
        /// 操作结果
        /// </summary>
        public bool ApplyResult { get; set; }
        /// <summary>
        /// 展示内容
        /// </summary>
        public string ShowMessage { get; set; } 
        /// <summary>
        /// 提前多长时间提醒，分钟
        /// </summary>
        public int RemindMinutes { get; set; }
        /// <summary>
        /// 展示内容【无标签】
        /// </summary>
        public string ShowLabelMessage { get; set; }
    }
}
