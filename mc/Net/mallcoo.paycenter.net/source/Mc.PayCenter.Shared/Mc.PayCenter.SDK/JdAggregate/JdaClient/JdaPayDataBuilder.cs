using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.JdAggregate.JdaRequest;
using System.Security.Cryptography;
using System.Text;

namespace Mc.PayCenter.SDK.JdAggregate.JdaClient
{
    public class JdaPayDataBuilder
    {
        /// <summary>
        /// 通过实体获取请求头
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public static SortedDictionary<string, string> GetHeaders<TRequest>(TRequest request) where TRequest : JddOpenBaseRequest
        {
            SortedDictionary<string, string> dict = new SortedDictionary<string, string>();
            dict.Add("jrgw-request-time", request.header_jrgw_request_time);
            dict.Add("jrgw-enterprise-user-id", request.header_jrgw_enterprise_user_id);
            dict.Add("jrgw-user-id-type", request.header_jrgw_userid_type);
            //dict.Add("jrgw-env-key", request.header_jrgw_env_key);

            dict.Add("gw-encrypt-type", request.header_gw_encrypt_type);
            dict.Add("gw-sign-type", request.header_gw_sign_type);
            dict.Add("gw-sign", request.header_gw_sign);
            return dict;
        }

        /// <summary>
        /// 进行签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static string EncryptDESTriple<T>(JddOpenBaseRequest<T> request, JdaPayAccount account) where T : class
        {
            return string.Empty;
        }

     

        /// <summary> 
        /// MD5 加密字符串 
        /// </summary> 
        /// <param name="rawPass">源字符串</param> 
        /// <returns>加密后字符串</returns> 
        private static string MD5Encoding(string rawPass)
        {
            // 创建MD5类的默认实例：MD5CryptoServiceProvider 
            MD5 md5 = MD5.Create();
            byte[] bs = Encoding.UTF8.GetBytes(rawPass);
            byte[] hs = md5.ComputeHash(bs);
            StringBuilder stb = new StringBuilder();
            foreach (byte b in hs)
            {
                // 以十六进制格式格式化 
                stb.Append(b.ToString("x2"));
            }
            return stb.ToString();
        }

        /// <summary> 
        /// MD5盐值加密 
        /// </summary> 
        /// <param name="rawPass">源字符串</param> 
        /// <param name="salt">盐值</param> 
        /// <returns>加密后字符串</returns> 
        public static string MD5Encoding(string rawPass, object salt)
        {
            if (salt == null) return rawPass;
            return MD5Encoding(rawPass + "{" + salt.ToString() + "}");
        }
    }
}
