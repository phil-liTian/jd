using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Alarm.Request
{
    /// <summary>
    /// 告警触发请求入参
    /// </summary>
    public class AlarmSendRequest
    {
        /// <summary>
        /// 告警配置ID
        /// </summary>
        public string AlarmId { get; set; }

        /// <summary>
        /// 告警内容（注意：京ME暂时仅支持纯文本）
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 告警级别：1-调试 | 2-普通 | 3-警告 | 4-严重
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 告警标题
        /// </summary>
        public string Title { get; set; }
    }
}
