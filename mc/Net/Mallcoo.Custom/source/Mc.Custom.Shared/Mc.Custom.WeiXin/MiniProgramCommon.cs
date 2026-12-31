using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Senparc.Weixin.WxOpen.AdvancedAPIs.Sns;

namespace Mc.Custom.WeiXin
{
    public static class MiniProgramCommon
    {
        public static readonly string AppInfoConfigKey = "MiniProgram_AppInfo_WXCardBag";
        public static async Task<JsCode2JsonResult> GetMiniProgramOpenID(MiniProgramAppInfo appInfo, string code)
        {
            return await SnsApi.JsCode2JsonAsync(appInfo.AppID, appInfo.AppSecret, code);
        }

        /// <summary>
        /// AES解密encryptedDataStr
        /// </summary>
        /// <param name="encryptedDataStr"></param>
        /// <param name="session_key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string AES_decrypt(string encryptedDataStr, string session_key, string iv)
        {
            RijndaelManaged rijalg = new RijndaelManaged();
            //-----------------      
            //设置 cipher 格式 AES-128-CBC      

            rijalg.KeySize = 128;

            rijalg.Padding = PaddingMode.PKCS7;
            rijalg.Mode = CipherMode.CBC;

            rijalg.Key = Convert.FromBase64String(session_key);
            rijalg.IV = Convert.FromBase64String(iv);


            byte[] encryptedData = Convert.FromBase64String(encryptedDataStr);
            //解密      
            ICryptoTransform decryptor = rijalg.CreateDecryptor(rijalg.Key, rijalg.IV);

            string result;

            using (MemoryStream msDecrypt = new MemoryStream(encryptedData))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {

                        result = srDecrypt.ReadToEnd();
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 获取RedisKey的Token
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static string GetRedisToken(long mallID, string openId)
        {
            return $"{mallID}_MiniProgramOpenId_{openId}";
        }
    }
    public class MiniProgramAppInfo
    {
        public string AppID { get; set; }
        public string AppSecret { get; set; }
    }
}
