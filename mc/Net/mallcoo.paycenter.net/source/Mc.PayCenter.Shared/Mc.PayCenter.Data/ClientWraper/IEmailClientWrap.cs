using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    public interface IEmailClientWrap
    {
        /// <summary>
        /// 异步发送邮件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ClientWrapResponse> SendEmailAsync(string receiverMail, string title, string content, int senderId, bool isHtml = true);
    }
}
