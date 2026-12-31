using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Email.response
{
    /// <summary>
    /// 发送邮件
    /// </summary>
    public class SendEmailModel
    {
        /// <summary>
        /// 状态 1 为成功
        /// </summary>
        [JsonProperty("status")]
        public int Status { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [JsonProperty("errReason")]
        public string ErrReason { get; set; }
    }
}
