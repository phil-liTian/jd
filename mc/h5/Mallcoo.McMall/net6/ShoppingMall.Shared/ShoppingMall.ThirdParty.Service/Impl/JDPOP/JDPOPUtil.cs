using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP
{
    public static class JDPOPUtil
    {
        /// <summary>
        /// 海库颁发AppKey
        /// </summary>
        public static string AppKey = "ecmhkjdmaoku";

        /// <summary>
        /// 海库颁发AppSecret
        /// </summary>
        public static string AppSecret = "1XRk42vgdLfqB7tu";


        /// <summary>
        /// 获取验签数据
        /// </summary>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public static  string GetSign(string timestamp)
        {
            string signStr = $"{AppKey}{AppSecret}{timestamp}";
            MD5 mD5 = MD5.Create();
            return EncryptMD5(signStr);
        }

        ///<summary>
        /// 给一个字符串进行MD5加密
        ///</summary>
        ///<param name="strText">待加密字符串</param>
        ///<returns>加密后的字符串</returns>
        private static string EncryptMD5(string strText)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(strText));
            return string.Join("", hashBytes.Select(i => i.ToString("x2")));
        }


        /// <summary>
        /// SHA51 加密
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string ComputeSHA512Hash(string input)
        {
            using (SHA512Managed sha512 = new SHA512Managed())
            {
                byte[] data = sha512.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in data)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
