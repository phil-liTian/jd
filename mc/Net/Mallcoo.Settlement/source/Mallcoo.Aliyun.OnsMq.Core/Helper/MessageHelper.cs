using System.Text;
using Mallcoo.Aliyun.OnsMq.Core.SDK;

namespace Mallcoo.Aliyun.OnsMq.Core.Helper
{
    public static class MessageHelper
    {
        /// <summary>
        /// Message扩展类
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static Message ConvertToUtf8(this Message message)
        {
            string messageBody = message.getMsgBody();
            byte[] bytes = Encoding.UTF8.GetBytes(messageBody);
            message.setBody(bytes, bytes.Length);
            return message;
        }
    }
}