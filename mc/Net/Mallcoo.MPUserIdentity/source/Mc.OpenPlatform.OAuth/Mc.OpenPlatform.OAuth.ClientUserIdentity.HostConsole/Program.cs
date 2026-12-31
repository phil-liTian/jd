using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostConsole
{
    class Program
    {
        static string appid = "9f022e2903fd45ad84a3413dd07d4ab0";
        static string PrivateKey = "98aadd468952449f8ef5a3d4ef3efb61";
        static string Ticket = "6042a817fada4c73a27503be97f3cc9f";
        static string Token = "0b02f2de28814f4894682c50831952bb";
        //static string PostUrl = "http://localhost:34589/api/Authorize/GetTokenAndUser/";
        static string PostUrl = "http://oauth.m-t.mallcoo.cn/api/Authorize/GetUser/";
        static void Main(string[] args)
        {
            string avatar = "sp_mall/c3/8b/6b/b3-3a15-4e08-a74e-cd69e910acfe.jpg";

            var avatar1 = Mc.Web.Util.ImageUtility.GetPhotoByUrl(avatar, 200, 200, Web.Util.PhotoResizeTypeEnum.Scaling);
            var avatar2 = Mc.Web.Util.ImageUtility.GetPhotoUrl(avatar);
            var avatar3 = Mc.Web.Util.ImageUtility.GetPhotoUrl("sp_mall", avatar);
            var avatar4 = Mc.Web.Util.ImageUtility.GetPhotoUrl("sp_mall", avatar, 200,200, Web.Util.PhotoResizeTypeEnum.Scaling, Web.Util.WatermarkTypeEnum.BottomRight, 80);

            var a = DesEncrypt2("general", PrivateKey);
            var b = DesDecrypt2(a, PrivateKey);

            IDataSerializer iSerializer = SerializerFactory.Create(SerializerType.NewtonsoftJson);
            // byte[] data = DesEncrypt(iSerializer.Serialize(new APIParameters<string>() { TimeStamp = DateTime.Now.ToString("yyyyMMddHHmmss"), Data = Ticket }), PrivateKey);
            //byte[] data = DesEncrypt(iSerializer.Serialize(new APIParameters<string>() { TimeStamp = DateTime.Now.ToString("yyyyMMddHHmmss"), Data = Token }), PrivateKey);

            var data = DesEncrypt2(Newtonsoft.Json.JsonConvert.SerializeObject(new APIParameters<string>() { TimeStamp = DateTime.Now.ToString("yyyyMMddHHmmss"), Data = Ticket }), PrivateKey);

            HttpClient client = new HttpClient();
            //ByteArrayContent content = new ByteArrayContent(data);
            StringContent content = new StringContent(data);
            PostUrl = PostUrl + "?appid=" + appid;
            //content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/bytes");     
            content.Headers.ContentLength = data.Length;
            var _result = client.PostAsync(PostUrl, content);
            _result.Result.EnsureSuccessStatusCode();
            HttpResponseMessage response = _result.Result;

            //byte[] rdata = response.Content.ReadAsByteArrayAsync().Result;
            var rdata = response.Content.ReadAsStringAsync().Result;
            //byte[] bytes = DesDecrypt(rdata, PrivateKey);
            var bytes = DesDecrypt2(rdata, PrivateKey);

            //Result<UserModel> result = iSerializer.Deserialize<Result<UserModel>>(bytes);
            Result<UserModel> result = Newtonsoft.Json.JsonConvert.DeserializeObject<Result<UserModel>>(bytes);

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

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="value">要加密的数据。</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>返回的加密字符串</returns>
        public static string DesEncrypt2(string value, string key)
        {
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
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

                byte[] inputByteArray = Encoding.GetEncoding("UTF-8").GetBytes(value);

                MemoryStream ms = new MemoryStream();
                using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }

                StringBuilder ret = new StringBuilder();
                foreach (byte b in ms.ToArray())
                {
                    ret.AppendFormat("{0:X2}", b);
                }
                ms.Close();
                return ret.ToString();
            }
        }

        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="value">需要解密的数据</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>已解密的的数据。</returns>
        public static string DesDecrypt2(string value, string key)
        {
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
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

                byte[] inputByteArray = new byte[value.Length / 2];
                for (int x = 0; x < value.Length / 2; x++)
                {
                    int i = (Convert.ToInt32(value.Substring(x * 2, 2), 16));
                    inputByteArray[x] = (byte)i;
                }

                MemoryStream ms = new MemoryStream();
                using (CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                StringBuilder ret = new StringBuilder();
                value = Encoding.Default.GetString(ms.ToArray());
                ms.Close();
                return value;
            }
        }
    }
}
