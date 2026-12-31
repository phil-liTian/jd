using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Code
{
    public static class EncryptHelper
    {
        /// <summary>
        /// SHA256处理字符串
        /// </summary>
        /// <param name="param"></param>
        /// <param name="encoding">编码器</param>
        /// <param name="isLower">是否返回小写</param>
        /// <returns></returns>
        public static string SHA256String(string param, Encoding encoding, bool isLower = true)
        {
            byte[] bytes = encoding.GetBytes(param);
            byte[] hashBytes = SHA256.Create().ComputeHash(bytes);
            string hashString = BitConverter.ToString(hashBytes).Replace("-", "");
            if (true == isLower)
            {
                return hashString.ToLower();
            }
            return hashString;
        }
        /// <summary>
        /// SHA256处理字符串(UTF-8)
        /// </summary>
        /// <param name="param"></param>
        /// <param name="isLower">是否返回小写</param>
        /// <returns></returns>
        public static string SHA256String(string param, bool isLower = false)
        {
            return SHA256String(param, Encoding.UTF8, isLower);
        }
    }
}
