using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    public static class YunShanFuSecurity
    {
        static ConcurrentDictionary<string, YunShanFuCert> CertCache = new ConcurrentDictionary<string, YunShanFuCert>();

        //5.1.0验签证书，key是应答的证书的base64
        private static ConcurrentDictionary<string, X509Certificate> validateCerts = new ConcurrentDictionary<string, X509Certificate>();

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="sign"></param>
        /// <param name="signString"></param>
        /// <param name="publicKey"></param>
        /// <param name="encodingStr"></param>
        /// <returns></returns>
        public static bool ValidateSign(string sign, string signString, string publicKey, string encodingStr = "UTF-8")
        {
            var encoding = Encoding.GetEncoding(encodingStr);
            byte[] signByte = Convert.FromBase64String(sign);
            byte[] signDigest = Sha256(signString, encoding);
            string stringSignDigest = BitConverter.ToString(signDigest).Replace("-", "").ToLower();
            X509Certificate x509Cert = VerifyAndGetPubKey(publicKey);
            if (x509Cert == null)
            {
                return false;
            }
            return ValidateSha256WithRsa(x509Cert.GetPublicKey(), signByte, encoding.GetBytes(stringSignDigest));
        }

        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="stringData"></param>
        /// <param name="key"></param>
        /// <param name="encodingStr"></param>
        /// <returns></returns>
        public static string MakeSign(string stringData, AsymmetricKeyParameter key, string encodingStr = "UTF-8")
        {
            var encoding = Encoding.GetEncoding(encodingStr);
            byte[] signDigest = Sha256(stringData, encoding);

            string stringSignDigest = BitConverter.ToString(signDigest).Replace("-", "").ToLower();

            byte[] byteSign = SignSha256WithRsa(key, encoding.GetBytes(stringSignDigest));

            return Convert.ToBase64String(byteSign);
        }
        /// <summary>
        /// sha256加密
        /// </summary>
        /// <param name="dataStr"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        static byte[] Sha256(string dataStr, Encoding encoding)
        {
            try
            {
                byte[] data = encoding.GetBytes(dataStr);
                IDigest digest = DigestUtilities.GetDigest("SHA256");
                digest.BlockUpdate(data, 0, data.Length);
                byte[] result = DigestUtilities.DoFinal(digest);
                return result;
            }
            catch (Exception e)
            {
                return null;
            }
        }
        /// <summary>
        /// sha256WithRsa签名
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        static byte[] SignSha256WithRsa(AsymmetricKeyParameter key, byte[] data)
        {
            ISigner normalSig = SignerUtilities.GetSigner("SHA256WithRSA");
            normalSig.Init(true, key);
            normalSig.BlockUpdate(data, 0, data.Length);
            byte[] normalResult = normalSig.GenerateSignature();
            return normalResult;
        }
        /// <summary>
        /// 获得公钥
        /// </summary>
        /// <param name="signPubKeyCert"></param>
        /// <returns></returns>
        static X509Certificate VerifyAndGetPubKey(string signPubKeyCert)
        {
            if (!validateCerts.ContainsKey(signPubKeyCert))
            {
                X509Certificate x509Cert = GetPubKeyCert(signPubKeyCert);
                if (x509Cert == null)
                {
                    return null;
                }
                validateCerts.TryAdd(signPubKeyCert, x509Cert);
            }
            return validateCerts[signPubKeyCert];
        }
        /// <summary>
        /// 获取公钥证书
        /// </summary>
        /// <param name="pubKeyCert"></param>
        /// <returns></returns>
        static X509Certificate GetPubKeyCert(string pubKeyCert)
        {
            try
            {
                pubKeyCert = pubKeyCert.Replace("-----END CERTIFICATE-----", "").Replace("-----BEGIN CERTIFICATE-----", "");
                byte[] x509CertBytes = Convert.FromBase64String(pubKeyCert);
                X509CertificateParser cf = new X509CertificateParser();
                X509Certificate x509Cert = cf.ReadCertificate(x509CertBytes);
                return x509Cert;
            }
            catch (Exception)
            {
                return null;
            }
        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="base64DecodingSignStr"></param>
        /// <param name="srcByte"></param>
        /// <returns></returns>
        static bool ValidateSha256WithRsa(AsymmetricKeyParameter key, byte[] base64DecodingSignStr, byte[] srcByte)
        {
            ISigner verifier = SignerUtilities.GetSigner("SHA256WithRSA");
            verifier.Init(false, key);
            verifier.BlockUpdate(srcByte, 0, srcByte.Length);
            return verifier.VerifySignature(base64DecodingSignStr);
        }
    
    }
}
