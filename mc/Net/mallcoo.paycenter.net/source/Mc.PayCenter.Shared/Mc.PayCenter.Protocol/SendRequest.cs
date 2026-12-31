using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 发送告警通知接口入参
    /// </summary>
    public class SendRequest
    {
        /// <summary>
        /// 告警配置ID
        /// </summary>
        public string alarmId { get; set; }

        /// <summary>
        /// 告警级别：1-调试 | 2-普通 | 3-警告 | 4-严重
        /// </summary>
        public int level { get; set; }

        /// <summary>
        /// 告警标题
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 告警内容（注意：京ME暂时仅支持纯文本）
        /// </summary>
        public string body { get; set; }

        /// <summary>
        /// 附加告警渠道外指定邮箱
        /// </summary>
        public List<string> emails { get; set; }

        /// <summary>
        /// 京ME个人ERP账号 (2023-10-09版本上线)
        /// </summary>
        public List<string> erps { get; set; }
    }
}
