using Mc.PayCenter.Util.Encrypt;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 微信Rsa加解密工具
    /// </summary>
    public class WxRsaEncryptUtil
    {

        /// <summary>
        /// RSA
        /// </summary>
        /// <param name="content"></param>
        /// <param name="x509"></param>
        /// <returns></returns>
        public static string RSAEncrypt(string content, X509Certificate2 x509)
        {
            var rsa = x509.GetRSAPublicKey();
            {
                var buff = rsa.Encrypt(Encoding.UTF8.GetBytes(content), RSAEncryptionPadding.OaepSHA1);
                return Convert.ToBase64String(buff);
            }

        }
        /// <summary>
        /// RSA加密
        /// </summary>
        /// <param name="content"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static string RSAEncrypt(string content, byte[] publicKey)
        {
            var x509 = X509Certificate2Store.GetX509Certificate2(publicKey);
            {
                var rsa = x509.GetRSAPublicKey();
                {
                    var buff = rsa.Encrypt(Encoding.UTF8.GetBytes(content), RSAEncryptionPadding.OaepSHA1);
                    return Convert.ToBase64String(buff);
                }
            }
        }

        /// <summary>
        /// RSA解密
        /// </summary>
        /// <param name="content"></param>
        /// <param name="x509"></param>
        /// <returns></returns>
        public static string RSADecryptByte(byte[] CiphertextData, X509Certificate2 x509)
        {
            var rsa = x509.GetRSAPrivateKey();
            {
                var buff = rsa.Decrypt(CiphertextData, RSAEncryptionPadding.OaepSHA1);
                return Encoding.UTF8.GetString(buff);
            }
        }

        /// <summary>
        /// RSA256验签
        /// </summary>
        /// <param name="content"></param>
        /// <param name="x509"></param>
        /// <returns></returns>
        public static bool RSA256VerifySign(string signedString, byte[] certificate, string certPwd, string signSourceString)
        {
            var x509 = X509Certificate2Store.GetX509Certificate2(certificate);
            {
                var rsa = x509.GetRSAPublicKey();
                {
                    var isVerify = rsa.VerifyData(Encoding.UTF8.GetBytes(signSourceString), Convert.FromBase64String(signedString), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    return isVerify;
                }
            }
        }

        /// <summary>
        /// 根据类型进行RSA加密
        /// </summary>
        /// <param name="content"></param>
        /// <param name="publicKey"></param>
        /// <param name="publicPemKey"></param>
        /// <param name="isPemPattern"></param>
        /// <returns></returns>
        public static string RSAEncryptByType(string content, byte[] publicKey,string publicPemKey,bool isPemPattern=false)
        {

            if (!isPemPattern)
            {
                var x509 = X509Certificate2Store.GetX509Certificate2(publicKey);
                {
                    var rsa = x509.GetRSAPublicKey();
                    {
                        var buff = rsa.Encrypt(Encoding.UTF8.GetBytes(content), RSAEncryptionPadding.OaepSHA1);
                        return Convert.ToBase64String(buff);
                    }
                }
            }
            else
            {
                return RSAPayPubEncrypt(content,publicPemKey);
            }
        }




        /// <summary>
        /// 使用 RSA 公钥加密数据（OAEPWithSHA-1AndMGF1Padding）
        /// </summary>
        /// <param name="message">待加密的字符串</param>
        /// <param name="publicKey">公钥字符串（PEM 格式）</param>
        /// <returns>Base64 编码的密文</returns>
        public static string RSAPayPubEncrypt(string content, string publicKey)
        {
            string type = "PUBLIC KEY";
            string header = String.Format("-----BEGIN {0}-----", type);
            string footer = String.Format("-----END {0}-----", type);

            string sPublicKeyPEM = header + Environment.NewLine + publicKey + Environment.NewLine + footer;
            try
            {
                using (RSA rsa = RSA.Create())
                {
                    rsa.ImportFromPem(sPublicKeyPEM.ToCharArray());
                    byte[] data = Encoding.UTF8.GetBytes(content);
                    byte[] cipherData = rsa.Encrypt(data, RSAEncryptionPadding.OaepSHA1);
                    string result = Convert.ToBase64String(cipherData);
                    return result;
                }
            }
            catch (CryptographicException e)
            {
                throw new ArgumentException("加密失败，可能是公钥格式错误或数据过长", e);
            }
        }


        /// <summary>
        /// RSA256支付公钥验签
        /// </summary>
        /// <param name="content"></param>
        /// <param name="x509"></param>
        /// <returns></returns>
        public static bool RSA256PayPubVerifySign(string signedString, string publicKey, string certPwd, string signSourceString)
        {
            // 去掉PEM格式的头部和尾部
            string publicKeyContent = publicKey.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("-----END PUBLIC KEY-----", "").Replace("\n", "").Replace("\r", "").Trim();
            byte[] publicKeyBytes = Convert.FromBase64String(publicKeyContent);
            using (RSA rsa = RSA.Create())
            {
                // 导入公钥
                //rsa.ImportFromPem(publicKeyPem.ToCharArray());
                //试一下哪种有作用
                rsa.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);
                // 对待验证的数据进行哈希
                byte[] dataBytes = Encoding.UTF8.GetBytes(signSourceString);
                SHA256 sha256 = SHA256.Create();
               // 将签名从 Base64 字符串转换回字节数组
                byte[] signatureBytes = Convert.FromBase64String(signedString);
                // 使用 VerifyData 方法进行签名验证
                bool isValid = rsa.VerifyData(dataBytes, signatureBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return isValid;
            }
        }
    }
}
