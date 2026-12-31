using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 微信支付----车主平台相关接口
    /// </summary>
    public class WeChatPayService: BaseParkService
    {
        #region 构造
        private long mallID { get; set; }

        /// <summary>
        /// 公众账号id
        /// </summary>
        private string appid { get; set; }

        /// <summary>
        /// 公众账号id
        /// </summary>
        private string sub_appid { get; set; }

        /// <summary>
        /// 密钥
        /// </summary>
        private string privatekey { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        private string mch_id { get; set; }
        
        /// <summary>
        /// 商户号
        /// </summary>
        private string sub_mch_id { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        private string sign_type { get; set; }

        /// <summary>
        /// 交易场景,传PARKING
        /// </summary>
        private string trade_scene { get; set; }

        /// <summary>
        /// openid,子账号时应该传sub_openid
        /// </summary>
        private string openid { get; set; }
        /// <summary>
        /// 子账号时应该传sub_openid
        /// </summary>
        private string sub_openid { get; set; }
        /// <summary>
        /// 场景信息 
        /// </summary>
        private string scene_info { get; set; }
        
        private string charset { get; set; }

        private string format { get; set; }

        /// <summary>
        /// 随机字符串
        /// </summary>
        private string nonce_str { get; set; }

        public WeChatPayService(long mallID, string appid, string mch_id, string sub_appid, string sub_mch_id,string openid= "", string sub_openid = "", string privatekey = "", string charset = "", string sign_type = "HMAC-SHA256", string format = "xml")
        {
            this.mallID = mallID;
            this.appid = appid; //"wx03b602a6b61199b9"
            this.mch_id = mch_id; // "1900006891"
            this.trade_scene = "PARKING"; // 
            this.charset = charset;
            this.sign_type = sign_type;
            this.format = format;
            this.privatekey = "jf84odjdnc3sjc48290d89fjvxaqkdof";//这个已经是正确的支付密钥了2018-07-16(jf84odjdnc3sjc48290d89fjvxaqkdof)
            this.sub_appid = sub_appid;
            this.sub_mch_id = sub_mch_id;
            this.openid = openid;
            this.sub_openid = sub_openid;
        }

        #endregion

        #region 接口

        #region 用户入场通知接口
        public async Task<ResponseModel<string>> EnterInfoNotify(string plateNo, DateTime inTime, string parkName)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            string url = "https://api.mch.weixin.qq.com/vehicle/partnerpay/notification";
            string method = "https://api.mch.weixin.qq.com/vehicle/partnerpay/notification";
            StringBuilder sb = new StringBuilder();
            sb.Append("<xml>");
            sb.AppendFormat("<mch_id>{0}</mch_id>", mch_id);
            sb.AppendFormat("<appid>{0}</appid>", appid);
            sb.AppendFormat("<sub_appid>{0}</sub_appid>", sub_appid);
            sb.AppendFormat("<sub_mch_id>{0}</sub_mch_id>", sub_mch_id);
            nonce_str = GetRandomString(32, true, true, true, false, "");
            sb.AppendFormat("<nonce_str>{0}</nonce_str>", nonce_str);
            sb.AppendFormat("<sign_type>{0}</sign_type>", sign_type);
            sb.AppendFormat("<trade_scene>{0}</trade_scene>", trade_scene);
            sb.AppendFormat("<version>{0}</version>", "2.0");
            var args = new
            {
                start_time = inTime.ToString("yyyyMMddHHmmss"),
                plate_number = plateNo,
                parking_name = parkName,
                free_time = 0
            };
            var argss = new
            {
                scene_info = args
            };
            scene_info = Newtonsoft.Json.JsonConvert.SerializeObject(argss);
            sb.AppendFormat("<scene_info>{0}</scene_info>", scene_info);


            var paramters = new AopDictionary();

            paramters.Add("mch_id", mch_id);
            paramters.Add("appid", appid);
            paramters.Add("sub_appid", sub_appid);
            paramters.Add("sub_mch_id", sub_mch_id);
            paramters.Add("nonce_str", nonce_str);
            paramters.Add("sign_type", sign_type);
            paramters.Add("trade_scene", trade_scene);
            paramters.Add("scene_info", scene_info);
            paramters.Add("version", "2.0");

            string sign = RenderSign(paramters);
            sb.AppendFormat("<sign>{0}</sign>", sign);

            sb.Append("</xml>");
            try
            {
                //var strXml =await DoPost(sb.ToString(), url, method, "用户入场通知接口");
                //if (strXml.Code != 1)
                //{
                //    res.Code = 1100;
                //    res.Message = "访问微信失败";
                //    return res;
                //}
                ResponseModel<ParkExternCall> result = await DoPost(method, sb.ToString(), "utf-8", "用户入场通知接口", url);
                if (result.Code != 1)
                {
                    res.Code = 1100;
                    res.Message = "访问微信失败";
                    return res;
                }
                XmlDocument doc = new XmlDocument();
                doc.XmlResolver = null;
                doc.LoadXml(result.Data.Response);
                string return_code = doc.LastChild.SelectSingleNode("return_code").FirstChild.Value;
                string return_msg = doc.LastChild.SelectSingleNode("return_msg").FirstChild.Value;
                string appid = doc.LastChild.SelectSingleNode("appid").FirstChild.Value;
                string mch_id = doc.LastChild.SelectSingleNode("mch_id").FirstChild.Value;
                string nonce_str = doc.LastChild.SelectSingleNode("nonce_str").FirstChild.Value;
                string result_code = doc.LastChild.SelectSingleNode("result_code").FirstChild.Value;
                if (return_code == "SUCCESS")
                {
                    string user_status = doc.LastChild.SelectSingleNode("user_state").FirstChild.Value;
                    if (user_status == "NORMAL")
                    {
                        string openid = doc.LastChild.SelectSingleNode("openid").FirstChild.Value;
                        res.Data = openid;
                        return res;
                    }
                    else if (user_status == "PAUSED")
                    {
                        res.Code = 1300;
                        res.Message = "已暂停车主服务";
                        return res;
                    }
                    else if (user_status == "OVERDUE")
                    {
                        res.Code = 1300;
                        res.Message = "用户已开通车主服务，但欠费状态。提示用户还款，请跳转到车主服务";
                        return res;
                    }
                    else if (user_status == "UNAUTHORIZED")
                    {
                        res.Code = 1300;
                        res.Message = "用户未授权使用当前业务，或未开通车主服务。请跳转到授权接口";
                        return res;
                    }
                }
                else
                {
                    res.Code = 1200;
                    res.Message = return_msg;
                    return res;
                }

            }
            catch (Exception ex)
            {
                res.Code = 1100;
                res.Message = "微信入场失败";
                return res;
            }

            return res;
        }
        #endregion

        #region 用户状态查询接口
        public async Task<ResponseModel<string>> QueryState(string plateNo, bool isWXApp = false)
        {
            ResponseModel<string> res = new ResponseModel<string>();

            string url = "https://api.mch.weixin.qq.com/vehicle/partnerpay/querystate";
            string method = "https://api.mch.weixin.qq.com/vehicle/partnerpay/querystate";
            StringBuilder sb = new StringBuilder();
            string jump_scene = "H5";
            sb.Append("<xml>");
            sb.AppendFormat("<appid>{0}</appid>", appid);
            sb.AppendFormat("<sub_appid>{0}</sub_appid>", sub_appid);
            sb.AppendFormat("<mch_id>{0}</mch_id>", mch_id);
            sb.AppendFormat("<sub_mch_id>{0}</sub_mch_id>", sub_mch_id);
            nonce_str = GetRandomString(32, true, true, true, false, "");
            sb.AppendFormat("<nonce_str>{0}</nonce_str>", nonce_str);
            sb.AppendFormat("<sign_type>{0}</sign_type>", sign_type);
            sb.AppendFormat("<trade_scene>{0}</trade_scene>", trade_scene);
            if (!isWXApp)
            {
                sb.AppendFormat("<jump_scene>{0}</jump_scene>", jump_scene);
            }
            if (!string.IsNullOrWhiteSpace(sub_openid))
            {
                sb.AppendFormat("<sub_openid>{0}</sub_openid>", sub_openid);
            }
            else
            {
                sb.AppendFormat("<openid>{0}</openid>", openid);
            }

            sb.AppendFormat("<plate_number>{0}</plate_number>", plateNo);
            sb.AppendFormat("<version>{0}</version>", "2.0");

            var paramters = new AopDictionary();
            paramters.Add("appid", appid);
            paramters.Add("sub_appid", sub_appid);
            paramters.Add("mch_id", mch_id);
            paramters.Add("sub_mch_id", sub_mch_id);
            paramters.Add("nonce_str", nonce_str);
            paramters.Add("sign_type", sign_type);
            paramters.Add("trade_scene", trade_scene);
            if (!isWXApp)
            {
                paramters.Add("jump_scene", jump_scene);
            }
            if (!string.IsNullOrWhiteSpace(sub_openid))
            {
                paramters.Add("sub_openid", sub_openid);
            }
            else
            {
                paramters.Add("openid", openid);
            }
            paramters.Add("plate_number", plateNo);
            paramters.Add("version", "2.0");

            string sign = RenderSign(paramters);
            sb.AppendFormat("<sign>{0}</sign>", sign);

            sb.Append("</xml>");
            try
            {
                //var strXml = await DoPost(sb.ToString(), url, method, "用户状态查询接口");

                /*
                 <?xml version="1.0" encoding="utf-8"?>
                <xml>
                  <return_code><![CDATA[SUCCESS]]></return_code>  
                  <return_msg><![CDATA[OK]]></return_msg>  
                  <appid><![CDATA[wx03b602a6b61199b9]]></appid>  
                  <mch_id><![CDATA[1900006891]]></mch_id>  
                  <nonce_str><![CDATA[S4g0fuzYS8RT7WRyv8VZs5YKae5rurTi]]></nonce_str>  
                  <sign><![CDATA[F9842105EDA6F8682E2CEADB279CC5EC6A42CF3B2A13348464E98D7FE57AC1F2]]></sign>  
                  <result_code><![CDATA[FAIL]]></result_code>  
                  <err_code><![CDATA[INVALID_REQUEST]]></err_code>  
                  <err_code_des><![CDATA[商户号未入驻车主服务平台]]></err_code_des> 
                </xml>
                 */
                //if (strXml.Code != 1)
                //{
                //    res.Code = 1100;
                //    res.Message = "访问微信失败";
                //    return res;
                //}
                ResponseModel<ParkExternCall> result = await DoPost(method, sb.ToString(), "utf-8", "用户状态查询接口", url);
                if (result.Code != 1)
                {
                    res.Code = 1100;
                    res.Message = "访问微信失败";
                    return res;
                }
                XmlDocument doc = new XmlDocument();
                doc.XmlResolver = null;
                doc.LoadXml(result.Data.Response);
                string return_code = doc.LastChild.SelectSingleNode("return_code").FirstChild.Value;
                string return_msg = doc.LastChild.SelectSingleNode("return_msg").FirstChild.Value;
                string appid = doc.LastChild.SelectSingleNode("appid").FirstChild.Value;
                string mch_id = doc.LastChild.SelectSingleNode("mch_id").FirstChild.Value;
                string nonce_str = doc.LastChild.SelectSingleNode("nonce_str").FirstChild.Value;
                string result_code = doc.LastChild.SelectSingleNode("result_code").FirstChild.Value;
                if (return_code == "SUCCESS")
                {
                    string user_status = doc.LastChild.SelectSingleNode("user_state").FirstChild.Value;
                    if (user_status == "NORMAL")
                    {
                        string path = "";
                        try
                        {
                            path = doc.LastChild.SelectSingleNode("path").FirstChild.Value;
                            res.Data = path;
                        }
                        catch { }
                        return res;
                    }
                    else if (user_status == "OVERDUE")
                    {
                        res.Code = 1300;
                        res.Message = "用户欠费状态，提示用户到微信还款";
                        try
                        {
                            string path = doc.LastChild.SelectSingleNode("path").FirstChild.Value;
                            res.Data = path;
                        }
                        catch { }
                        return res;
                    }
                    else if (user_status == "UNAUTHORIZED")
                    {
                        res.Code = 1400;
                        res.Message = "用户未授权使用当前业务，或未开通车主服务";
                        try
                        {
                            string path = doc.LastChild.SelectSingleNode("path").FirstChild.Value;
                            res.Data = path;
                        }
                        catch { }
                        return res;
                    }
                }
                else
                {
                    res.Code = 1200;
                    res.Message = return_msg;
                    return res;
                }
            }
            catch (Exception ex)
            {
                res.Code = 1100;
                res.Message = "用户状态查询失败";
                return res;
            }

            return res;
        }

        #endregion

        public string GetBindCarWeixin(string plateNo)
        {
            var nowItem = new AopDictionary();
            nowItem.Add("mch_id", mch_id);
            nowItem.Add("appid", appid);
            nonce_str = GetRandomString(32, true, true, true, false, "");
            nowItem.Add("nonce_str", nonce_str);
            nowItem.Add("sign_type", sign_type);
            nowItem.Add("trade_scene", trade_scene);
            nowItem.Add("sub_appid", sub_appid);
            nowItem.Add("sub_mch_id", sub_mch_id);
            if (!string.IsNullOrWhiteSpace(sub_openid))
            {
                nowItem.Add("sub_openid", sub_openid);
            }
            else
            {
                nowItem.Add("openid", openid);
            }

            nowItem.Add("plate_number", plateNo);
            string sign = RenderSign(nowItem);
            if (!string.IsNullOrWhiteSpace(sub_openid))
            {
                return $"appid={appid}&mch_id={mch_id}&sub_appid={sub_appid}&sub_mch_id={sub_mch_id}&sub_openid={sub_openid}&plate_number={ System.Web.HttpUtility.UrlEncode(plateNo)}&sign={sign}&sign_type={sign_type}&nonce_str={nonce_str}&trade_scene={trade_scene}";
            }
            else
            {
                return $"appid={appid}&mch_id={mch_id}&sub_appid={sub_appid}&sub_mch_id={sub_mch_id}&openid={openid}&plate_number={ System.Web.HttpUtility.UrlEncode(plateNo)}&sign={sign}&sign_type={sign_type}&nonce_str={nonce_str}&trade_scene={trade_scene}";
            }
        }

        #region


        #endregion

        #endregion

        #region 公共

        #region 构建公共参数

        private AopDictionary GetPublicParamters()
        {
            var paramters = new AopDictionary();

            paramters.Add("mch_id", mch_id);
            paramters.Add("appid", appid);
            paramters.Add("nonce_str", nonce_str);
            paramters.Add("sign_type", sign_type);
            paramters.Add("trade_scene", trade_scene);
            paramters.Add("scene_info", scene_info);

            return paramters;
        }
        #endregion

        public static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();
        #region 请求封装
        /// <summary>
        /// 执行HTTP POST请求。
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="parameters">请求参数</param>
        /// <param name="charset">编码字符集</param>
        /// <returns>HTTP响应</returns>
        private async Task<ResponseModel<string>> DoPost(string data,string url, string method,string memo)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            ParkExternCall result = new ParkExternCall();
            result.MallID = mallID;
            result.Method = method;
            result.StartTime = DateTime.Now.ToString();
            try
            {
                string resultStr = "";

                var request = WebRequest.Create(url);
                request.Method = "post";
                request.ContentType = "text/xml";
                request.Headers.Add("charset:utf-8");
                var encoding = Encoding.GetEncoding("utf-8");
                Stopwatch sw = new Stopwatch();
                sw.Start();
                if (data != null)
                {
                    byte[] buffer = encoding.GetBytes(data);
                    request.ContentLength = buffer.Length;
                    request.GetRequestStream().Write(buffer, 0, buffer.Length);

                    using (HttpWebResponse wr = request.GetResponse() as HttpWebResponse)
                    {
                        using (StreamReader reader = new StreamReader(wr.GetResponseStream(), encoding))
                        {
                            resultStr = reader.ReadToEnd();
                        }
                    }
                }
                else
                {
                    //request.ContentLength = 0;
                }
                sw.Stop();
                if (string.IsNullOrEmpty(resultStr))
                {
                    res.Code = 0;
                    res.Message = "未接收数据";
                }
                else
                {
                    res.Data = resultStr;

                    result.IsSuccess = true;
                }

                result.Url = url;
                result.RequestType = request.Method;
                result.InterfaceType = "车场";
                result.Request = data;
                result.Header = request.Headers.ToString();
                result.Response = resultStr;
                result.ResContentType = "";
                result.Memo = memo;
                result.Mills = sw.ElapsedMilliseconds;
            }
            catch (Exception ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            finally
            {
                // 记下日志
                result.EndTime = DateTime.Now.ToString();
                result.CreateTime = DateTime.Now;
                if (result.Mills > 0)
                    await parkExternCallRepo.InsertAsync(result);
            }
            return res;
        }

        #endregion

        #region 请求封装 通用有记录

        /// <summary>
        /// 执行HTTP POST请求。
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="parameters">请求参数</param>
        /// <param name="charset">编码字符集</param>
        /// <returns>HTTP响应</returns>
        private Task<ResponseModel<ParkExternCall>> DoPost(string method, string parameters, string charset, string memo = "微信接口", string url = "")
        {
            var contentType = "text/xml;charset=" + charset;
            var body = parameters;
            byte[] postBuf = Encoding.GetEncoding(charset).GetBytes(body);
            //url = url + "?charset=" + charset;

            return HttpRequestUtil.SendRequest(mallID, method, url, body, contentType, "POST", memo, postBuf);
        }

        #endregion


        #region 接口签名及验签
        public string RenderSign(IDictionary<string, string> parameters)
        {
            //签名算法地址 https://pay.weixin.qq.com/wiki/doc/api/micropay.php?chapter=4_3

            string result = "";
            string stringA = "";
            if (parameters != null)
            {
                var keys = parameters.Keys.OrderBy(x => x);
                foreach (var item in keys)
                {
                    if (parameters[item] != "")
                    {
                        stringA += (string.IsNullOrEmpty(stringA) ? (item + "=" + parameters[item]) : ("&" + item + "=" + parameters[item]));
                    }
                }
                stringA += "&key=" + privatekey;
                result = GetHash256Sign(stringA,privatekey).ToUpper();
                //result = GetSHA256HashFromString(stringA).ToUpper();
            }

            
            return result;
        }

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

        /// <summary>
        /// HMAC-SHA256生成签名
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public string GetHash256Sign(string data,string secret)
        {
            //data = "appid=wxd930ea5d5a258f4f&body=test&device_info=1000&mch_id=10000100&nonce_str=ibuaiVcKdpRxkhJA&key=192006250b4c09247ec02edce69f6a2d";
            //secret = "192006250b4c09247ec02edce69f6a2d";
            secret = secret ?? "";
            byte[] keyByte =Encoding.UTF8.GetBytes(secret);
            byte[] messageBytes = Encoding.UTF8.GetBytes(data);

            using (var hmacsha256 = new HMACSHA256(keyByte))
            {
                byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);

                StringBuilder pwd = new StringBuilder();
                foreach (byte btStr in hashmessage) { pwd.AppendFormat("{0:X2}", btStr); }
                return pwd.ToString();
            }
        }
        
        #endregion

        #region 5.0 生成随机字符串 + static string GetRandomString(int length, bool useNum, bool useLow, bool useUpp, bool useSpe, string custom)
        ///<summary>
        ///生成随机字符串 
        ///</summary>
        ///<param name="length">目标字符串的长度</param>
        ///<param name="useNum">是否包含数字，1=包含，默认为包含</param>
        ///<param name="useLow">是否包含小写字母，1=包含，默认为包含</param>
        ///<param name="useUpp">是否包含大写字母，1=包含，默认为包含</param>
        ///<param name="useSpe">是否包含特殊字符，1=包含，默认为不包含</param>
        ///<param name="custom">要包含的自定义字符，直接输入要包含的字符列表</param>
        ///<returns>指定长度的随机字符串</returns>
        public static string GetRandomString(int length, bool useNum, bool useLow, bool useUpp, bool useSpe, string custom)
        {
            byte[] b = new byte[4];
            new System.Security.Cryptography.RNGCryptoServiceProvider().GetBytes(b);
            Random r = new Random(BitConverter.ToInt32(b, 0));
            string s = null, str = custom;
            if (useNum == true) { str += "0123456789"; }
            if (useLow == true) { str += "abcdefghijklmnopqrstuvwxyz"; }
            if (useUpp == true) { str += "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; }
            if (useSpe == true) { str += "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~"; }
            for (int i = 0; i < length; i++)
            {
                s += str.Substring(r.Next(0, str.Length - 1), 1);
            }
            return s;
        }
        #endregion

        #endregion

    }
}
