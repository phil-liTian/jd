using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///  安居宝云停车场
    ///  文档：安居宝云停车场API开放平台用户手册_V5.0.2
    /// </summary>
    public class AJBCloudParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public AJBCloudParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        //http://oepn.ajbcloud.com/SQ-ParkingInfo/CarportInfo?
        //secretId=AKIDz8krbsJ5yKBZQpn74WFkmLPx3gnPhESA
        //&parkCode=00000001
        //&page=1
        //&pageSize=1
        //&signature=ZWVhNDE1YTgyMDMyZDY2ZGYyYzE2ZTA3MjRlNDM4ZGE=
        //&timeStamp=1408704141

        private readonly string ANJUBAO_TOKEN = "ANJUBAO_TOKEN";

        public MethodConfig MethodConfig { get; private set; }

        private string GetSign(string url, Dictionary<string, string> dataDict)
        {
            var pars = dataDict;

            string[] arrKeys = pars.Keys.ToArray();
            Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(pars[key]))
                {
                    data.AppendFormat("{0}={1}&", key, pars[key]);
                }
            }
            data.Remove(data.Length - 1, 1);
            var signStr = url + "?" + data.ToString();

            string sign = HmacSha1Sign(ParkFeeEncryptKey, signStr);
            return sign;
        }

        private static string HmacSha1Sign(string secret, string strOrgData)
        {
            var hmacsha1 = new HMACSHA1(Encoding.UTF8.GetBytes(secret));
            var dataBuffer = Encoding.UTF8.GetBytes(strOrgData);
            var hashBytes = hmacsha1.ComputeHash(dataBuffer);
            var md5Str = MD5Encrypt(hashBytes);

            return Convert.ToBase64String(Encoding.Default.GetBytes(md5Str));
        }

        private static string MD5Encrypt(byte[] data)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] md5data = md5.ComputeHash(data);
            md5.Clear();
            string str = "";
            for (int i = 0; i < md5data.Length; i++)
            {
                str += md5data[i].ToString("x").PadLeft(2, '0');
            }
            return str;
        }

        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            MethodConfig = Config.MethodConfigs.FirstOrDefault(it => it.Method == method);
            string url = string.Empty;
            if (IsProduct)
            {
                url = Config.ProConfig.ParkFeeUrl + MethodConfig.RelativeUrl;
            }
            else
            {
                url = Config.PreConfig.ParkFeeUrl + MethodConfig.RelativeUrl;
            }

            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            dataDict.Add("timeStamp", ts);
            if (method != "GetToken")
            {
                var secretId = await GetToken();
                dataDict.Add("secretId", secretId.Data);
            }
            string sign = GetSign(url, dataDict);

            url = url + "?";

            dataDict.Add("signature", sign);

            foreach (var key in dataDict.Keys)
            {
                if (!string.IsNullOrEmpty(dataDict[key]))
                {
                    url = url + string.Format("{0}={1}&", key, dataDict[key]);
                }
            }
            url = url.TrimEnd('&');
            return url;
        }

        #region 停车费查询
        /// <summary>
        /// 停车费查询接口
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="cardID"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="couponId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkCode", parkId);
                if (!string.IsNullOrEmpty(plateNo))
                {
                    dataDict.Add("carNo", plateNo);
                }
                else if (!string.IsNullOrEmpty(barcode))
                {
                    dataDict.Add("cardId", barcode);
                }
                
                var url = await Init("GetParkingPaymentInfo", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", url, null, MethodConfig.ContentType, MethodConfig.InterfaceType.ToString());

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "0000")
                    {
                        var dataJO = JObject.Parse(contentJO["data"].ToString());
                        var start = DateTime.Parse((string)dataJO["startTime"]);
                        var end = DateTime.Parse((string)dataJO["endTime"]);
                        var parkMinutes = (int)(end - start).TotalMinutes;
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = Guid.NewGuid().ToString("N"),//停车场交易号      
                            FeeAttachID = (string)dataJO["code"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["startTime"]),
                            ParkingMinutes = parkMinutes,  // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["payCharge"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataJO["payCharge"]).ConvertUnit(), // 单位(分) 应付金额（优惠前）
                            FreeAmount = freeAmount, // shouldPay|实付金额（优惠后）
                            //PaidAmount = ((double)dataJO["hasCharge"]).ConvertUnit(), // 已经支付过的金额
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
            /*
             */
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "6";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "4";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "1";
                        break;
                }

                var dataDictOrder = new Dictionary<string, string>();
                dataDictOrder.Add("parkCode", order.ThirdParkCode);
                if (!string.IsNullOrEmpty(order.PlateNo))
                {
                    dataDictOrder.Add("carNo", order.PlateNo);
                }
                else if (!string.IsNullOrEmpty(order.Barcode))
                {
                    dataDictOrder.Add("cardId", order.Barcode);
                }

                dataDictOrder.Add("tradeNo", order.FeeID.ToString());
                dataDictOrder.Add("value", (order.ParkingFee).ConvertUnit('/').ToString("f2"));
                
                var url = await Init("GetPayParkingFee", dataDictOrder);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "GetPayParkingFee", url, null, MethodConfig.ContentType, MethodConfig.InterfaceType.ToString());
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0000\",\"msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {

                        if (!string.IsNullOrWhiteSpace(result.Data.Response))
                        {
                            JObject contentJO = JObject.Parse(result.Data.Response);
                            if (!((string)contentJO["code"] == "0000"))
                            {
                                err = (string)contentJO["msg"];
                                await Task.Delay(retryInterval * 1000);
                                continue;
                            }
                        }
                        else
                        {
                            err = "超时；无返回数据";
                            await Task.Delay(retryInterval * 1000);
                            continue;
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                        await Task.Delay(retryInterval * 1000);
                        continue;
                    }
                    //只有获取数据出错时延迟

                    var dataDict = new Dictionary<string, string>();
                    dataDict.Add("parkCode", order.ThirdParkCode);
                    dataDict.Add("tradeNo", order.FeeID);
                    dataDict.Add("payTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataDict.Add("payType", payType);

                    url = await Init("PayParkingFee", dataDict);


                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", url, null, MethodConfig.ContentType, MethodConfig.InterfaceType.ToString());
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0000\",\"msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        if (!string.IsNullOrWhiteSpace(result.Data.Response))
                        {
                            JObject contentJO = JObject.Parse(result.Data.Response);
                            if ((string)contentJO["code"] == "0000")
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
                            err = "超时；无返回数据";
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


        #region 获取token
        private async Task<ResponseModel<string>> GetToken(bool retry = false)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                string nameCache = ANJUBAO_TOKEN + "_" + MallID + "_" + PID;
                if (!retry)
                {
                    var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(nameCache);
                    if (cacheObj != null)
                    {
                        res.Data = cacheObj.Token;
                        return res;
                    }
                }
                var dataDict = new Dictionary<string, string>();
                if (!IsProduct)
                {
                    dataDict.Add("userName", Config.PreConfig.MerchantId);
                    dataDict.Add("passWord", Config.PreConfig.Token);
                }
                else
                {
                    dataDict.Add("userName", Config.ProConfig.MerchantId);
                    dataDict.Add("passWord", Config.ProConfig.Token);
                }
                var url = await Init("GetToken", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetToken", url, null, MethodConfig.ContentType, MethodConfig.InterfaceType.ToString());
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["data"] != null)
                    {
                        string token = (string)(JObject.Parse(contentJO["data"].ToString()))["secretId"];
                        var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, nameCache, token);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddHours(23));
                        res.Data = token;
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


