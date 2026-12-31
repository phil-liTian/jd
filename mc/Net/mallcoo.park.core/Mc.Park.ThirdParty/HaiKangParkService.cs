using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 和皓停车缴费
    /// </summary>
    public class HaiKangParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 和皓停车 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HaiKangParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        public static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();

        

        #region InitHeaders
        private async Task<ResponseModel<ParkExternCall>> Request(string method, string body)
        {
            ResponseModel<ParkExternCall> res = new ResponseModel<ParkExternCall>();

            try
            {
                Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID && x.PID == PID);

                string url = string.Empty;
                string appKey = string.Empty;
                string secret = string.Empty;
                var methodConfig = Config.MethodConfigs.FirstOrDefault(it => it.Method == method);
                string route = methodConfig.RelativeUrl;
                bool isPost = methodConfig.InterfaceType == Enum.InterfaceType.HttpPost;
                string contentType = methodConfig.ContentType;
                if (IsProduct)
                {
                    appKey = Config.ProConfig.ParkEncryptKey;
                    secret = Config.ProConfig.ParkFeeEncryptKey;
                    url = string.Concat(Config.ProConfig.ParkUrl, route);
                }
                else
                {
                    appKey = Config.PreConfig.ParkEncryptKey;
                    secret = Config.PreConfig.ParkFeeEncryptKey;
                    url = string.Concat(Config.PreConfig.ParkUrl, route);
                }
                var isHttps = url.Contains("https");
                var headers = await Init(method, body, route, appKey, secret, isPost, contentType,isHttps);

                res.Data = await ParkServiceProxy.RequestWithHeaders(MallID, method, url, body, contentType, isPost ? "POST" : "GET", "", header: headers, TimeOut: 10000, postData: body,accept:"application/json");
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }
            return res;
        }

        private async Task<Dictionary<string, string>> Init(string method, string body, string url, string appKey, string secret, bool isPost, string contentType,bool isHttps = false)
        {
            Dictionary<string, string> header = new Dictionary<string, string>();
            Dictionary<string, string> result = new Dictionary<string, string>();
            // Accept                
            string accept = "application/json";// "*/*";
            header.Add("Accept", accept);

            // ContentType  
            header.Add("Content-Type", contentType);

            if (isPost)
            {
                // content-md5，be careful it must be lower case.
                string contentMd5 = computeContentMd5(body);
                header.Add("content-md5", contentMd5);
            }

            // x-ca-timestamp
            string timestamp = ((DateTime.Now.Ticks - TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0, 0)).Ticks) / 1000).ToString();
            header.Add("x-ca-timestamp", timestamp);

            // x-ca-nonce
            string nonce = Guid.NewGuid().ToString();
            header.Add("x-ca-nonce", nonce);

            // x-ca-key
            header.Add("x-ca-key", appKey);

            // build string to sign
            string strToSign = buildSignString(isPost ? "POST" : "GET", url, header);
            string signedStr = computeForHMACSHA256(strToSign, secret);

            // x-ca-signature
            header.Add("x-ca-signature", signedStr);

            foreach (string headerKey in header.Keys)
            {
                if (headerKey.Contains("x-ca-"))
                {
                    result.Add(headerKey, header[headerKey]);
                }
            }
            if (isHttps)
            {
                // set remote certificate Validation auto pass
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(remoteCertificateValidate);
                // FIX：修复不同.Net版对一些SecurityProtocolType枚举支持情况不一致导致编译失败等问题，这里统一使用数值
                //ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)3072 | (SecurityProtocolType)768 | (SecurityProtocolType)192;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            return result;
        }

        /// <summary>
        /// 计算content-md5
        /// </summary>
        /// <param name="body"></param>
        /// <returns>base64后的content-md5</returns>
        private static string computeContentMd5(string body)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] result = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(body));
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// 远程证书验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="cert"></param>
        /// <param name="chain"></param>
        /// <param name="error"></param>
        /// <returns>验证是否通过，始终通过</returns>
        private static bool remoteCertificateValidate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error)
        {
            return true;
        }

        /// <summary>
        /// 计算HMACSHA265
        /// </summary>
        /// <param name="str">待计算字符串</param>
        /// <param name="secret">平台APPSecet</param>
        /// <returns>HMAXH265计算结果字符串</returns>
        private static string computeForHMACSHA256(string str, string secret)
        {
            var encoder = new System.Text.UTF8Encoding();
            byte[] secretBytes = encoder.GetBytes(secret);
            byte[] strBytes = encoder.GetBytes(str);
            var opertor = new HMACSHA256(secretBytes);
            byte[] hashbytes = opertor.ComputeHash(strBytes);
            return Convert.ToBase64String(hashbytes);
        }

        /// <summary>
        /// 计算签名字符串
        /// </summary>
        /// <param name="method">HTTP请求方法，如“POST”</param>
        /// <param name="url">接口Url，如/artemis/api/resource/v1/org/advance/orgList</param>
        /// <param name="header">请求头</param>
        /// <returns>签名字符串</returns>
        private static string buildSignString(string method, string url, Dictionary<string, string> header)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(method.ToUpper()).Append("\n");
            if (null != header)
            {
                if (null != header["Accept"])
                {
                    sb.Append((string)header["Accept"]);
                    sb.Append("\n");
                }

                if (header.Keys.Contains("Content-MD5") && null != header["Content-MD5"])
                {
                    sb.Append((string)header["Content-MD5"]);
                    sb.Append("\n");
                }

                if (null != header["Content-Type"])
                {
                    sb.Append((string)header["Content-Type"]);
                    sb.Append("\n");
                }

                if (header.Keys.Contains("Date") && null != header["Date"])
                {
                    sb.Append((string)header["Date"]);
                    sb.Append("\n");
                }
            }

            // build and add header to sign
            string signHeader = buildSignHeader(header);
            sb.Append(signHeader);
            sb.Append(url);
            return sb.ToString();
        }

        /// <summary>
        /// 计算签名头
        /// </summary>
        /// <param name="header">请求头</param>
        /// <returns>签名头</returns>
        private static string buildSignHeader(Dictionary<string, string> header)
        {
            Dictionary<string, string> sortedDicHeader = new Dictionary<string, string>();
            sortedDicHeader = header;
            var dic = from objDic in sortedDicHeader orderby objDic.Key ascending select objDic;

            StringBuilder sbSignHeader = new StringBuilder();
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> kvp in dic)
            {
                if (kvp.Key.Replace(" ", "").Contains("x-ca-"))
                {
                    sb.Append(kvp.Key + ":");
                    if (!string.IsNullOrWhiteSpace(kvp.Value))
                    {
                        sb.Append(kvp.Value);
                    }
                    sb.Append("\n");
                    if (sbSignHeader.Length > 0)
                    {
                        sbSignHeader.Append(",");
                    }
                    sbSignHeader.Append(kvp.Key);
                }
            }

            header.Add("x-ca-signature-headers", sbSignHeader.ToString());

            return sb.ToString();
        }
        #endregion

        #region 查费 
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var dataDict = new Dictionary<string, object>();
                var inRecordSyscode = await GetInRecordSyscode(parkId, plateNo);
                dataDict.Add("inRecordSyscode", inRecordSyscode.Data);
                dataDict.Add("deductRuleType", 0);
                dataDict.Add("deductContent", freeAmount);
                var data = JsonConvert.SerializeObject(dataDict);

                result = await Request("GetParkingPaymentInfo", data);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["code"].ToString() == "0")
                    {
                        JObject contentJOD = (JObject)contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJOD["billSyscode"],//订单号
                            EntryTime = DateTime.Parse((string)contentJOD["enterTime"]),//入场时间
                            ParkingMinutes = (int)contentJOD["parkTime"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJOD["totalCost"] * 100, // 单位(分)                          
                            ParkingFee = ((double)contentJOD["totalCost"]- (double)contentJOD["paidCost"]) * 100, // 单位(分)
                            PaidAmount = (double)contentJOD["paidCost"] * 100,
                            FreeAmount = freeAmount, // 优惠总金额
                        };


                    }
                    else
                    {
                        err = (string)contentJO["msg"];
                    }

                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion

        #region 支付停车费
        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();
            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var dataObjDict = new Dictionary<string, object>();

                dataObjDict.Add("billSyscode", order.FeeID);
                var data = JsonConvert.SerializeObject(dataObjDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {

                    if (order.ParkingFee > 0)
                    {
                        result = await Request("PayParkingFee", data);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if (contentJO["code"].ToString() == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["msg"];
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }

                    //只有获取数据出错时延迟
                    if (!res.Data)
                    {
                        await Task.Delay(retryInterval * 1000);
                    }
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 查询场内车停车信息(获取停车code)
        private async Task<ResponseModel<string>> GetInRecordSyscode(string parkSyscode, string plateNo, string cardNo = "")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();
            try
            {
                var dataDict = new Dictionary<string, string>();
                //dataDict.Add("service", "parkhub.order.infoForFreeMins");
                dataDict.Add("parkSyscode", "");

                dataDict.Add("pageNo", "1");
                dataDict.Add("pageSize", "15");
                if (!string.IsNullOrEmpty(plateNo))
                    dataDict.Add("plateNo", plateNo);
                else
                    dataDict.Add("cardNo", cardNo);
                var data = JsonConvert.SerializeObject(dataDict);

                result = await Request("GetInRecordSyscode", data);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["code"].ToString() == "0")
                    {
                        JObject contentJOD = (JObject)contentJO["data"];
                        if (contentJOD != null)
                        {
                            var list = (JArray)contentJOD["list"];
                            if (list != null && list.Count > 0)
                            {
                                res.Data = (string)list[0]["inRecordSyscode"];
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
                    }

                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion
    }
}
