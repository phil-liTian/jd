using Mc.Shared.Tools.DataConvertHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Test
{
    class Program
    {
        static string appid = "5f109247df5847ba8f8630a5a79b0e75";

        static string PrivateKey = "a06f4942e1614f8db4a4d2837ab670bf";

        static string Ticket = "93dfe98244f140859f7eef916273c303";

        static string PostUrl = "http://oauth.mp-t.mallcoo.cn/api/Authorize/GetTokenAndUser/";

        static void Main(string[] args)
        {
            BsonSerializeHandler bsh = new BsonSerializeHandler();
            byte[] data = DesEncrypt(bsh.Serialize(new APIParameters<string>() { TimeStamp = "20151014093605", Data = Ticket }), PrivateKey);

            HttpClient client = new HttpClient();
            ByteArrayContent content = new ByteArrayContent(data);
            //client.BaseAddress = new Uri("http://localhost:29268/");
            //client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/bytes");
            content.Headers.Add("appid", appid);
            content.Headers.ContentLength = data.Length;


            var _result = client.PostAsync(PostUrl, content);

            _result.Result.EnsureSuccessStatusCode();

            HttpResponseMessage response = _result.Result;

            var rdata = response.Content.ReadAsByteArrayAsync().Result;

            byte[] bytes = DesDecrypt(rdata, PrivateKey);
            Result<UserModel> result = bsh.Deserialize<Result<UserModel>>(bytes);

            Console.WriteLine("AppId: " + result.AppId);
            Console.WriteLine("Code: " + result.Code);
            Console.WriteLine("Message: " + result.Message);
            Console.WriteLine("TimeStamp: " + result.TimeStamp);
            if (result.Data != null)
            {
                Console.WriteLine("Data.OpenId: " + result.Data.OpenId);
                Console.WriteLine("Data.Token: " + result.Data.Token);
                Console.WriteLine("Data.NickName: " + result.Data.NickName);
                Console.WriteLine("Data.City: " + result.Data.City);
                Console.WriteLine("Data.Avatar: " + result.Data.Avatar);
            }

            Console.Read();
        }

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="value">要加密的字符串。</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>以Base64格式返回的加密字符串。</returns>
        public static byte[] DesEncrypt(byte[] value, string key)
        {
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] keyByteArray = new byte[8];

                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);

                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }

                des.Key = keyByteArray;
                des.IV = keyByteArray;
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    cs.Write(value, 0, value.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                value = ms.ToArray();
                ms.Close();
                return value;
            }
        }

        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="value">要解密的以Base64</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>已解密的字符串。</returns>
        public static byte[] DesDecrypt(byte[] value, string key)
        {
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] keyByteArray = new byte[8];

                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);

                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }

                des.Key = keyByteArray;
                des.IV = keyByteArray;
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    cs.Write(value, 0, value.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                value = ms.ToArray();
                ms.Close();
                return value;
            }
        }
    }
}
