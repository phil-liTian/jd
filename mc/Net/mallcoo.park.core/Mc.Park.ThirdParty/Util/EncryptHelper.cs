using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;


namespace Mc.Park.ThirdParty.Util
{
    /// <summary>
    /// 加密帮助类
    /// </summary>
    public class EncryptHelper
    {
        /// <summary>
        /// 时间戳签名MD5加密
        /// </summary>
        /// <param name="sign"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static List<string> TimeStampSignMD5(string sign, List<string> obj)
        {
            var timeStamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now);
            var timeStampSign = string.Format("{0}{1}", timeStamp, sign);
            var timeStampSignMd5 = StrToMd5All(timeStampSign).ToLower().Substring(0, 15);

            obj.Add(timeStampSignMd5);
            obj.Add(timeStamp.ToString());

            return obj;
        }

        /// <summary>
        /// MD5加密
        /// </summary>
        /// <param name="paramObj">匿名对象</param>
        /// <returns></returns>
        public static string GetSignByMD5(string key, object paramObj, bool left = true, bool right = true, string conStrBtKeyValue = "", string conStrBtParams = "")
        {
            List<string> paramKeys = new List<string>();
            foreach (var p in paramObj.GetType().GetProperties())
            {
                paramKeys.Add(p.Name);
            }
            paramKeys.Sort();

            var sb = new StringBuilder();
            sb.Append((left ? key : ""));
            List<string> paramItems = new List<string>();
            paramKeys.ForEach(x => paramItems.Add(string.Format("{0}{1}{2}", x, conStrBtKeyValue, paramObj.GetType().GetProperty(x).GetValue(paramObj, null))));
            sb.Append(string.Join(conStrBtParams, paramItems));

            sb.Append((right ? key : ""));

            return StrToMd5All(sb.ToString());
        }

        /// <summary>
        /// MD5加密 参数Asci排序
        /// </summary>
        /// <param name="key"></param>
        /// <param name="paramStr"></param>
        /// <returns></returns>
        public static string GetSignByMD5Asci(string key, string paramStr, bool isEncoding = false, bool isToUpper = false)
        {
            var paramObj = paramStr.GetDictionary();

            List<string> paramKeys = new List<string>();
            paramObj.ToList().ForEach(x => paramKeys.Add(x.Key));
            paramKeys.Sort();

            List<string> param = new List<string>();
            paramKeys.ForEach(x => param.Add(string.Format("{0}={1}", x, isEncoding ? CommonHelper.UrlEncode(paramObj[x], Encoding.UTF8, isToUpper) : paramObj[x])));
            param.Add(key);

            return StrToMd5All(string.Join("&", param));
        }

        /// <summary>
        /// 使用TripleDes加密算法进行加密
        /// </summary>
        /// <param name="data">要加密的文本</param>
        /// <returns>Base64编码后的字符串</returns>
        public static string TripleDes(string key, string timeFormat, string data, string encodeStr = "")
        {
            if (data == null || data.Length == 0)
                return data;

            using (TripleDESCryptoServiceProvider triple = new TripleDESCryptoServiceProvider())
            {
                if (string.IsNullOrWhiteSpace(encodeStr))
                {
                    triple.Key = Encoding.Default.GetBytes(key);
                    triple.Mode = CipherMode.CBC;
                    triple.Padding = PaddingMode.PKCS7;
                    triple.IV = Encoding.Default.GetBytes(DateTime.Now.ToString(timeFormat));
                    ICryptoTransform encrypt = triple.CreateEncryptor();
                    byte[] Buffer = Encoding.Default.GetBytes(data);
                    return Convert.ToBase64String(encrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
                }
                else
                {
                    triple.Key = Encoding.GetEncoding(encodeStr).GetBytes(key);
                    triple.Mode = CipherMode.CBC;
                    triple.Padding = PaddingMode.PKCS7;
                    triple.IV = Encoding.GetEncoding(encodeStr).GetBytes(DateTime.Now.ToString(timeFormat));
                    ICryptoTransform encrypt = triple.CreateEncryptor();
                    byte[] Buffer = Encoding.GetEncoding(encodeStr).GetBytes(data);
                    return Convert.ToBase64String(encrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
                }
            }
        }

        /// <summary>
        /// md5加密
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string StrToMd5All(string s)
        {
            //string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(s, "MD5");
            using (MD5 md5Hash = MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(s));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    builder.Append(data[i].ToString("X2"));
                }
                var tt= builder.ToString();
                if (tt == "" || tt.Length < 30)
                {
                    return string.Empty;
                }
                else
                {
                    return tt;
                }
            }

        }

        //
        // 摘要:
        //     MD5加密（16位）
        //
        // 参数:
        //   input:
        //     需要加密的字符串
        public static string MD5EncryptTo16V2(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                throw new Exception("密文不得为空");
            }

            using MD5 mD = MD5.Create();
            byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(input));
            string text = BitConverter.ToString(array);
            string text2 = text.Replace("-", "").ToUpper();
            if (text2 == "" || text2.Length < 30)
            {
                return string.Empty;
            }

            return text2.Substring(8, 16);
        }

        #region sn签名算法
        /// <summary>
        /// sn签名算法
        /// </summary>
        /// <param name="stramp">unix时间戳</param>
        /// <param name="nonce">随机字符串：6位</param>
        /// <param name="method">接口名（本接口中默认checkwjservice）</param>
        /// <param name="md5key">加入字符串</param>
        /// <returns></returns>
        public static string CreateSN(string stramp, string nonce, string method, string md5key = "Kejie.sys")
        {
            var sortedList = new string[] { nonce, method, stramp }.OrderBy(x => x).ToList();//三个参数组成数组并按照字典序排序
            var str = string.Join("^", sortedList);   //字符串声明
            str = MD5Encrypt(str);//对拼接好的字符串进行MD5
            str = MD5Encrypt(str.Insert(10, md5key));//在索引为10的地方插入Kejie.sys，再次MD5
            return str;//返回32位MD5之后的值
        }

        private static string MD5Encrypt(string pwd)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.Default.GetBytes(pwd);
            byte[] md5data = md5.ComputeHash(data);
            md5.Clear();
            string str = "";
            for (int i = 0; i < md5data.Length; i++)
            {
                str += md5data[i].ToString("x").PadLeft(2, '0');
            }
            return str;
        }
        #endregion

        #region 速宾签名  AES加解密算法
        //密钥"voncytel"
        private static byte[] Key = new byte[] { 0x76, 0x6f, 0x6e, 0x63, 0x79, 0x74, 0x65, 0x6c, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
        //向量
        private static byte[] VI = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };

        /// <summary>
        /// 获取序列号
        /// </summary>
        /// <param name="days">与开始日期相距的天数</param>
        /// <param name="inc">增量</param>
        /// <returns></returns>
        public static string GetSeqNo(int days, int inc)
        {
            string seq = ((days * 1000000 + inc) % (int)Math.Pow(2, 32)).ToString();
            return seq;
        }
        ///// <summary>
        ///// AES加密
        ///// </summary>
        ///// <param name="toEncrypt"></param>
        ///// <returns></returns>
        public static string AESEncrypt(string toEncrypt)
        {
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            RijndaelManaged rDel = new RijndaelManaged();
            rDel.Key = Key;
            rDel.IV = VI;
            rDel.Mode = CipherMode.CBC;
            rDel.Padding = PaddingMode.Zeros;

            ICryptoTransform cTransform = rDel.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            return CommonHelper.ByteToString(resultArray);
        }

        ///// <summary>
        ///// AES解密
        ///// </summary>
        ///// <param name="text"></param>
        ///// <param name="password"></param>
        ///// <param name="iv"></param>
        ///// <returns></returns>
        public static string AESDecrypt(byte[] data)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Mode = CipherMode.CBC;
            rijndaelCipher.Padding = PaddingMode.Zeros;

            rijndaelCipher.Key = Key;
            rijndaelCipher.IV = VI;

            ICryptoTransform transform = rijndaelCipher.CreateDecryptor();
            byte[] plainText = transform.TransformFinalBlock(data, 0, data.Length);
            return Encoding.UTF8.GetString(plainText);
        }
        #endregion

        /// <summary>
        /// 分块加密
        /// </summary>
        /// <param name="plaintext"></param>
        /// <returns></returns>
        public static string RsAEncrypt(string pubilckey, string plaintext)
        {
            //X509Certificate2 _X509Certificate2 = RetrieveX509Certificate();
            using (RSACryptoServiceProvider RSACryptography = new RSACryptoServiceProvider())
            {
                Byte[] PlaintextData = System.Text.Encoding.UTF8.GetBytes(plaintext);
                int MaxBlockSize = 117;    //加密块最大长度限制
                RSACryptography.FromXmlString(pubilckey);
                if (PlaintextData.Length <= MaxBlockSize)
                    return Convert.ToBase64String(RSACryptography.Encrypt(PlaintextData, false));

                using (MemoryStream PlaiStream = new MemoryStream(PlaintextData))
                using (MemoryStream CrypStream = new MemoryStream())
                {
                    Byte[] Buffer = new Byte[MaxBlockSize];
                    int BlockSize = PlaiStream.Read(Buffer, 0, MaxBlockSize);

                    while (BlockSize > 0)
                    {
                        Byte[] ToEncrypt = new Byte[BlockSize];
                        Array.Copy(Buffer, 0, ToEncrypt, 0, BlockSize);

                        Byte[] Cryptograph = RSACryptography.Encrypt(ToEncrypt, false);
                        CrypStream.Write(Cryptograph, 0, Cryptograph.Length);

                        BlockSize = PlaiStream.Read(Buffer, 0, MaxBlockSize);
                    }

                    return Convert.ToBase64String(CrypStream.ToArray(), Base64FormattingOptions.None);
                }
            }
        }

        /// <summary>
        /// RSA公钥格式转换，java->.net   
        /// </summary>    
        /// <param name="publicKey">java生成的公钥</param>    
        /// <returns></returns>    
        public static string RSAPublicKeyJava2DotNet(string publicKey)
        {
            RsaKeyParameters publicKeyParam = (RsaKeyParameters)PublicKeyFactory.CreateKey(Convert.FromBase64String(publicKey));
            return string.Format("<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent></RSAKeyValue>",
                Convert.ToBase64String(publicKeyParam.Modulus.ToByteArrayUnsigned()),
                Convert.ToBase64String(publicKeyParam.Exponent.ToByteArrayUnsigned()));
        }

        /// <summary>
        /// HMAC-SHA1加密算法
        /// </summary>
        /// <param name="secret">密钥</param>
        /// <param name="strOrgData">源文</param>
        /// <returns></returns>
        public static string HmacSha1Sign(string secret, string strOrgData)
        {
            var hmacsha1 = new HMACSHA1(Encoding.UTF8.GetBytes(secret));
            var dataBuffer = Encoding.UTF8.GetBytes(strOrgData);
            var hashBytes = hmacsha1.ComputeHash(dataBuffer);

            return Convert.ToBase64String(hashBytes);
        }

        /// <summary>
        /// SHA1 加密，返回大写字符串
        /// </summary>
        /// <param name="content">需要加密字符串</param>
        /// <returns>返回40位UTF8 大写</returns>
        public static string SHA1(string content)
        {
            return SHA1(content, Encoding.UTF8);
        }
        /// <summary>
        /// SHA1 加密，返回大写字符串
        /// </summary>
        /// <param name="content">需要加密字符串</param>
        /// <param name="encode">指定加密编码</param>
        /// <returns>返回40位大写字符串</returns>
        public static string SHA1(string content, Encoding encode)
        {
            try
            {
                SHA1 sha1 = new SHA1CryptoServiceProvider();
                byte[] bytes_in = encode.GetBytes(content);
                byte[] bytes_out = sha1.ComputeHash(bytes_in);
                sha1.Dispose();
                string result = BitConverter.ToString(bytes_out);
                result = result.Replace("-", "");
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("SHA1加密出错：" + ex.Message);
            }
        }
        public static string GetSHA256Str(string data)
        {


            byte[] bytes = Encoding.UTF8.GetBytes(data);
            SHA256Managed hashstring = new SHA256Managed();
            byte[] hash = hashstring.ComputeHash(bytes);
            string hashString = string.Empty;
            foreach (byte x in hash)
            {
                hashString += String.Format("{0:x2}", x);
            }
            return (hashString);

        }
        /// <summary>
        /// 对应java AES/ECB/PKCS5Padding
        /// 这里采用的加解密使用base64转码方法，
        /// ECB模式，PKCS5Padding填充，密码必须是16位，否则会报错哈
        /// </summary>
        /// <param name="str"></param>
        /// <param name="key"></param>
        /// <returns></returns>

        public static string AesECBEncrypt(string str, string key)
        {
            if (string.IsNullOrEmpty(str)) return null;
            Byte[] toEncryptArray = Encoding.UTF8.GetBytes(str);

            System.Security.Cryptography.RijndaelManaged rm = new System.Security.Cryptography.RijndaelManaged
            {
                Key = Encoding.UTF8.GetBytes(key),
                Mode = System.Security.Cryptography.CipherMode.ECB,
                Padding = System.Security.Cryptography.PaddingMode.PKCS7
            };

            System.Security.Cryptography.ICryptoTransform cTransform = rm.CreateEncryptor();
            Byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        #region DES加密解密
        /// <summary> 
        /// DES标准加密  
        /// </summary>
        /// <param name="strString"></param>
        /// <param name="key">key</param>
        /// <returns></returns>
        public static string EncryptDES(string strString, string key)
        {
            TripleDESCryptoServiceProvider DES = new TripleDESCryptoServiceProvider();

            DES.Key = Convert.FromBase64String(key);
            DES.Mode = CipherMode.ECB;
            DES.Padding = PaddingMode.PKCS7;

            ICryptoTransform DESEncrypt = DES.CreateEncryptor();

            byte[] Buffer = Encoding.UTF8.GetBytes(strString);
            string s = Convert.ToBase64String(DESEncrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
            return s;
        }
        //
        // 摘要:
        //     DES加密
        //
        // 参数:
        //   value:
        //     要加密的字符串。
        //
        //   key:
        //     密钥，且必须为8位。
        //
        // 返回结果:
        //     以Base64格式返回的加密字符串。
        public static string WyDesEncrypt(string value, string key)
        {
            using DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            byte[] array = new byte[8];
            byte[] bytes2 = Encoding.ASCII.GetBytes(key);
            for (int i = 0; i < 8; i++)
            {
                if (bytes2.Length > i)
                {
                    array[i] = bytes2[i];
                }
                else
                {
                    array[i] = 0;
                }
            }

            dESCryptoServiceProvider.Key = array;
            dESCryptoServiceProvider.IV = array;
            MemoryStream memoryStream = new MemoryStream();
            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cryptoStream.Write(bytes, 0, bytes.Length);
                cryptoStream.FlushFinalBlock();
                cryptoStream.Close();
            }

            string result = Convert.ToBase64String(memoryStream.ToArray());
            memoryStream.Close();
            return result;
        }

        /// <summary> 
        /// DES标准解密  
        /// </summary>
        /// <param name="strString"></param>
        /// <param name="key">key</param>
        /// <returns></returns>
        public static string DecryptDES(string strString, string key)
        {
            TripleDESCryptoServiceProvider DES = new TripleDESCryptoServiceProvider();

            DES.Key = Convert.FromBase64String(key);
            DES.Mode = CipherMode.ECB;
            DES.Padding = PaddingMode.PKCS7;

            ICryptoTransform DESDecrypt = DES.CreateDecryptor();

            string result = "";
                byte[] Buffer = Convert.FromBase64String(strString);
                result = Encoding.UTF8.GetString(DESDecrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
            return result;
        }
        #endregion

        #region 365PLUS加解密
        public static string AesEncryptFor365Plus(string str, string key)
        {
            if (string.IsNullOrEmpty(str)) return null;
            Byte[] toEncryptArray = Encoding.UTF8.GetBytes(str);
            RijndaelManaged rm = new RijndaelManaged
            {
                Key = Convert.FromBase64String(key),
                Mode =CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };

            ICryptoTransform cTransform = rm.CreateEncryptor();
            Byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return EncryptHelper.ToHexStrFromByte(resultArray);
        }
        public static string ToHexStrFromByte( byte[] data)
        {
            StringBuilder sb = new StringBuilder(data.Length * 3);
            foreach (byte b in data)
            {
                sb.Append(Convert.ToString(b, 16).PadLeft(2, '0'));
            }
            return sb.ToString().ToUpper();
        }
        public static byte[] ByteArrayToHexString(string hexString)
        {
            //将16进制秘钥转成字节数组
            var byteArray = new byte[hexString.Length / 2];
            for (var x = 0; x < byteArray.Length; x++)
            {
                var i = Convert.ToInt32(hexString.Substring(x * 2, 2), 16);
                byteArray[x] = (byte)i;
            }
            return byteArray;
        }
        /// <summary>
        /// AES解密
        /// </summary>
        /// <param name="text"></param>
        /// <param name="password"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string AesDecryptFor365Plus(string toDecrypt, string key)
        {
            byte[] toEncryptArray = ByteArrayToHexString(toDecrypt);

            RijndaelManaged rDel = new RijndaelManaged
            {
                Key = Convert.FromBase64String(key),
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };


            ICryptoTransform cTransform = rDel.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);


            return Encoding.UTF8.GetString(resultArray);
        }
        #endregion
        #region ETCP定制加密
        /// <summary>
        /// ETCP定制加密
        /// </summary>
        /// <returns></returns>
        public static string ETCPEncrypt(string str)
        {
            MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
            StringBuilder resultSb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
                resultSb.Append(byteToHexString(bytes[i]));

            return resultSb.ToString().Replace("-", "").ToUpper();
        }

        private static String byteToHexString(byte b)
        {
            String[] hexDigits = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f" };

            int n = b;
            if (n < 0)
                n += 256;
            int d1 = n / 16;
            int d2 = n % 16;
            return hexDigits[d1] + hexDigits[d2];
        }
        #endregion

        #region 富士智能加解密
        /// <summary>
        /// RSA加密
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string RSAEncryptByASN(string key, string value)
        {
            string param = string.Empty;
            try
            {
                KeyWorker publicWorker = new KeyWorker(key, KeyFormat.ASN);

                param = publicWorker.Encrypt(value);
            }
            catch (Exception ex)
            {
            }
            return param;
        }

        /// <summary>
        /// RSA解密
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string RSADecryptByASN(string key, string value)
        {
            string param = string.Empty;
            if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    KeyWorker publicWorker = new KeyWorker(key, KeyFormat.ASN);
                    string[] str = value.Split('@');
                    for (int i = 0; i < str.Length; i++)
                    {
                        // param += publicWorker.Decrypt(str[i]);
                        param += System.Web.HttpUtility.UrlDecode(publicWorker.Decrypt(str[i]), System.Text.Encoding.UTF8);
                    }

                }
                catch (Exception)
                {
                }
            }

            return param;
        }

        /// <summary>
        /// 加密CBC
        /// </summary>
        /// <param name="Text"></param>
        /// <returns></returns>
        public static string EncodeCBC(string Text, string sKey)
        {
            string result = string.Empty;
            if (Text != null && Text != "" && sKey != null && sKey != "")
            {
                System.Text.Encoding utf8 = System.Text.Encoding.UTF8;
                byte[] key = Convert.FromBase64String(sKey);
                byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };      //当模式为ECB时，IV无用
                //byte[] iv = utf8.GetBytes("1234567800000000");
                byte[] data = utf8.GetBytes(Text);
                byte[] str3 = Des3EncodeCBC(key, iv, data);
                result = Convert.ToBase64String(str3);
            }
            return result;

        }

        /// <summary>
        /// 解密CBC
        /// </summary>
        /// <param name="Text"></param>
        /// <returns></returns>
        public static string DecodeCBC(string Text, string sKey)
        {
            try
            {
                string result = string.Empty;
                if (Text != null && Text != "" && sKey != null && sKey != "")
                {
                    System.Text.Encoding utf8 = System.Text.Encoding.UTF8;
                    byte[] key = Convert.FromBase64String(sKey);
                    byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };      //当模式为ECB时，IV无用
                    byte[] data = Convert.FromBase64String(Text);
                    byte[] str4 = Des3DecodeCBC(key, iv, data);

                    result = utf8.GetString(str4).Replace("\0", "");
                }
                return result;
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// DES3 CBC模式加密
        /// </summary>
        /// <param name="key">密钥</param>
        /// <param name="iv">IV</param>
        /// <param name="data">明文的byte数组</param>
        /// <returns>密文的byte数组</returns>
        public static byte[] Des3EncodeCBC(byte[] key, byte[] iv, byte[] data)
        {
            //复制于MSDN
            try
            {
                // Create a MemoryStream.
                MemoryStream mStream = new MemoryStream();
                TripleDESCryptoServiceProvider tdsp = new TripleDESCryptoServiceProvider();
                tdsp.Mode = CipherMode.CBC;             //默认值
                tdsp.Padding = PaddingMode.PKCS7;       //默认值
                CryptoStream cStream = new CryptoStream(mStream,
                    tdsp.CreateEncryptor(key, iv),
                    CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] ret = mStream.ToArray();

                // Close the streams.
                cStream.Close();
                mStream.Close();

                // Return the encrypted buffer.
                return ret;
            }
            catch (CryptographicException e)
            {
                Console.WriteLine("A Cryptographic error occurred: {0}", e.Message);
                return null;
            }
        }

        /// <summary>
        /// DES3 CBC模式解密
        /// </summary>
        /// <param name="key">密钥</param>
        /// <param name="iv">IV</param>
        /// <param name="data">密文的byte数组</param>
        /// <returns>明文的byte数组</returns>
        public static byte[] Des3DecodeCBC(byte[] key, byte[] iv, byte[] data)
        {
            try
            {
                // Create a new MemoryStream using the passed 
                // array of encrypted data.
                MemoryStream msDecrypt = new MemoryStream(data);

                TripleDESCryptoServiceProvider tdsp = new TripleDESCryptoServiceProvider();
                tdsp.Mode = CipherMode.CBC;
                tdsp.Padding = PaddingMode.PKCS7;

                // Create a CryptoStream using the MemoryStream 
                // and the passed key and initialization vector (IV).
                CryptoStream csDecrypt = new CryptoStream(msDecrypt,
                    tdsp.CreateDecryptor(key, iv),
                    CryptoStreamMode.Read);

                // Create buffer to hold the decrypted data.
                byte[] fromEncrypt = new byte[data.Length];

                // Read the decrypted data out of the crypto stream
                // and place it into the temporary buffer.
                csDecrypt.Read(fromEncrypt, 0, fromEncrypt.Length);

                //Convert the buffer into a string and return it.
                return fromEncrypt;
            }
            catch (CryptographicException e)
            {
                Console.WriteLine("A Cryptographic error occurred: {0}", e.Message);
                return null;
            }
        }
        #endregion

        #region 南京弘阳定制加密
        /// <summary>
        /// 南京弘阳定制加密
        /// </summary>
        /// <param name="paramStr"></param>
        /// <returns></returns>
        public static String NJHYEncrypt(string[] paramStr)
        {
            StringBuilder sb = new StringBuilder();
            Array.Sort(paramStr, (a, b) => string.CompareOrdinal(a, b));//此方法可以比较大小写
            paramStr.ToList().ForEach(x => sb.Append(x + "^"));
            string md5Str = StrToMd5All(sb.ToString().Substring(0, sb.ToString().LastIndexOf('^'))).ToLower();
            string newStr = String.Format("{0}Companycn{1}", md5Str.Substring(0, 10), md5Str.Remove(0, 10));

            return StrToMd5All(newStr).ToLower();
        }
        #endregion

        #region 昆明金地兰亭 富士智能
        /// <summary>
        /// SHA1签名
        /// </summary>
        /// <param name="content">需要签名的内容</param>
        /// <param name="privateKey">sha1私钥</param>
        /// <param name="input_charset">编码格式</param>
        /// <returns></returns>
        public static string signForSha(string content, string privateKey, string input_charset = "utf-8")
        {
            byte[] res = Convert.FromBase64String(privateKey);
            RSACryptoServiceProvider rsaCsp = DecodeRSAPrivateKey(res);
            byte[] dataBytes = null;
            if (string.IsNullOrEmpty(input_charset))
            {
                dataBytes = Encoding.UTF8.GetBytes(content);
            }
            else
            {
                dataBytes = Encoding.GetEncoding(input_charset).GetBytes(content);
            }
            byte[] signatureBytes = rsaCsp.SignData(dataBytes, "SHA1");
            return Convert.ToBase64String(signatureBytes);
        }

        private static RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey)
        {
            byte[] MODULUS, E, D, P, Q, DP, DQ, IQ;

            // ---------  Set up stream to decode the asn.1 encoded RSA private key  ------
            MemoryStream mem = new MemoryStream(privkey);
            BinaryReader binr = new BinaryReader(mem);    //wrap Memory Stream with BinaryReader for easy reading
            byte bt = 0;
            ushort twobytes = 0;
            int elems = 0;
            try
            {
                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8130)	//data read as little endian order (actual data order for Sequence is 30 81)
                    binr.ReadByte();	//advance 1 byte
                else if (twobytes == 0x8230)
                    binr.ReadInt16();	//advance 2 bytes
                else
                    return null;

                twobytes = binr.ReadUInt16();
                if (twobytes != 0x0102)	//version number
                    return null;
                bt = binr.ReadByte();
                if (bt != 0x00)
                    return null;


                //------  all private key components are Integer sequences ----
                elems = GetIntegerSize(binr);
                MODULUS = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                E = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                D = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                P = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                Q = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                DP = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                DQ = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                IQ = binr.ReadBytes(elems);

                // ------- create RSACryptoServiceProvider instance and initialize with public key -----

                RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
                RSAParameters RSAparams = new RSAParameters();
                RSAparams.Modulus = MODULUS;
                RSAparams.Exponent = E;
                RSAparams.D = D;
                RSAparams.P = P;
                RSAparams.Q = Q;
                RSAparams.DP = DP;
                RSAparams.DQ = DQ;
                RSAparams.InverseQ = IQ;
                RSA.ImportParameters(RSAparams);
                return RSA;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally { binr.Close(); }
        }

        private static int GetIntegerSize(BinaryReader binr)
        {
            byte bt = 0;
            byte lowbyte = 0x00;
            byte highbyte = 0x00;
            int count = 0;
            bt = binr.ReadByte();
            if (bt != 0x02)		//expect integer
                return 0;
            bt = binr.ReadByte();

            if (bt == 0x81)
                count = binr.ReadByte();	// data size in next byte
            else
                if (bt == 0x82)
            {
                highbyte = binr.ReadByte(); // data size in next 2 bytes
                lowbyte = binr.ReadByte();
                byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
                count = BitConverter.ToInt32(modint, 0);
            }
            else
            {
                count = bt;     // we already have the data size
            }



            while (binr.ReadByte() == 0x00)
            {	//remove high order zeros in data
                count -= 1;
            }
            binr.BaseStream.Seek(-1, SeekOrigin.Current);		//last ReadByte wasn't a removed zero, so back up a byte
            return count;
        }
        #endregion

        #region RSAFromPkcs8 旭辉乐活城

        /// <summary>
        /// rsa签名
        /// </summary>
        /// <param name="data"></param>
        /// <param name="privateKeyStr"></param>
        /// <param name="charset"></param>
        /// <returns></returns>
        public static string RSAFromPkcs8Sign(string data, string privateKeyStr, string charset = "utf-8")
        {
            //return AlipaySignature.RSASignPriveteStr(data, privateKeyStr, charset,"RSA");
            return RSAFromPkcs8.sign(data, privateKeyStr, charset);
        }

        //public static Boolean RSAVerify(string data, string signStr, string publickKey, string charset)
        //{
        //    return RSAFromPkcs8.verify(data, signStr, publickKey, charset);
        //}

        /// <summary>    
        /// 类名：RSAFromPkcs8    
        /// 功能：RSA加密、解密、签名、验签 (支持1024位和2048位私钥)    
        /// 详细：该类对Java生成的密钥进行解密和签名以及验签专用类，不需要修改    
        /// 版本：3.0    
        /// 日期：2013-07-08    
        /// 说明：    
        /// 以下代码只是为了方便商户测试而提供的样例代码，商户可以根据自己网站的需要，按照技术文档编写,并非一定要使用该代码。    
        /// </summary>
        public sealed class RSAFromPkcs8
        {
            /**
                * RSA最大解密密文大小
                *     注意：这个和密钥长度有关系, 公式= 密钥长度 / 8
                */
            private const int MAX_DECRYPT_BLOCK = 128;

            /// <summary>    
            /// 签名    
            /// </summary>    
            /// <param name="content">待签名字符串</param>    
            /// <param name="privateKey">私钥</param>    
            /// <param name="input_charset">编码格式</param>    
            /// <returns>签名后字符串</returns>    
            public static string sign(string content, string privateKey, string input_charset)
            {
                byte[] Data = Encoding.GetEncoding(input_charset).GetBytes(content);
                RSACryptoServiceProvider rsa = DecodePemPrivateKey(privateKey);
                SHA1 sh = new SHA1CryptoServiceProvider();
                byte[] signData = rsa.SignData(Data, sh);
                return Convert.ToBase64String(signData);
            }

            ///// <summary>    
            ///// 验签    
            ///// </summary>    
            ///// <param name="content">待验签字符串</param>    
            ///// <param name="signedString">签名</param>    
            ///// <param name="publicKey">公钥</param>    
            ///// <param name="input_charset">编码格式</param>    
            ///// <returns>true(通过)，false(不通过)</returns>    
            //public static bool verify(string content, string signedString, string publicKey, string input_charset)
            //{
            //    bool result = false;
            //    byte[] Data = Encoding.GetEncoding(input_charset).GetBytes(content);
            //    byte[] data = Convert.FromBase64String(signedString);
            //    RSAParameters paraPub = ConvertFromPublicKey(publicKey);
            //    RSACryptoServiceProvider rsaPub = new RSACryptoServiceProvider();
            //    rsaPub.ImportParameters(paraPub);
            //    SHA1 sh = new SHA1CryptoServiceProvider();
            //    result = rsaPub.VerifyData(Data, sh, data);
            //    return result;
            //}

            /// <summary>    
            /// 加密    
            /// </summary>    
            /// <param name="resData">需要加密的字符串</param>    
            /// <param name="publicKey">公钥</param>    
            /// <param name="input_charset">编码格式</param>    
            /// <returns>明文</returns>    
            public static string encryptData(string resData, string publicKey, string input_charset)
            {
                byte[] DataToEncrypt = Encoding.ASCII.GetBytes(resData);
                string result = encrypt(DataToEncrypt, publicKey, input_charset);
                return result;
            }


            /// <summary>    
            /// 解密    
            /// </summary>    
            /// <param name="resData">加密字符串</param>    
            /// <param name="privateKey">私钥</param>    
            /// <param name="input_charset">编码格式</param>    
            /// <returns>明文</returns>    
            public static string decryptData(string resData, string privateKey, string input_charset)
            {
                byte[] DataToDecrypt = Convert.FromBase64String(resData);
                string result = "";
                for (int j = 0; j < DataToDecrypt.Length / MAX_DECRYPT_BLOCK; j++)
                {
                    byte[] buf = new byte[MAX_DECRYPT_BLOCK];
                    for (int i = 0; i < MAX_DECRYPT_BLOCK; i++)
                    {

                        buf[i] = DataToDecrypt[i + MAX_DECRYPT_BLOCK * j];
                    }
                    result += decrypt(buf, privateKey, input_charset);
                }
                return result;
            }

            #region 内部方法    

            private static string encrypt(byte[] data, string publicKey, string input_charset)
            {
                RSACryptoServiceProvider rsa = DecodePemPublicKey(publicKey);
                SHA1 sh = new SHA1CryptoServiceProvider();
                byte[] result = rsa.Encrypt(data, false);

                return Convert.ToBase64String(result);
            }

            private static string decrypt(byte[] data, string privateKey, string input_charset)
            {
                string result = "";

                RSACryptoServiceProvider rsa = DecodePemPrivateKey(privateKey);
                //--- Edit for testing by lzyan ---
                //RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
                //RSAParameters paraPri = ConvertFromPrivateKey(privateKey);
                //rsa.ImportParameters(paraPri);
                //--- Edit End ---

                SHA1 sh = new SHA1CryptoServiceProvider();
                byte[] source = rsa.Decrypt(data, false);
                char[] asciiChars = new char[Encoding.GetEncoding(input_charset).GetCharCount(source, 0, source.Length)];
                Encoding.GetEncoding(input_charset).GetChars(source, 0, source.Length, asciiChars, 0);
                result = new string(asciiChars);
                //result = ASCIIEncoding.ASCII.GetString(source);    
                return result;
            }

            private static RSACryptoServiceProvider DecodePemPublicKey(String pemstr)
            {
                byte[] pkcs8publickkey;
                pkcs8publickkey = Convert.FromBase64String(pemstr);
                if (pkcs8publickkey != null)
                {
                    RSACryptoServiceProvider rsa = DecodeRSAPublicKey(pkcs8publickkey);
                    return rsa;
                }
                else
                    return null;
            }

            private static RSACryptoServiceProvider DecodePemPrivateKey(String pemstr)
            {
                byte[] pkcs8privatekey;
                pkcs8privatekey = Convert.FromBase64String(pemstr);
                if (pkcs8privatekey != null)
                {
                    RSACryptoServiceProvider rsa = DecodePrivateKeyInfo(pkcs8privatekey);
                    return rsa;
                }
                else
                    return null;
            }

            private static RSACryptoServiceProvider DecodePrivateKeyInfo(byte[] pkcs8)
            {
                byte[] SeqOID = { 0x30, 0x0D, 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01, 0x05, 0x00 };
                byte[] seq = new byte[15];

                MemoryStream mem = new MemoryStream(pkcs8);
                int lenstream = (int)mem.Length;
                BinaryReader binr = new BinaryReader(mem);    //wrap Memory Stream with BinaryReader for easy reading    
                byte bt = 0;
                ushort twobytes = 0;

                try
                {
                    twobytes = binr.ReadUInt16();
                    if (twobytes == 0x8130)    //data read as little endian order (actual data order for Sequence is 30 81)    
                        binr.ReadByte();    //advance 1 byte    
                    else if (twobytes == 0x8230)
                        binr.ReadInt16();    //advance 2 bytes    
                    else
                        return null;

                    bt = binr.ReadByte();
                    if (bt != 0x02)
                        return null;

                    twobytes = binr.ReadUInt16();

                    if (twobytes != 0x0001)
                        return null;

                    seq = binr.ReadBytes(15);        //read the Sequence OID    
                    if (!CompareBytearrays(seq, SeqOID))    //make sure Sequence for OID is correct    
                        return null;

                    bt = binr.ReadByte();
                    if (bt != 0x04)    //expect an Octet string    
                        return null;

                    bt = binr.ReadByte();        //read next byte, or next 2 bytes is  0x81 or 0x82; otherwise bt is the byte count    
                    if (bt == 0x81)
                        binr.ReadByte();
                    else
                        if (bt == 0x82)
                        binr.ReadUInt16();
                    //------ at this stage, the remaining sequence should be the RSA private key    

                    byte[] rsaprivkey = binr.ReadBytes((int)(lenstream - mem.Position));
                    RSACryptoServiceProvider rsacsp = DecodeRSAPrivateKey(rsaprivkey);
                    return rsacsp;
                }

                catch (Exception)
                {
                    return null;
                }

                finally { binr.Close(); }

            }

            private static bool CompareBytearrays(byte[] a, byte[] b)
            {
                if (a.Length != b.Length)
                    return false;
                int i = 0;
                foreach (byte c in a)
                {
                    if (c != b[i])
                        return false;
                    i++;
                }
                return true;
            }


            private static RSACryptoServiceProvider DecodeRSAPublicKey(byte[] publickey)
            {
                // encoded OID sequence for  PKCS #1 rsaEncryption szOID_RSA_RSA = "1.2.840.113549.1.1.1"    
                byte[] SeqOID = { 0x30, 0x0D, 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01, 0x05, 0x00 };
                byte[] seq = new byte[15];
                // ---------  Set up stream to read the asn.1 encoded SubjectPublicKeyInfo blob  ------    
                MemoryStream mem = new MemoryStream(publickey);
                BinaryReader binr = new BinaryReader(mem);    //wrap Memory Stream with BinaryReader for easy reading    
                byte bt = 0;
                ushort twobytes = 0;

                try
                {

                    twobytes = binr.ReadUInt16();
                    if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)    
                        binr.ReadByte();    //advance 1 byte    
                    else if (twobytes == 0x8230)
                        binr.ReadInt16();   //advance 2 bytes    
                    else
                        return null;

                    seq = binr.ReadBytes(15);       //read the Sequence OID    
                    if (!CompareBytearrays(seq, SeqOID))    //make sure Sequence for OID is correct    
                        return null;

                    twobytes = binr.ReadUInt16();
                    if (twobytes == 0x8103) //data read as little endian order (actual data order for Bit String is 03 81)    
                        binr.ReadByte();    //advance 1 byte    
                    else if (twobytes == 0x8203)
                        binr.ReadInt16();   //advance 2 bytes    
                    else
                        return null;

                    bt = binr.ReadByte();
                    if (bt != 0x00)     //expect null byte next    
                        return null;

                    twobytes = binr.ReadUInt16();
                    if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)    
                        binr.ReadByte();    //advance 1 byte    
                    else if (twobytes == 0x8230)
                        binr.ReadInt16();   //advance 2 bytes    
                    else
                        return null;

                    twobytes = binr.ReadUInt16();
                    byte lowbyte = 0x00;
                    byte highbyte = 0x00;

                    if (twobytes == 0x8102) //data read as little endian order (actual data order for Integer is 02 81)    
                        lowbyte = binr.ReadByte();  // read next bytes which is bytes in modulus    
                    else if (twobytes == 0x8202)
                    {
                        highbyte = binr.ReadByte(); //advance 2 bytes    
                        lowbyte = binr.ReadByte();
                    }
                    else
                        return null;
                    byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };   //reverse byte order since asn.1 key uses big endian order    
                    int modsize = BitConverter.ToInt32(modint, 0);

                    byte firstbyte = binr.ReadByte();
                    binr.BaseStream.Seek(-1, SeekOrigin.Current);

                    if (firstbyte == 0x00)
                    {   //if first byte (highest order) of modulus is zero, don't include it    
                        binr.ReadByte();    //skip this null byte    
                        modsize -= 1;   //reduce modulus buffer size by 1    
                    }

                    byte[] modulus = binr.ReadBytes(modsize);   //read the modulus bytes    

                    if (binr.ReadByte() != 0x02)            //expect an Integer for the exponent data    
                        return null;
                    int expbytes = (int)binr.ReadByte();        // should only need one byte for actual exponent data (for all useful values)    
                    byte[] exponent = binr.ReadBytes(expbytes);

                    // ------- create RSACryptoServiceProvider instance and initialize with public key -----    
                    RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
                    RSAParameters RSAKeyInfo = new RSAParameters();
                    RSAKeyInfo.Modulus = modulus;
                    RSAKeyInfo.Exponent = exponent;
                    RSA.ImportParameters(RSAKeyInfo);
                    return RSA;
                }
                catch (Exception)
                {
                    return null;
                }

                finally { binr.Close(); }

            }

            //private static RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey)
            //{
            //    byte[] MODULUS, E, D, P, Q, DP, DQ, IQ;

            //    // ---------  Set up stream to decode the asn.1 encoded RSA private key  ------    
            //    MemoryStream mem = new MemoryStream(privkey);
            //    BinaryReader binr = new BinaryReader(mem);    //wrap Memory Stream with BinaryReader for easy reading    
            //    byte bt = 0;
            //    ushort twobytes = 0;
            //    int elems = 0;
            //    try
            //    {
            //        twobytes = binr.ReadUInt16();
            //        if (twobytes == 0x8130)    //data read as little endian order (actual data order for Sequence is 30 81)    
            //            binr.ReadByte();    //advance 1 byte    
            //        else if (twobytes == 0x8230)
            //            binr.ReadInt16();    //advance 2 bytes    
            //        else
            //            return null;

            //        twobytes = binr.ReadUInt16();
            //        if (twobytes != 0x0102)    //version number    
            //            return null;
            //        bt = binr.ReadByte();
            //        if (bt != 0x00)
            //            return null;


            //        //------  all private key components are Integer sequences ----    
            //        elems = GetIntegerSize(binr);
            //        MODULUS = binr.ReadBytes(elems);

            //        elems = GetIntegerSize(binr);
            //        E = binr.ReadBytes(elems);

            //        elems = GetIntegerSize(binr);
            //        D = binr.ReadBytes(elems);

            //        elems = GetIntegerSize(binr);
            //        P = binr.ReadBytes(elems);

            //        elems = GetIntegerSize(binr);
            //        Q = binr.ReadBytes(elems);

            //        elems = GetIntegerSize(binr);
            //        DP = binr.ReadBytes(elems);

            //        elems = GetIntegerSize(binr);
            //        DQ = binr.ReadBytes(elems);

            //        elems = GetIntegerSize(binr);
            //        IQ = binr.ReadBytes(elems);

            //        // ------- create RSACryptoServiceProvider instance and initialize with public key -----    
            //        RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
            //        RSAParameters RSAparams = new RSAParameters();
            //        RSAparams.Modulus = MODULUS;
            //        RSAparams.Exponent = E;
            //        RSAparams.D = D;
            //        RSAparams.P = P;
            //        RSAparams.Q = Q;
            //        RSAparams.DP = DP;
            //        RSAparams.DQ = DQ;
            //        RSAparams.InverseQ = IQ;
            //        RSA.ImportParameters(RSAparams);
            //        return RSA;
            //    }
            //    catch (Exception)
            //    {
            //        return null;
            //    }
            //    finally { binr.Close(); }
            //}

            //private static int GetIntegerSize(BinaryReader binr)
            //{
            //    byte bt = 0;
            //    byte lowbyte = 0x00;
            //    byte highbyte = 0x00;
            //    int count = 0;
            //    bt = binr.ReadByte();
            //    if (bt != 0x02)        //expect integer    
            //        return 0;
            //    bt = binr.ReadByte();

            //    if (bt == 0x81)
            //        count = binr.ReadByte();    // data size in next byte    
            //    else
            //        if (bt == 0x82)
            //    {
            //        highbyte = binr.ReadByte();    // data size in next 2 bytes    
            //        lowbyte = binr.ReadByte();
            //        byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
            //        count = BitConverter.ToInt32(modint, 0);
            //    }
            //    else
            //    {
            //        count = bt;        // we already have the data size    
            //    }



            //    while (binr.ReadByte() == 0x00)
            //    {    //remove high order zeros in data    
            //        count -= 1;
            //    }
            //    binr.BaseStream.Seek(-1, SeekOrigin.Current);        //last ReadByte wasn't a removed zero, so back up a byte    
            //    return count;
            //}

            #endregion

            //#region 解析.net 生成的Pem    
            //private static RSAParameters ConvertFromPublicKey(string pemFileConent)
            //{

            //    if (string.IsNullOrEmpty(pemFileConent))
            //    {
            //        throw new ArgumentNullException("pemFileConent", "This arg cann't be empty.");
            //    }
            //    pemFileConent = pemFileConent.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("-----END PUBLIC KEY-----", "").Replace("\n", "").Replace("\r", "");
            //    byte[] keyData = Convert.FromBase64String(pemFileConent);
            //    bool keySize1024 = (keyData.Length == 162);
            //    bool keySize2048 = (keyData.Length == 294);
            //    if (!(keySize1024 || keySize2048))
            //    {
            //        throw new ArgumentException("pem file content is incorrect, Only support the key size is 1024 or 2048");
            //    }
            //    byte[] pemModulus = (keySize1024 ? new byte[128] : new byte[256]);
            //    byte[] pemPublicExponent = new byte[3];
            //    Array.Copy(keyData, (keySize1024 ? 29 : 33), pemModulus, 0, (keySize1024 ? 128 : 256));
            //    Array.Copy(keyData, (keySize1024 ? 159 : 291), pemPublicExponent, 0, 3);
            //    RSAParameters para = new RSAParameters();
            //    para.Modulus = pemModulus;
            //    para.Exponent = pemPublicExponent;
            //    return para;
            //}

            ///// <summary>  
            ///// 将pem格式私钥(1024 or 2048)转换为RSAParameters  
            ///// </summary>  
            ///// <param name="pemFileConent">pem私钥内容</param>  
            ///// <returns>转换得到的RSAParamenters</returns>  
            //private static RSAParameters ConvertFromPrivateKey(string pemFileConent)
            //{
            //    if (string.IsNullOrEmpty(pemFileConent))
            //    {
            //        throw new ArgumentNullException("pemFileConent", "This arg cann't be empty.");
            //    }
            //    pemFileConent = pemFileConent.Replace("-----BEGIN RSA PRIVATE KEY-----", "").Replace("-----END RSA PRIVATE KEY-----", "").Replace("\n", "").Replace("\r", "");
            //    byte[] keyData = Convert.FromBase64String(pemFileConent);

            //    bool keySize1024 = (keyData.Length == 609 || keyData.Length == 610);
            //    bool keySize2048 = (keyData.Length == 1190 || keyData.Length == 1192);

            //    if (!(keySize1024 || keySize2048))
            //    {
            //        throw new ArgumentException("pem file content is incorrect, Only support the key size is 1024 or 2048");
            //    }

            //    int index = (keySize1024 ? 11 : 12);
            //    byte[] pemModulus = (keySize1024 ? new byte[128] : new byte[256]);
            //    Array.Copy(keyData, index, pemModulus, 0, pemModulus.Length);

            //    index += pemModulus.Length;
            //    index += 2;
            //    byte[] pemPublicExponent = new byte[3];
            //    Array.Copy(keyData, index, pemPublicExponent, 0, 3);

            //    index += 3;
            //    index += 4;
            //    if ((int)keyData[index] == 0)
            //    {
            //        index++;
            //    }
            //    byte[] pemPrivateExponent = (keySize1024 ? new byte[128] : new byte[256]);
            //    Array.Copy(keyData, index, pemPrivateExponent, 0, pemPrivateExponent.Length);

            //    index += pemPrivateExponent.Length;
            //    index += (keySize1024 ? ((int)keyData[index + 1] == 64 ? 2 : 3) : ((int)keyData[index + 2] == 128 ? 3 : 4));
            //    byte[] pemPrime1 = (keySize1024 ? new byte[64] : new byte[128]);
            //    Array.Copy(keyData, index, pemPrime1, 0, pemPrime1.Length);

            //    index += pemPrime1.Length;
            //    index += (keySize1024 ? ((int)keyData[index + 1] == 64 ? 2 : 3) : ((int)keyData[index + 2] == 128 ? 3 : 4));
            //    byte[] pemPrime2 = (keySize1024 ? new byte[64] : new byte[128]);
            //    Array.Copy(keyData, index, pemPrime2, 0, pemPrime2.Length);

            //    index += pemPrime2.Length;
            //    index += (keySize1024 ? ((int)keyData[index + 1] == 64 ? 2 : 3) : ((int)keyData[index + 2] == 128 ? 3 : 4));
            //    byte[] pemExponent1 = (keySize1024 ? new byte[64] : new byte[128]);
            //    Array.Copy(keyData, index, pemExponent1, 0, pemExponent1.Length);

            //    index += pemExponent1.Length;
            //    index += (keySize1024 ? ((int)keyData[index + 1] == 64 ? 2 : 3) : ((int)keyData[index + 2] == 128 ? 3 : 4));
            //    byte[] pemExponent2 = (keySize1024 ? new byte[64] : new byte[128]);
            //    Array.Copy(keyData, index, pemExponent2, 0, pemExponent2.Length);

            //    index += pemExponent2.Length;
            //    index += (keySize1024 ? ((int)keyData[index + 1] == 64 ? 2 : 3) : ((int)keyData[index + 2] == 128 ? 3 : 4));
            //    byte[] pemCoefficient = (keySize1024 ? new byte[64] : new byte[128]);
            //    Array.Copy(keyData, index, pemCoefficient, 0, pemCoefficient.Length);

            //    RSAParameters para = new RSAParameters();
            //    para.Modulus = pemModulus;
            //    para.Exponent = pemPublicExponent;
            //    para.D = pemPrivateExponent;
            //    para.P = pemPrime1;
            //    para.Q = pemPrime2;
            //    para.DP = pemExponent1;
            //    para.DQ = pemExponent2;
            //    para.InverseQ = pemCoefficient;
            //    return para;
            //}
            //#endregion

            ////extract valid content from PEM file
            //public static string extractFromPemFile(string filePath)
            //{
            //    string result = "";
            //    string COMMENT_BEGIN_FLAG = "-----";
            //    //=============
            //    //从头到尾以流的方式读出文本文件, 该方法会一行一行读出文本
            //    using (System.IO.StreamReader sr = new System.IO.StreamReader(filePath, Encoding.UTF8))
            //    {
            //        string str;
            //        StringBuilder sb = new StringBuilder();
            //        while ((str = sr.ReadLine()) != null)
            //        {
            //            if (!str.StartsWith(COMMENT_BEGIN_FLAG))
            //            {
            //                sb.Append(str);
            //            }
            //        }
            //        result = sb.ToString();
            //    }
            //    return result;
            //}

            ////extract valid content from PEM format string
            //public static string extractFromPemFormat(string input)
            //{
            //    string result = "";
            //    string COMMENT_BEGIN_FLAG = "-----";
            //    string[] splitFlagArray = { "\r", "\n" };
            //    string[] itemArray = input.Split(splitFlagArray, StringSplitOptions.RemoveEmptyEntries);
            //    StringBuilder sb = new StringBuilder();
            //    foreach (string item in itemArray)
            //    {
            //        if (!item.StartsWith(COMMENT_BEGIN_FLAG))
            //        {
            //            sb.Append(item);
            //        }
            //    }
            //    result = sb.ToString();
            //    return result;
            //}
        }
        #endregion

        #region RSA加密，BCD输出

        public static string RsAEncryptReturnBCD(string pubilckey, string plaintext)
        {
            using (RSACryptoServiceProvider RSACryptography = new RSACryptoServiceProvider())
            {
                Byte[] PlaintextData = System.Text.Encoding.UTF8.GetBytes(plaintext);
                int MaxBlockSize = 117;    //加密块最大长度限制
                RSACryptography.FromXmlString(pubilckey);
                if (PlaintextData.Length <= MaxBlockSize)
                {
                    return bcdToString(RSACryptography.Encrypt(PlaintextData, false));

                }

                using (MemoryStream PlaiStream = new MemoryStream(PlaintextData))
                using (MemoryStream CrypStream = new MemoryStream())
                {
                    Byte[] Buffer = new Byte[MaxBlockSize];
                    int BlockSize = PlaiStream.Read(Buffer, 0, MaxBlockSize);

                    while (BlockSize > 0)
                    {
                        Byte[] ToEncrypt = new Byte[BlockSize];
                        Array.Copy(Buffer, 0, ToEncrypt, 0, BlockSize);

                        Byte[] Cryptograph = RSACryptography.Encrypt(ToEncrypt, false);
                        CrypStream.Write(Cryptograph, 0, Cryptograph.Length);

                        BlockSize = PlaiStream.Read(Buffer, 0, MaxBlockSize);
                    }
                    return bcdToString(CrypStream.ToArray());
                }
            }
        }

        public static string bcdToString(byte[] bytes)
        {
            try
            {
                char[] temp = new char[bytes.Length * 2];
                char val = new char();

                for (int i = 0; i < bytes.Length; i++)
                {
                    val = (char)(((bytes[i] & 0xf0) >> 4) & 0x0f);
                    temp[i * 2] = (char)(val > 9 ? val + 'A' - 10 : val + '0');

                    val = (char)(bytes[i] & 0x0f);
                    temp[i * 2 + 1] = (char)(val > 9 ? val + 'A' - 10 : val + '0');
                }

                byte[] arrb = new byte[temp.Length];
                for (int i = 0; i < temp.Length; i++)
                {
                    arrb[i] = (byte)temp[i];
                }

                return Encoding.UTF8.GetString(arrb);
            }
            catch { return null; }
        }

        #endregion


        public static string EncryptionRSA(string context,  string  privateKey)
        {
            RsaKeyParameters privateKeyParam = (RsaKeyParameters)PrivateKeyFactory.CreateKey(Convert.FromBase64String(privateKey));
            ISigner signer = SignerUtilities.GetSigner("MD5withRSA");
            signer.Init(true, privateKeyParam);
            var dataByte = Encoding.GetEncoding("UTF-8").GetBytes(context);
            signer.BlockUpdate(dataByte, 0, dataByte.Length);
            return Convert.ToBase64String(signer.GenerateSignature());
        }
    }
}
