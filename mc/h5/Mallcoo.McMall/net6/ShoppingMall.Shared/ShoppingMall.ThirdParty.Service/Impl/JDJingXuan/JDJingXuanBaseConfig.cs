using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.X509;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan
{
    /// <summary>
    /// 京东菁选相关配置
    /// </summary>
    public class JDJingXuanBaseConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string Base_Url = ConfigurationManager.AppSettings["JDJingXuan_Service"];

        public static string JdSM2PublicKey = ConfigurationManager.AppSettings["JDJingXuan_SM2PublicKey"];

        public static string JdSM3SecretKey = ConfigurationManager.AppSettings["JDJingXuan_SM3SecretKey"];

        public static string OrgSM2PriKey = ConfigurationManager.AppSettings["JDJingXuan_OrgSM2PriKey"];

        public static string OrgNo = ConfigurationManager.AppSettings["JDJingXuan_OrgNo"];

        public static string SystemId = ConfigurationManager.AppSettings["JDJingXuan_SystemId"];

        public static string PoolId = ConfigurationManager.AppSettings["JDJingXuan_PoolId"];

        public static string ProjectId = ConfigurationManager.AppSettings["JDJingXuan_ProjectId"];


        /// <summary>
        /// 成功代码
        /// </summary>
        public static List<int> SuccessCodes = new List<int>() {
            200,
            20006
        };


        /// <summary>
        /// 订单已存在code   
        /// </summary>
        public static List<int> ExistCodes = new List<int> { 10007 , 28001 };
        
        /// <summary>
        /// 可重试代码
        /// </summary>
        public static List<int> CanRetryCodes = new List<int>
        {
            10001,
            10002,
            10004,
            10005,
            10006,
            //10007,//订单已处理，请勿重
            99001,
            -1
        };




        private static readonly IDigest DIGEST = new SM3Digest();


        public static ECPrivateKeyParameters PrivateKeyToParams(byte[] privateKeyDer)
        {
            try
            {
                // 使用 PrivateKeyFactory 解析 PKCS#8 私钥
                AsymmetricKeyParameter key = PrivateKeyFactory.CreateKey(privateKeyDer);
                if (key is ECPrivateKeyParameters ecPrivateKey)
                {
                    return ecPrivateKey;
                }
                throw new ArgumentException("Private key is not an EC key");
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Invalid private key format", ex);
            }
        }

        public static ECPublicKeyParameters PublicKeyToParams(byte[] publicKeyDer)
        {
            // 使用 PublicKeyFactory 解析 DER 编码的公钥
            AsymmetricKeyParameter key = PublicKeyFactory.CreateKey(publicKeyDer);
            if (key is ECPublicKeyParameters ecPublicKey)
            {
                return ecPublicKey;
            }
            throw new ArgumentException("Public key is not an EC key");
        }

        public static byte[] Encrypt(byte[] data, string publicKeyBase64)
        {
            try
            {
                byte[] publicKeyDer = Convert.FromBase64String(publicKeyBase64);
                ECPublicKeyParameters pubKeyParameters = PublicKeyToParams(publicKeyDer);

                SecureRandom random = new SecureRandom();
                ParametersWithRandom pubKeyParametersWithRandom = new ParametersWithRandom(pubKeyParameters, random);

                SM2Engine engine = new SM2Engine(DIGEST);
                engine.Init(true, pubKeyParametersWithRandom);

                return engine.ProcessBlock(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                throw new Exception("SM2加密失败", ex);
            }
        }


        public static byte[] Decrypt(byte[] data, string privateKeyPkcs8Base64)
        {
            byte[] privateKeyDer = Convert.FromBase64String(privateKeyPkcs8Base64);
            ECPrivateKeyParameters privateKeyParameters = PrivateKeyToParams(privateKeyDer);

            SM2Engine engine = new SM2Engine(DIGEST);
            engine.Init(false, privateKeyParameters);

            return engine.ProcessBlock(data, 0, data.Length);
        }

        public static byte[] Sign(byte[] data, byte[] privateKey)
        {
            var signer = new SM2Signer();
            var privateKeyParameters = PrivateKeyToParams(privateKey);
            signer.Init(true, new ParametersWithRandom(privateKeyParameters));
            signer.BlockUpdate(data, 0, data.Length);
            return signer.GenerateSignature();
        }

        public static bool Verify(byte[] data, byte[] sign, byte[] publicKey)
        {
            var signer = new SM2Signer();
            var publicKeyParameters = PublicKeyToParams(publicKey);
            signer.Init(false, publicKeyParameters);
            signer.BlockUpdate(data, 0, data.Length);
            return signer.VerifySignature(sign);
        }

        public static byte[] Base64Decode(string data)
        {
            return Convert.FromBase64String(data);
        }

        public static string Base64Encode(byte[] data)
        {
            return Convert.ToBase64String(data);
        }



        /// <summary>
        /// 计算SM3摘要值
        /// </summary>
        /// <param name="srcData">原文</param>
        /// <returns>摘要值，对于SM3算法来说是32字节</returns>
        public static byte[] Hash(byte[] srcData)
        {
            SM3Digest digest = new SM3Digest();
            digest.BlockUpdate(srcData, 0, srcData.Length);
            byte[] hash = new byte[digest.GetDigestSize()];
            digest.DoFinal(hash, 0);
            return hash;
        }

        /// <summary>
        /// 验证摘要
        /// </summary>
        /// <param name="srcData">原文</param>
        /// <param name="sm3Hash">摘要值</param>
        /// <returns>返回true标识验证成功，false标识验证失败</returns>
        public static bool Verify(byte[] srcData, byte[] sm3Hash)
        {
            byte[] newHash = Hash(srcData);
            return newHash.SequenceEqual(sm3Hash);
        }

        /// <summary>
        /// 计算SM3 Mac值
        /// </summary>
        /// <param name="key">key值，可以是任意长度的字节数组</param>
        /// <param name="srcData">原文</param>
        /// <returns>Mac值，对于HMac-SM3来说是32字节</returns>
        public static byte[] Hmac(byte[] key, byte[] srcData)
        {
            KeyParameter keyParameter = new KeyParameter(key);
            SM3Digest digest = new SM3Digest();
            HMac mac = new HMac(digest);
            mac.Init(keyParameter);
            mac.BlockUpdate(srcData, 0, srcData.Length);
            byte[] result = new byte[mac.GetMacSize()];
            mac.DoFinal(result, 0);
            return result;
        }


        public const string AND_SYMBOL = "&";
        public const string EQUAL_SYMBOL = "=";

        /// <summary>
        /// 拼接报文体
        /// </summary>
        /// <param name="params">参数字典</param>
        /// <returns>拼接后的字符串</returns>
        public static string Build(Dictionary<string, string> paramsDict)
        {
            if (paramsDict == null || paramsDict.Count == 0)
            {
                return "";
            }

            if (paramsDict.ContainsKey("list"))
            {
                paramsDict.Remove("list");
            }

            var sortMap = new SortedDictionary<string, string>(paramsDict);
            var sb = new StringBuilder();

            foreach (var entry in sortMap)
            {
                WrapSignSource(sb, entry.Key, entry.Value);
            }

            return sb.ToString();
        }

        private static void WrapSignSource(StringBuilder source, string key, string value)
        {
            if (source == null)
            {
                source = new StringBuilder();
            }

            if (source.Length > 0 && !string.IsNullOrEmpty(value))
            {
                source.Append(AND_SYMBOL);
            }

            if (!string.IsNullOrEmpty(value))
            {
                source.Append(key).Append(EQUAL_SYMBOL).Append(value);
            }
        }

    }
}
