using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ClientApp.WebSite.Util
{
    public class SdkKit
    {
        /// <summary>
        /// 猫酷开放平台接口
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="jsonBody">根据各个接口不同传入不同的DTO对象(json格式)</param>
        /// <returns></returns>
        //public static string post(string url, string jsonBody)
        //{
        //    ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
        //    //时间戳
        //    var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        //    //待加密字符串（顺序必须一致，大小写必须相同）
        //    var encryptString = "{publicKey:" + SdkSetting.PublicKey + ",timeStamp:" + timeStamp + ",data:" + jsonBody + ",privateKey:" + SdkSetting.PrivateKey + "}";
        //    //生成[签名字符串](使用MD516位加密)
        //    string sign = MD5EncryptTo16(encryptString);
        //    using (WebClient webClient = new WebClient())
        //    {
        //        webClient.Headers.Add("AppID", SdkSetting.AppID);
        //        webClient.Headers.Add("PublicKey", SdkSetting.PublicKey);
        //        webClient.Headers.Add("TimeStamp", timeStamp);
        //        webClient.Headers.Add("sign", sign);
        //        webClient.Headers.Add("Content-Type", "application/json; charset=utf-8");
        //        byte[] postData = Encoding.UTF8.GetBytes(jsonBody);
        //        byte[] responseData = webClient.UploadData(url, "POST", postData);//得到返回字符流  
        //        string srcString = Encoding.UTF8.GetString(responseData);
        //        return srcString;
        //    }
        //}

        /// <summary>  
        /// MD5加密（16位）  
        /// </summary>  
        /// <param name="EncryptString">需要加密的字符串</param>  
        /// <returns></returns>
        public static string MD5EncryptTo16(string EncryptString)
        {
            string tt = MD5Encrypt(EncryptString);
            if (tt == "" || tt.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return tt.Substring(8, 16);
            }
        }

        /// <summary>
        /// md5加密
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string MD5Encrypt(string message)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] result = Encoding.Default.GetBytes(message);
            byte[] outStr = md5.ComputeHash(result);
            string md5string = BitConverter.ToString(outStr).Replace("-", "");
            return md5string;
        }

        private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }

        /// <summary>
        /// 从ERP获取Memberid
        /// </summary>
        /// <returns></returns>
        public static SdkResult<string> GetMemberIdFromERp(string token)
        {
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
            //时间戳
            var timeStamp = GetUnixDateTimeBeijing(DateTime.Now) / 1000;
            //var requset = new { Token = token, mallNo = SdkSetting.mallNo };
            var requset = "[{\"token\":\"" + token + "\"},{\"mallNo\":\"" + SdkSetting.mallNo + "\"}]";
            //string json = "["+JsonConvert.SerializeObject(requset)+"]";
            //待加密字符串（顺序必须一致，大小写必须相同）
            //action=code&appkey=0af22fec89d2f1b194f5f270c21a3692&ts=1493102438&body=[{"abc":1},{"ddd":2},{"ccc":"mock"}]&a89e4bdde7db0fc83001bb072a6d48bf
            var encryptString = string.Format("action={0}&appkey={1}&ts={2}&body={3}&{4}"
                , "erp_member_code", SdkSetting.appkey, timeStamp, requset, SdkSetting.secret);
            //生成[签名字符串]
            string sign = MD5Encrypt(encryptString).ToUpper();//这里需要变成大写
            using (WebClient webClient = new WebClient())
            {
                string url = string.Format("{0}?action={4}&appkey={1}&ts={2}&sign={3}"
                    , SdkSetting.url, SdkSetting.appkey, timeStamp, sign, "erp_member_code");
                webClient.Headers.Add("Content-Type", "application/json; charset=utf-8");
                byte[] postData = Encoding.UTF8.GetBytes(requset);
                byte[] responseData = null;
                try
                {
                    responseData = webClient.UploadData(url, "POST", postData);//得到返回字符流  

                    string srcString = Encoding.UTF8.GetString(responseData);
                    if (!string.IsNullOrEmpty(srcString))
                    {
                        return JsonConvert.DeserializeObject<SdkResult<string>>(srcString);
                    }
                    else
                    {
                        return new SdkResult<string>()
                        {
                            code = -1,
                            message = "取memberid超时"
                        };
                    }
                }
                catch (Exception ex)
                {
                    return new SdkResult<string>()
                    {
                        code = -1,
                        message = ex.Message
                    };
                }
            }
        }

        public static string GetToken()
        {
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
            //时间戳
            //var timeStamp = DateTime.Now.Ticks/ 1000000000;
            //var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var timeStamp = GetUnixDateTimeBeijing(DateTime.Now) / 1000;
            string mallNo = "0301A404";//0402D101
            //待加密字符串（顺序必须一致，大小写必须相同）
            var encryptString = string.Format("{0}mallNo={1}r=WeixinToken/default/wechattokents={2}"
                , "ddf#@4$5fkghvm3d", mallNo, timeStamp);

            //生成[签名字符串](使用MD516位加密)
            string sign = MD5Encrypt(encryptString);

            string remoteurl = "http://test.mixcapp.com/admin/wechat/index.php";

            var requset = new { ts = timeStamp, key = sign, mallNo = mallNo };
            string json = JsonConvert.SerializeObject(requset);

            using (WebClient webClient = new WebClient())
            {

                string url = string.Format("{0}?mallNo={3}&r=WeixinToken/default/wechattoken&ts={1}&key={2}"
                    , remoteurl
                    , timeStamp, sign, mallNo);
                webClient.Headers.Add("Content-Type", "application/json; charset=utf-8");
                byte[] postData = Encoding.UTF8.GetBytes("");
                byte[] responseData = webClient.UploadData(url, "POST", postData);//得到返回字符流  
                string srcString = Encoding.UTF8.GetString(responseData);
                return srcString;
            }
        }


        /// <summary>
        /// 获取DateTime（UNIX时间戳）(毫秒)
        /// </summary>
        /// <param name="dateTime">时间</param>
        /// <returns></returns>
        public static long GetUnixDateTimeBeijing(DateTime dateTime)
        {
            DateTime BaseTime = new DateTime(1970, 1, 1);//Unix起始时间
            return (dateTime.Ticks - BaseTime.Ticks) / 10000 - 8 * 60 * 60 * 1000;
        }
    }

    public class SdkResult<T>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 返回数据
        /// </summary>
        public T data { get; set; }
        /// <summary>
        /// 返回状态描述
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// 返回时间戳
        /// </summary>
        public long timestamp { get; set; }
    }

    public class Member
    {
        /// <summary>
        /// 返回状态描述
        /// </summary>
        public string content { get; set; }
    }


    /*
 测试环境地址： http://test.mixcapp.com/wxtd/api.php?action=
公钥和密码
        'appkey'  =>  'a765fc3054eab7ab7a3fed39a873ebb1',
        'secret'  =>  '17b40fef1f30e840f2c4624144810dc8',

生产环境地址： https://app.mixcapp.com/wxtd/api.php?action=
公钥和密码
        'appkey'  =>  'a765fc3054eab7ab7a3fed39a873ebb1',
        'secret'  =>  '17b40fef1f30e840f2c4624144810dc8',
     */
    public class SdkSetting
    {
        /// <summary>
        /// 公钥
        /// </summary>
        public static readonly string appkey = "a765fc3054eab7ab7a3fed39a873ebb1";
        /// <summary>
        /// 密码
        /// </summary>
        public static readonly string secret = "17b40fef1f30e840f2c4624144810dc8";

        /// <summary>
        /// url环境设置
        /// </summary>
        public static readonly string url = "https://app.mixcapp.com/wxtd/api.php";

        /// <summary>
        /// url环境设置
        /// </summary>
        public static readonly string tokenUrl = "https://app.mixcapp.com/wechat/index.php?r=third/token&mallNo=0205A101&backurl=";

        /// <summary>
        /// url环境设置
        /// </summary>
        public static readonly string tokenUrl_test = "http://test.mixcapp.com/wechat/index.php?r=third/token&mallNo=0205A101&backurl=";

        /// <summary>
        /// 商场编号
        /// </summary>
        public static readonly string mallNo = "0205A101";//0301A404

    }
}