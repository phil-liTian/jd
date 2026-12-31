using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace Mc.PayCenter.SDK.UnionPay
{
    public static class UnionPaySecurity
    {
        static ConcurrentDictionary<string, UnionCert> CertCache = new ConcurrentDictionary<string, UnionCert>();
        //5.1.0验签证书，key是应答的证书的base64
        private static ConcurrentDictionary<string, X509Certificate> validateCerts = new ConcurrentDictionary<string, X509Certificate>();
        //5.1.0验签证书的根证书
        private static X509Certificate rootCert = null;
        //5.1.0验签证书的中级证书
        private static X509Certificate middleCert = null;
        private const string UNIONPAY_CNNAME = "中国银联股份有限公司";
        public static UnionCert GetCert(string merId, byte[] certBytes, string password,int accountVersion)
        {
            return InitCert(certBytes, password);
            
            //var id = $"{merId}_{accountVersion}";
            //if (!CertCache.ContainsKey(id)||CertCache[id]==null)
            //{
            //    var originKeys = CertCache.Keys.Where(a => a.Contains($"{merId}_")).ToList();
            //    foreach (var key in originKeys)
            //    {
            //        CertCache[key] = null;
            //    }
            //    CertCache[id] = InitCert(certBytes, password);
            //}
            //return CertCache[id];
        }

        public static string Sign(string stringData, AsymmetricKeyParameter key, string encodingStr = "UTF-8")
        {
            var encoding = Encoding.GetEncoding(encodingStr);
            byte[] signDigest = Sha256(stringData, encoding);

            string stringSignDigest = BitConverter.ToString(signDigest).Replace("-", "").ToLower();

            byte[] byteSign = SignSha256WithRsa(key, encoding.GetBytes(stringSignDigest));

            return Convert.ToBase64String(byteSign);
        }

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

        static UnionCert InitCert(byte[] certBytes, string password)
        {
            Stream fileStream = null;
            try
            {
                fileStream = new MemoryStream(certBytes);

                Pkcs12Store store = new Pkcs12Store(fileStream, password.ToCharArray());

                string pName = null;
                foreach (string n in store.Aliases)
                {
                    if (store.IsKeyEntry(n))
                    {
                        pName = n;
                        //break;
                    }
                }

                UnionCert signCert = new UnionCert();
                signCert.PrivateKey = store.GetKey(pName).Key;
                X509CertificateEntry[] chain = store.GetCertificateChain(pName);
                signCert.SerialNumber = chain[0].Certificate.SerialNumber.ToString();
                return signCert;
            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
        }
        /// <summary>
        /// sha1
        /// </summary>
        /// <param name="dataStr"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        static byte[] Sha1(string dataStr, Encoding encoding)
        {
            try
            {
                byte[] data = encoding.GetBytes(dataStr);
                IDigest digest = DigestUtilities.GetDigest("SHA1");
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
        /// 软签名
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        static byte[] SignSha1WithRsa(AsymmetricKeyParameter key, byte[] data)
        {
            ISigner normalSig = SignerUtilities.GetSigner("SHA1WithRSA");
            normalSig.Init(true, key);
            normalSig.BlockUpdate(data, 0, data.Length);
            byte[] normalResult = normalSig.GenerateSignature();
            return normalResult;
        }
        /// <summary>
        /// sha256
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
        /// 软签名
        /// </summary>
        /// <param name="provider"></param>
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
        static X509Certificate VerifyAndGetPubKey(string signPubKeyCert)
        {
            if (!validateCerts.ContainsKey(signPubKeyCert))
            {
                X509Certificate x509Cert = GetPubKeyCert(signPubKeyCert);
                if (x509Cert == null)
                {
                    return null;
                }
                //if (VerifyCertificate(x509Cert))
                //{
                validateCerts.TryAdd(signPubKeyCert, x509Cert);
                //}
                //else
                //{
                //    return null;
                //}
            }
            return validateCerts[signPubKeyCert];
        }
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
        //private static Boolean VerifyCertificate(X509Certificate x509Cert)
        //{
        //    string cn = GetIdentitiesFromCertficate(x509Cert);
        //    try
        //    {
        //        x509Cert.CheckValidity();//验证有效期
        //         // x509Cert.Verify(rootCert.GetPublicKey());
        //        if (!VerifyCertificateChain(x509Cert))  //验证书链
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        return false;
        //    }

        //    if (!"false".Equals(SDKConfig.IfValidateCNName))
        //    {
        //        // 验证公钥是否属于银联
        //        if (!UNIONPAY_CNNAME.Equals(cn))
        //        {
        //            return false;
        //        }

        //    }
        //    else
        //    {
        //        if (!UNIONPAY_CNNAME.Equals(cn) && !"00040000:SIGN".Equals(cn))
        //        {
        //            return false;
        //        }
        //    }
        //    return true;

        //}
        private static string GetIdentitiesFromCertficate(X509Certificate aCert)
        {
            string tDN = aCert.SubjectDN.ToString();
            string tPart = "";
            {
                string[] tSplitStr = tDN.Substring(tDN.IndexOf("CN=")).Split("@".ToCharArray());
                if (tSplitStr != null && tSplitStr.Length > 2
                    && tSplitStr[2] != null)
                    tPart = tSplitStr[2];
            }
            return tPart;
        }
        //private static Boolean VerifyCertificateChain(X509Certificate cert)
        //{
        //    if (null == cert)
        //    {
        //        return false;
        //    }
        //    X509Certificate rootCert = GetRootCert();
        //    if (null == rootCert)
        //    {
        //        return false;
        //    }
        //    X509Certificate middleCert = GetMiddleCert();
        //    if (null == middleCert)
        //    {
        //        return false;
        //    }

        //    try
        //    {

        //        X509CertStoreSelector selector = new X509CertStoreSelector();
        //        selector.Subject = cert.SubjectDN;

        //        ISet trustAnchors = new HashSet();
        //        trustAnchors.Add(new TrustAnchor(rootCert, null));
        //        PkixBuilderParameters pkixParams = new PkixBuilderParameters(
        //                trustAnchors, selector);

        //        IList intermediateCerts = new ArrayList();
        //        intermediateCerts.Add(rootCert);
        //        intermediateCerts.Add(middleCert);
        //        intermediateCerts.Add(cert);

        //        pkixParams.IsRevocationEnabled = false;

        //        IX509Store intermediateCertStore = X509StoreFactory.Create(
        //            "Certificate/Collection",
        //            new X509CollectionStoreParameters(intermediateCerts));
        //        pkixParams.AddStore(intermediateCertStore);

        //        PkixCertPathBuilder pathBuilder = new PkixCertPathBuilder();
        //        PkixCertPathBuilderResult result = pathBuilder.Build(pkixParams);
        //        PkixCertPath path = result.CertPath;
        //        return true;
        //    }
        //    catch (PkixCertPathBuilderException e)
        //    {
        //    }
        //    catch (Exception e)
        //    {
        //    }
        //    return false;
        //}
        ///// <summary>
        ///// 获取加密证书的证书序列号
        ///// </summary>
        ///// <returns></returns>
        //public static X509Certificate GetRootCert()
        //{
        //    if (rootCert == null)
        //    {
        //        initRootCert();
        //    }
        //    return rootCert;
        //}
        ///// <summary>
        ///// 获取加密证书的证书序列号
        ///// </summary>
        ///// <returns></returns>
        //public static X509Certificate GetMiddleCert()
        //{
        //    if (middleCert == null)
        //    {
        //        initMiddleCert();
        //    }
        //    return middleCert;
        //}
        //private static void initRootCert()
        //{
        //    if (SDKConfig.RootCertPath == null)
        //    {
        //        log.Info("未配置根证书路径，不做初始化。");
        //        return;
        //    }
        //    log.Info("读取根证书……");

        //    if (SDKConfig.RootCertPath == null || !File.Exists(SDKConfig.RootCertPath))
        //    {
        //        log.Error("rootCertPath为空或路径不存在，请检查配置文件rootCertPath的配置情况。");
        //        return;
        //    }
        //    FileStream fileStream = null;
        //    try
        //    {
        //        fileStream = new FileStream(SDKConfig.RootCertPath, FileMode.Open);
        //        rootCert = new X509CertificateParser().ReadCertificate(fileStream);
        //        log.Info("根证书读取成功。");
        //    }
        //    catch (Exception e)
        //    {
        //        log.Error("根证书读取失败：", e);
        //    }
        //    finally
        //    {
        //        if (fileStream != null)
        //            fileStream.Close();
        //    }
        //}
        //private static void initMiddleCert()
        //{
        //    if (SDKConfig.MiddleCertPath == null)
        //    {
        //        log.Info("未配置中级证书路径，不做初始化。");
        //        return;
        //    }
        //    log.Info("读取中级证书……");

        //    if (SDKConfig.MiddleCertPath == null || !File.Exists(SDKConfig.MiddleCertPath))
        //    {
        //        log.Error("middleCertPath为空或路径不存在，请检查配置文件middleCertPath的配置情况。");
        //        return;
        //    }
        //    FileStream fileStream = null;
        //    try
        //    {
        //        fileStream = new FileStream(SDKConfig.MiddleCertPath, FileMode.Open);
        //        middleCert = new X509CertificateParser().ReadCertificate(fileStream);
        //        log.Info("中级证书读取成功。");
        //    }
        //    catch (Exception e)
        //    {
        //        log.Error("中级证书读取失败：", e);
        //    }
        //    finally
        //    {
        //        if (fileStream != null)
        //            fileStream.Close();
        //    }
        //}
    }
}
