using System;
using System.Collections.Generic;
using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.SDK;

namespace Mallcoo.Aliyun.OnsMq.Core.Extend
{
    public static class MessageExtend
    {
        /// <summary>
        /// Message 在excuter中 得不到 messageId
        /// 据观察 MessageId 存在于toUserString的方法中
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string Get_UNIQ_Id(this Message message)
        {
            return message.getUserProperties(MessageConst.PROPERTY_UNIQ_CLIENT_MESSAGE_ID_KEYIDX);
//            var str = message.toUserString().Trim();
//            var startIndex = str.IndexOf("[", StringComparison.Ordinal);
//            var endIndex = str.LastIndexOf("]", StringComparison.Ordinal);
//            var substring = str.Substring(startIndex + 1, endIndex - startIndex);
//            var arrs = substring.Split(',').ToList();
//            var dic = new Dictionary<string, string>();
//            arrs.ForEach(i =>
//            {
//                var ls = i.Split(':');
//                if (ls.Length == 2)
//                {
//                    dic.Add(ls[0].Trim(), ls[1].Trim());
//                }
//            });
//            return dic.ContainsKey("UNIQ_KEY") ? dic["UNIQ_KEY"] : null;
        }
    }
}