using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Mc.Custom.BIAPIClient.Utils
{
    /// <summary>
    /// MD5工具类
    /// </summary>
    public static class MD5Util
    {
        /// <summary>
        /// 获取hash值
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string GetMd5Hash(string input)
        {
            using (var md5Hash = MD5.Create())
            {
                // Convert the input string to a byte array and compute the hash.
                var data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

                // Create a new Stringbuilder to collect the bytes
                // and create a string.
                var sBuilder = new StringBuilder();

                // Loop through each byte of the hashed data 
                // and format each one as a hexadecimal string.
                foreach (var t in data)
                {
                    sBuilder.Append(t.ToString("x2"));
                }

                // Return the hexadecimal string.
                return sBuilder.ToString();
            }
        }

        /// <summary>
        /// 比较两个hash值是否一致
        /// </summary>
        /// <param name="xHash"></param>
        /// <param name="yHash"></param>
        /// <returns></returns>
        public static bool VerifyMd5Hash(string xHash, string yHash)
        {
            // Create a StringComparer an compare the hashes.
            var comparer = StringComparer.OrdinalIgnoreCase;
            return 0 == comparer.Compare(xHash, yHash);
        }
    }
}
