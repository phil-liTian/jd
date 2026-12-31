using Mc.PayCenter.SDK.PayUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public static class JdNoSecSignUtil
    {

        public static string[] IGNORE = { "sign_type", "sign_data", "encrypt_type", "encrypt_data", "salt" };

        /// <summary>
        /// 数据签名
        /// </summary>
        /// <param name="dic">请求数据</param>
        /// <param name="algorithm">签名方式 SHA，SHA-256</param>
        /// <param name="salt">签名秘钥</param>
        /// <returns>签名后数据</returns>
        public static string MakeSign(string algorithm, string salt, SortedDictionary<string, string> dic)
        {
            string linkString = map2LinkString(dic);
            string data = linkString + salt;
            //Console.WriteLine(data);
            return digestData(data, algorithm);
        }


        /// <summary>
        /// 数据签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="algorithm"></param>
        /// <param name="salt"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string MakeSign<T>(string algorithm, string salt, JdNoSecRequestModel<T> request) where T : IJdRequestData, new()
        {
            var signDataDic = TypeInfoUtil.GetRequestStringSignSortedDictionary(request);
            string linkString = map2LinkString(signDataDic);
            string data = linkString + salt;
            //Console.WriteLine(data);
            return digestData(data, algorithm);
        }



        private static string digestData(string data, string algorithm)
        {
            byte[] cryByte = null;
            byte[] sourceByte = Encoding.UTF8.GetBytes(data);
            if ("".Equals(algorithm) || null == algorithm)
            {
                return "";
            }
            if ("SHA".Equals(algorithm))
            {
                cryByte = digestSHA(sourceByte);
            }
            else if ("SHA-256".Equals(algorithm) || "SHA256".Equals(algorithm))
            {
                cryByte = digestSHA256(sourceByte);
            }
            return byteToHexStr(cryByte);
        }

        //SHA签名加密
        private static byte[] digestSHA(byte[] sourceByte)
        {
            SHA1 sha = new SHA1CryptoServiceProvider();
            byte[] cryByte = sha.ComputeHash(sourceByte);
            return cryByte;
        }

        //SHA-256签名加密
        private static byte[] digestSHA256(byte[] sourceByte)
        {
            SHA256 sha256 = new SHA256CryptoServiceProvider();
            byte[] cryByte = sha256.ComputeHash(sourceByte);
            return cryByte;
        }

        //将数组转换成16进制字符串
        private static string byteToHexStr(byte[] bytes)
        {
            string returnStr = "";
            if (bytes != null)
            {
                for (int i = 0; i < bytes.Length; i++)
                {
                    returnStr += bytes[i].ToString("X2");
                }
            }
            return returnStr;
        }
        /// <summary>
        /// 拼装需要签名数据的字符串
        /// 签名数据要求根据属性升序排序组合字符串如a=xx&b=xx&c=xx,SortedDictionary默认是根据key进行升序排序的数据集合,直接遍历取数据拼装
        /// </summary>
        /// <param name="dic">请求数据</param>
        /// <returns>拼装后的字符串</returns>
        public static string map2LinkString(SortedDictionary<string, string> dic)
        {
            bool isFirst = true;
            string link = "";
            foreach (KeyValuePair<string, string> kv in dic)
            {
                bool falg = false;
                for (int i = 0; i < IGNORE.Length; i++)
                {
                    if (IGNORE[i].Equals(kv.Key))
                    {
                        falg = true;
                        break;
                    }
                }
                if (falg || null == kv.Value || "" == kv.Value)
                {
                    continue;
                }
                if (!isFirst)
                {
                    link += "&";
                }
                link += kv.Key + "=" + kv.Value;
                if (isFirst)
                {
                    isFirst = false;
                }
            }
            return link;
        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="signStr">原签名</param>
        /// <param name="dic">返回数据</param>
        /// <param name="algorithm">签名类型 SHA SHA-256</param>
        /// <param name="salt">签名秘钥</param>
        /// <returns>true 验证成功，false 验证失败</returns>


        public static bool Verify(string signStr, string algorithm, string salt, JdNoSecTradeResult traderesult)
        {
            var signDataDic = TypeInfoUtil.GetRequestStringSignSortedDictionary(traderesult);

            if ("".Equals(signStr) || null == signStr || null == signDataDic || signDataDic.Count == 0)
            {
                return false;
            }
            string newsign = MakeSign(algorithm, salt, signDataDic);
            return signStr.Equals(newsign);
        }
    }
}
