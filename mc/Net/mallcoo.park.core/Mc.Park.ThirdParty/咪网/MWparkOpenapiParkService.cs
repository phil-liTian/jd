using Confluent.Kafka;
using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Nest;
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
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 咪网开放平台2023-09
    /// </summary>
    public class MWparkOpenapiParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 和皓停车 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public MWparkOpenapiParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region InitHeaders
        private async Task<ResponseModel<ParkExternCall>> Request(string method, string body)
        {
            ResponseModel<ParkExternCall> res = new ResponseModel<ParkExternCall>();

            try
            {
                Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);

                string url = string.Empty;
                string appKey = string.Empty;
                string secret = string.Empty;
                var methodConfig = Config.MethodConfigs.FirstOrDefault(it => it.Method == method);
                string route = methodConfig.RelativeUrl + "?" + body;
                bool isPost = methodConfig.InterfaceType == Enum.InterfaceType.HttpPost;
                string contentType = methodConfig.ContentType;
                if (IsProduct)
                {
                    appKey = Config.ProConfig.MerchantId;
                    secret = Config.ProConfig.ParkFeeEncryptKey;
                    url = string.Concat(Config.ProConfig.ParkFeeUrl, route);
                }
                else
                {
                    appKey = Config.PreConfig.MerchantId;
                    secret = Config.PreConfig.ParkFeeEncryptKey;
                    url = string.Concat(Config.PreConfig.ParkFeeUrl, route);
                }
                var isHttps = url.Contains("https");
                var headers = await Init(method, "", route, appKey, secret, isPost, contentType, isHttps);

                res.Data = await ParkServiceProxy.RequestWithHeaders(MallID, method, url, body, contentType, isPost ? "POST" : "GET", "", header: headers, TimeOut: 10000, postData: body, accept: "application/json", logHeader: true);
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

        private async Task<Dictionary<string, string>> Init(string method, string body, string url, string appKey, string secret, bool isPost, string contentType, bool isHttps = false)
        {
            Dictionary<string, string> header = new Dictionary<string, string>();
            Dictionary<string, string> result = new Dictionary<string, string>();
            // Accept                
            string accept = "application/json";// "*/*";
            header.Add("Accept", accept);

            // ContentType  
            header.Add("Content-Type", contentType);

            //if (isPost)
            //{
            //    string contentMd5 = computeContentMd5(body);
            //    header.Add("Content-MD5", contentMd5);
            //}

            // X-Ca-Timestamp
            var currentTimeTicks = DateTime.Now.Ticks;
            string timestamp = ((currentTimeTicks - TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0, 0)).Ticks) / 1000).ToString();
            header.Add("X-Ca-Timestamp", timestamp);

            // x-ca-nonce
            string nonce = Guid.NewGuid().ToString();
            header.Add("X-Ca-Nonce", nonce);

            // x-ca-key
            header.Add("X-Ca-Key", appKey);

            // build string to sign
            string strToSign = buildSignString(isPost ? "POST" : "GET", url, header);
            string signedStr = computeForHMACSHA256(strToSign, secret);

            // x-ca-signature
            header.Add("X-Ca-Signature", signedStr);

            foreach (string headerKey in header.Keys)
            {
                if (headerKey.ToLower().Contains("x-ca-") || headerKey.ToLower().Contains("Content-MD5".ToLower()))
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
            //Accept、Content - MD5、Content - Type、Date 如果为空也需要添加换行符”\n”，Headers 如果为空不需要添加”\n”。

            StringBuilder sb = new StringBuilder();
            sb.Append(method.ToUpper()).Append("\n");
            if (null != header)
            {
                if (null != header["Accept"])
                {
                    sb.Append((string)header["Accept"]);
                }
                sb.Append("\n");

                if (header.Keys.Contains("Content-MD5") && null != header["Content-MD5"])
                {
                    sb.Append((string)header["Content-MD5"]);
                }
                sb.Append("\n");

                if (null != header["Content-Type"])
                {
                    sb.Append((string)header["Content-Type"]);
                }
                sb.Append("\n");

                if (header.Keys.Contains("Date") && null != header["Date"])
                {
                    sb.Append((string)header["Date"]);
                }
                sb.Append("\n");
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
                if (kvp.Key.ToLower().Replace(" ", "").Contains("x-ca-"))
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

            header.Add("X-Ca-Signature-Headers", sbSignHeader.ToString());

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
                //var dataDict = new Dictionary<string, object>();
                //dataDict.Add("appId", MerchantId);
                //dataDict.Add("partnerCode", parkId);
                //dataDict.Add("plateNumber", plateNo);
                //var data = JsonConvert.SerializeObject(dataDict);
                string cacheKey = string.Format("{0}_{1}_{2}", MallID, "GetMWFee", plateNo);
                if (!string.IsNullOrWhiteSpace(Token))
                {
                    var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                    if (cacheObj != null)
                    {
                        var tempR = cacheObj.Token;
                        var dataR = Newtonsoft.Json.JsonConvert.DeserializeObject<ParkingFeeInfo>(tempR);
                        // 注意要修改优惠金额，猫酷算的金额优惠，每次需要用实时优惠金额
                        dataR.FreeAmount = freeAmount;
                        res.Data = dataR;
                        return res;
                    }
                }

                var dataT = $"appId={MerchantId}&partnerCode={parkId}&plateNumber={plateNo}";

                result = await Request("GetParkingPaymentInfo", dataT);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["code"].ToString() == "200")
                    {
                        JObject contentJOD = (JObject)contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJOD["billCode"],//订单号
                            EntryTime = DateTime.Parse((string)contentJOD["inTime"]),//入场时间
                            ParkingMinutes = (int)contentJOD["parkingTime"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJOD["totalCost"] * 100, // 单位(分)                          
                            ParkingFee = Math.Round(((double)contentJOD["totalCost"] - (double)contentJOD["paidCost"]), 2) * 100, // 单位(分)
                            PaidAmount = (double)contentJOD["paidCost"] * 100,
                            FreeAmount = freeAmount, // 优惠总金额
                        };

                        if (!string.IsNullOrWhiteSpace(Token))
                        {
                            // 成功的情况下记录下缓存信息，3s内使用
                            var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, Newtonsoft.Json.JsonConvert.SerializeObject(res.Data));
                            await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(3));
                        }

                    }
                    else
                    {
                        err = (string)contentJO["message"];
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

                //var dataObjDict = new Dictionary<string, object>();
                //dataObjDict.Add("appId", MerchantId);
                //dataObjDict.Add("partnerCode", order.ThirdParkCode);
                //dataObjDict.Add("billCode", order.FeeID);
                //dataObjDict.Add("payAmount", order.OrderPrice.ConvertUnit('/'));
                //dataObjDict.Add("outTradeCode", order.OrderTradeNo);
                //var data = JsonConvert.SerializeObject(dataObjDict);

                var dataT = $"appId={MerchantId}&billCode={order.FeeID}&outTradeCode={order.OrderTradeNo}&partnerCode={order.ThirdParkCode}&payAmount={order.ParkingFee.ConvertUnit('/').ToString("f2")}";

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {

                    if (order.ParkingFee > 0)
                    {
                        result = await Request("PayParkingFee", dataT);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"200\",\"message\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if (contentJO["code"].ToString() == "200")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["message"];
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

    }
}