using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Util
{
    public class CryptoUtil
    {
        /// <summary>
        /// HMAC SHA256
        /// </summary>
        /// <param name="data"></param>
        /// <param name="encoding">默认使用UTF-8</param>
        /// <returns></returns>
        public static string HMAC_SHA256(string key, string data, Encoding encoding = null)
        {
            return CommonCrypto(new HMACSHA256(Encoding.UTF8.GetBytes(key)), data, encoding);
        }

        private static string CommonCrypto(HashAlgorithm hashAlgorithm, string data, Encoding encoding = null)
        {
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            byte[] dataBytes = encoding.GetBytes(data);
            var hashData = hashAlgorithm.ComputeHash(dataBytes);
            return BytesToHashString(hashData);
        }

        private static string BytesToHashString(byte[] bytes)
        {
            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }
}
