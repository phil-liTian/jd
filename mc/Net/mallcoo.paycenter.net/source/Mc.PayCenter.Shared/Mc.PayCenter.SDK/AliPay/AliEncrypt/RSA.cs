using System.Security.Cryptography;
using System.Text;

namespace Mc.PayCenter.SDK.AliPay.AliEncrypt
{
    /// <summary>
    /// 类名：RSAFromPkcs8
    /// 功能：RSA解密、签名、验签
    /// 详细：该类对Java生成的密钥进行解密和签名以及验签专用类，不需要修改
    /// 版本：2.0
    /// 修改日期：2011-05-10
    /// 说明：
    /// 以下代码只是为了方便商户测试而提供的样例代码，商户可以根据自己网站的需要，按照技术文档编写,并非一定要使用该代码。
    /// 该代码仅供学习和研究支付宝接口使用，只是提供一个参考。
    /// </summary>
    public sealed class RSAFromPkcs8
    {
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="content"></param>
        /// <param name="sign"></param>
        /// <param name="publicKey"></param>
        /// <param name="signType"></param>
        /// <param name="charset"></param>
        /// <returns></returns>
        public static bool SignCheck(string content,string sign,string publicKey,string signType,string charset="utf-8")
        {
            try
            {
                RSA rsaPub = RSA.Create();
                rsaPub.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);

                if ("RSA2".Equals(signType))
                {
                    bool bVerifyResultOriginal = rsaPub.VerifyData(Encoding.GetEncoding(charset).GetBytes(content),Convert.FromBase64String(sign), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    return bVerifyResultOriginal;
                }
                else
                {
                    bool bVerifyResultOriginal = rsaPub.VerifyData(Encoding.GetEncoding(charset).GetBytes(content), Convert.FromBase64String(sign), HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
                    return bVerifyResultOriginal;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool SignCheck(IDictionary<string,string> parameters,  string sign, string publicKey, string signType,
            string charset = "utf-8")
        {
            var content = GetSignContent(parameters);
            return SignCheck(content, sign, publicKey, signType, charset);
        }

        public static string GetSignContent(IDictionary<string, string> parameters)
        {
            // 第一步：把字典按Key的字母顺序排序
            IDictionary<string, string> sortedParams = new SortedDictionary<string, string>(parameters);
            IEnumerator<KeyValuePair<string, string>> dem = sortedParams.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder query = new StringBuilder("");
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value;
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    query.Append(key).Append("=").Append(value).Append("&");
                }
            }
            string content = query.ToString().Substring(0, query.Length - 1);

            return content;
        }

        public static string RsaSign(IDictionary<string, string> parameters, string privateKey, string charset = "utf-8")
        {
            var content = GetSignContent(parameters);
            return sign(content, privateKey, charset);
        }

        public static bool RsaCheck(IDictionary<string, string> parameters, string sign, string publickey,
            string charset = "utf-8")
        {
            var content = GetSignContent(parameters);
            return verify(content, sign, publickey, charset);
        }

        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="content">需要签名的内容</param>
        /// <param name="privateKey">私钥</param>
        /// <param name="input_charset">编码格式</param>
        /// <returns></returns>
        public static string sign(string content, string privateKey, string input_charset)
        {
            Encoding code = Encoding.GetEncoding(input_charset);
            byte[] Data = code.GetBytes(content);
            RSA rsaPri = RSA.Create();
            rsaPri.ImportPkcs8PrivateKey(Convert.FromBase64String(privateKey), out _);
            byte[] signData = rsaPri.SignData(Data, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
            return Convert.ToBase64String(signData);


        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="content">需要验证的内容</param>
        /// <param name="signedString">签名结果</param>
        /// <param name="publicKey">公钥</param>
        /// <param name="input_charset">编码格式</param>
        /// <returns></returns>
        public static bool verify(string content, string signedString, string publicKey, string input_charset)
        {
            bool result = false;

            Encoding code = Encoding.GetEncoding(input_charset);
            byte[] Data = code.GetBytes(content);
            byte[] data = Convert.FromBase64String(signedString);
            RSA rsaPub = RSA.Create();
            rsaPub.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);
            result = rsaPub.VerifyData(Data, data, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
            return result;
        }

        /// <summary>
        /// 用RSA解密
        /// </summary>
        /// <param name="resData">待解密字符串</param>
        /// <param name="privateKey">私钥</param>
        /// <param name="input_charset">编码格式</param>
        /// <returns>解密结果</returns>
        public static string decryptData(string resData, string privateKey, string input_charset)
        {
            byte[] DataToDecrypt = Convert.FromBase64String(resData);
            List<byte> result = new List<byte>();

            for (int j = 0; j < DataToDecrypt.Length / 128; j++)
            {
                byte[] buf = new byte[128];
                for (int i = 0; i < 128; i++)
                {
                    buf[i] = DataToDecrypt[i + 128 * j];
                }
                result.AddRange(decrypt(buf, privateKey, input_charset));
            }
            byte[] source = result.ToArray();
            char[] asciiChars = new char[Encoding.GetEncoding(input_charset).GetCharCount(source, 0, source.Length)];
            Encoding.GetEncoding(input_charset).GetChars(source, 0, source.Length, asciiChars, 0);
            return new string(asciiChars);
        }

        private static byte[] decrypt(byte[] data, string privateKey, string input_charset)
        {
            RSA rsaPri = RSA.Create();
            rsaPri.ImportPkcs8PrivateKey(Convert.FromBase64String(privateKey), out _);
            return rsaPri.Decrypt(data, RSAEncryptionPadding.OaepSHA1);
        }
    }
}
