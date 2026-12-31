using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Email.request
{
    /// <summary>
    /// 邮件发送请求入参
    /// </summary>
    public class SendEmailRequest
    {
        public SendEmailRequest()
        {
            isHtml = 1;
        }
        public long senderId { get; set; }
        public int isHtml { get; set; }
        public string to { get; set; }
        public string title { get; set; }
        public string content { get; set; }
    }
}
