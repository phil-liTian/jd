using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Business
{
    /// <summary>
    /// 加密帮助类
    /// </summary>
    public class SecretUtil
    {
        /// <summary>
        /// 获取MD5加密字符串（去掉分隔符）
        /// </summary>
        /// <param name="value">需要转换成MD5的值</param>
        /// <returns></returns>
        public static string GetMD5(string value)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            return BitConverter.ToString(md5.ComputeHash(UTF8Encoding.Default.GetBytes(value))).Replace("-", "");
        }
    }
}
