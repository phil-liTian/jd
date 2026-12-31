using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Mc.Park.ThirdParty.Util
{
    public static class SignCreateUtils
    {
        private const string FIELD_SIGN = "sign";
        public const string MD5 = "MD5";
        public const string RSA = "RSA";
        //public const string DES = "DES";
        private const string IV_PARAMETER = "12345678";
        private const string CIPHER_ALGORITHM = "DES/CBC/PKCS5Padding";

        public static Tuple<string, string> CreateSign(SortedDictionary<string, object> parameters, string partnerKey, string signType)
        {
            if (string.IsNullOrEmpty(signType))
            {
                signType = MD5;
            }

            parameters.Remove(FIELD_SIGN);
            StringBuilder tempStr = new StringBuilder();
            List<string> keys = new List<string>(parameters.Keys);
            keys.Sort();

            foreach (string key in keys)
            {
                object valObj = parameters[key];
                if (valObj != null && !string.IsNullOrEmpty(valObj.ToString()))
                {
                    tempStr.Append(key).Append("=").Append(valObj.ToString());
                }
            }

            if (MD5.Equals(signType))
            {
                var res = MD5Encrypt(tempStr.ToString()).ToLower();
                return new Tuple<string, string>(res, tempStr.ToString());
            }
            else
            {
                var res = ComputeHmacSha256(tempStr.ToString(), partnerKey);
                return new Tuple<string, string>(res, tempStr.ToString());
            }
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

        private static string ComputeHmacSha256(string message, string secret)
        {
            secret = secret ?? "";
            var encoding = new System.Text.UTF8Encoding();
            byte[] keyByte = encoding.GetBytes(secret);
            byte[] messageBytes = encoding.GetBytes(message);
            using (var hmacsha256 = new HMACSHA256(keyByte))
            {
                byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);
                string hmacDigest = BitConverter.ToString(hashmessage).Replace("-", "").ToLower();
                return hmacDigest;
            }
        }

        public static string Encrypt(string password, string data)
        {
            if (password != null && password.Length >= 8)
            {
                if (data == null)
                {
                    return null;
                }
                else
                {
                    try
                    {
                        string key = password;
                        DESCryptoServiceProvider provider = new DESCryptoServiceProvider();
                        provider.Key = Encoding.ASCII.GetBytes(key.Substring(0, 8));
                        provider.IV = Encoding.ASCII.GetBytes(IV_PARAMETER);
                        byte[] bytes = Encoding.GetEncoding("UTF-8").GetBytes(data);
                        System.IO.MemoryStream stream = new System.IO.MemoryStream();
                        CryptoStream stream2 = new CryptoStream(stream,
                        provider.CreateEncryptor(), CryptoStreamMode.Write);
                        stream2.Write(bytes, 0, bytes.Length);
                        stream2.FlushFinalBlock();
                        var a = Convert.ToBase64String(stream.ToArray());
                        stream.Close();
                        return a;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.StackTrace);
                        return data;
                    }
                }
            }
            else
            {
                throw new Exception("加密失败，key不能小于8位");
            }
        }

        public static Tuple<string, string> CreateEncryptSign(SortedDictionary<string, object> parameters, string partnerKey)
        {
            var res = CreateSign(parameters, partnerKey, RSA);
            string sign = res.Item1;
            string encryptSign = Encrypt(partnerKey, sign);
            return new Tuple<string, string>(encryptSign, res.Item2);
        }
    }
}
