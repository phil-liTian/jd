using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business.Text
{
    /// <summary>
    /// Text Util
    /// </summary>
    public class TextUtil
    {
        static SHA1 sha1 = SHA1.Create();

        /// <summary>
        /// 计算文件内容的hash值
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string HashText(string text)
        {
            var bytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(text));
            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }
}
