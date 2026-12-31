using Mc.ClientUser.Util;
using Mc.MultiMedia.Upload.Exceptions;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace Mc.ClientUser.API.HostCore.Util
{
    public static class RSAUtraUtil
    {
        
        #region { RSA加密公钥和私钥 }
        
        private static readonly string RSA_Public_Key = @"-----BEGIN PUBLIC KEY-----
MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAglIQhgy161AqQYpM42VT
cdz00Yk436LEBpdwbde5unvqwrHUk/KwCfHLBGnNeaq9n0FhaehhVBnHwUQOTzQZ
87hWWX1k9gJCHPDv4y8QZyEO2kqLXHtY0teKpNz0xxb8fGUAVOMIe3A/co7SLCTy
4eOjgZdcOYMgEHUgMUpvClqlv3B4y2Dj9fUTZ30MzRL1pvCQ+L+GoH8dYWf7siHo
CFL6HILWmkNoCZsw1BtZFTqz8wBB+fc+/+eOrTnGGEGmZI2xx7fOmMBx3xbm0YOF
rNhpXEY9Sp/S15nb49Q9TocV+FONqow/Po61jzECP7h55JR270YPM5Fc76SiSuvF
vQIDAQAB
-----END PUBLIC KEY-----
";

        private static readonly string RSA_Private_Key = @"-----BEGIN RSA PRIVATE KEY-----
            MIIEpAIBAAKCAQEAglIQhgy161AqQYpM42VTcdz00Yk436LEBpdwbde5unvqwrHU
            k/KwCfHLBGnNeaq9n0FhaehhVBnHwUQOTzQZ87hWWX1k9gJCHPDv4y8QZyEO2kqL
            XHtY0teKpNz0xxb8fGUAVOMIe3A/co7SLCTy4eOjgZdcOYMgEHUgMUpvClqlv3B4
            y2Dj9fUTZ30MzRL1pvCQ+L+GoH8dYWf7siHoCFL6HILWmkNoCZsw1BtZFTqz8wBB
            +fc+/+eOrTnGGEGmZI2xx7fOmMBx3xbm0YOFrNhpXEY9Sp/S15nb49Q9TocV+FON
            qow/Po61jzECP7h55JR270YPM5Fc76SiSuvFvQIDAQABAoIBACSsBy5RoVeoZVuw
            GVbcCpE+Bj54iOKVoOfh8adXT1Jk0HkdJZ7EajlCK0kApOuZ2mZYNZth4xGRd56x
            Ef3DwZHNy66/FIwNsqEGQ9sAQXNj4BQZagIKS8J5GPCvpMnpc/9lRKSehqKFwbTw
            77+wXhCmyDoNZ8xfU8SN0RNNyNV2pXAfTwfGPGCPxcc6OAJZll+nzKQhYfLmpZtt
            qZEalTXnqPWLRwxGRBMIGU4VlIusqxA4ltL028IwyRCaDbKHIvaVNkwsjHE5ZDjj
            ojEM0EHAqrIuUoCAzCrzZcn8Nnu7212KjqpH3ylnPVnXQMBdSxR4I4lHccQJJkm8
            0sR1JwECgYEA9PJfKSZ/rZBYeySHnNf/XxeF/PlnHlNqtp8mD07FLfnW5K3EkKDH
            Nz9auqV81xuptXlfOrWxB2VxHoe3Pl71KaLbnEp+bIScomxXha4ITp/ENBigslce
            YppVSg4tdLZLxOewYEbrKhSBt+CGxgAV3PkFfUgpFX4n5QnIfe2KHp0CgYEAiDOH
            iVkDsRG9C29oKdk8cd5QyE2p49BAEKpkR6Iv6dRWZdETVIAr7HnLBUveaKNKcFFS
            h1eoNaxVk81nPDqbHk/PgA0NELWVFwRBBC32L4wbubx0stzOMWpxnkflIdMjs/3t
            KX2irEJPTjwUcoCSUu+RMjapG2t3mFcWr8V3CaECgYEAsm0XKoeTu9+IxHLwoiyp
            JiChhow6NFn5QvwdIktz0LDMe5mktOGZHEJ3GbzQenT5I2s9Fiwhv0yCoQWlUraj
            CWhLZsbQ3sWev6YB/yute3Bf4L8L170kMhlQBXjcXcco3E8VKJygUu/LKiFQq0yG
            oId5GzCEVNanwuxkcm6lDPUCgYAO3RC9fGlauYTX6qCDcKGYC5rlQRR5OBDFwNKQ
            vrJb4kBLfDWP0yz38ZKmUVFEOg21lCpdesNwmA3+wzuw5vRmqm8KmmICoM5UZLJz
            slBbf/7GljpmCpK18dfUXiQzPMd4rQ1kqcFG6zWcZBIXLNDLHDnMMQrjYyb6CQcA
            x5vmAQKBgQC5xj9Jce6JZBwozPrelNQ6C2kS9q6D8OqfTH8C1KgTHzjhyWfgdT22
            1A/yPaWyFxTbSJC5Ryr7Us45u6bw5M92olhKeYX15gjldoCzxwz4G/Diz5Gxd3jl
            8nAGy9ouWa/qeiwL2/a2OOwB4mHorMTXcsMaTe/dTRXgTtnvYi8zaQ==
            -----END RSA PRIVATE KEY-----
";

        #endregion

        #region RSA加解密，适用于短字符串。 长字符串比如userInfo会报错

        /// <summary>
        /// 使用RSA实现加密（一般用于出参时的加密，如果加密失败则以原文返回，不影响业务流程）
        /// </summary>
        /// <param name="data">待加密数据</param>
        /// <returns></returns>
        public static string Encrypt_RSA(string data)
        {
            var rsa = LoadPublicKey(RSA_Public_Key);

            // 对数据进行加密
            try
            {
                // 解码Base64
                byte[] dataBytes = Encoding.UTF8.GetBytes(data);

                // 解密数据
                byte[] encryptedBytes = rsa.Encrypt(dataBytes, RSAEncryptionPadding.Pkcs1);

                // 返回Base64编码的加密数据
                return Convert.ToBase64String(encryptedBytes);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, data);
                return data;
            }
        }

        /// <summary>
        /// 使用RSA实现解密（一般用于入参时的解密，根据Encrypt判断是否需要强制解密，如果否且解密失败时，按原文返回）
        /// </summary>
        /// <param name="data">解密数据</param>
        /// <returns></returns>
        public static string Decrypt_RSA(string data,bool Encrypt=true)
        {
            var rsa = LoadPrivateKey(RSA_Private_Key);
            //对数据进行解密
            try
            {
                // 将字符串转换为字节数组
                byte[] encryptedBytes = Convert.FromBase64String(data);

                // 加密数据
                byte[] decryptedBytes = rsa.Decrypt(encryptedBytes, RSAEncryptionPadding.Pkcs1);

                // 返回解密后的字符串
                return Encoding.UTF8.GetString(decryptedBytes);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, data);
                if (Encrypt)
                {
                    throw new EncryptException("脱敏参数异常");
                }
                else
                {
                    return data;
                }
            }
        }

        public static RSA LoadPrivateKey(string privateKeyBase64)
        {
            try
            {
                // 移除PEM格式的头尾
                string privateKeyPEM = privateKeyBase64
                    .Replace("-----BEGIN PRIVATE KEY-----", "")
                    .Replace("-----END PRIVATE KEY-----", "")
                    .Replace("-----BEGIN RSA PRIVATE KEY-----", "")
                    .Replace("-----END RSA PRIVATE KEY-----", "");

                // 移除所有空白字符
                privateKeyPEM = Regex.Replace(privateKeyPEM, @"\s+", "");

                // 解码Base64
                byte[] privateKeyBytes = Convert.FromBase64String(privateKeyPEM);

                // 创建RSA实例
                RSA rsa = RSA.Create();
                rsa.ImportRSAPrivateKey(privateKeyBytes, out _);
                return rsa;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "加载私钥失败");
                throw new ArgumentException("无效的私钥格式", nameof(privateKeyBase64), ex);
            }
        }

        /// <summary>
        /// 从Base64编码的字符串中加载公钥
        /// </summary>
        /// <param name="publicKeyBase64">Base64编码的公钥字符串</param>
        /// <returns>RSA对象</returns>
        public static RSA LoadPublicKey(string publicKeyBase64)
        {
            try
            {
                // 移除PEM格式的头尾
                string publicKeyPEM = publicKeyBase64
                    .Replace("-----BEGIN PUBLIC KEY-----", "")
                    .Replace("-----END PUBLIC KEY-----", "");

                // 移除所有空白字符
                publicKeyPEM = Regex.Replace(publicKeyPEM, @"\s+", "");

                // 解码Base64
                byte[] publicKeyBytes = Convert.FromBase64String(publicKeyPEM);

                // 创建RSA实例
                RSA rsa = RSA.Create();
                rsa.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);
                return rsa;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "加载公钥失败");
                Loger.GetInstance.LogError(ex, publicKeyBase64);
                throw new ArgumentException("无效的公钥格式", nameof(publicKeyBase64), ex);
            }
        }


        #endregion

        #region AES 适用于所有长度

        private static readonly string Key = "FaMC0a9d8XHDbaV9"; // 密钥一定要16位、24位、32位。

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Decrypt_AES(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return string.Empty;
                }

                string decryptedJson = Decrypt_AES(data, Key);
                return decryptedJson;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, data);
                throw new EncryptException("脱敏参数异常");
            }
        }


        private static string Decrypt_AES(string encryptedData, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = new byte[16]; // AES block size is 16 bytes
            byte[] encryptedBytes = Convert.FromBase64String(encryptedData);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                {
                    using (MemoryStream ms = new MemoryStream(encryptedBytes))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Encrypt_AES(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return string.Empty;
                }

                // 然后加密
                return Encrypt_AES(data, Key);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, data);
                return data; // 发生异常时返回原始数据
            }
        }


        private static string Encrypt_AES(string plainData, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = new byte[16]; // AES块大小是16字节，与解密一致
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainData);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            cs.Write(plainBytes, 0, plainBytes.Length);
                            cs.FlushFinalBlock();

                            // 获取加密后的字节数组并转换为Base64字符串
                            byte[] encryptedBytes = ms.ToArray();
                            return Convert.ToBase64String(encryptedBytes);
                        }
                    }
                }
            }
        }
        #endregion




    }
}