using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 敏捷番禺广场
    /// 内部（捷顺车场） 
    /// </summary>
    public class MinJieParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  
        /// </summary>
        /// <param name="mid"></param>
        public MinJieParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private async Task InitHeader(string method, string sn = "", string parkCode = "")
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            if (method != "GetToken")
            {
                string headsTemp = MethodConfig.Headers.Replace("{0}", sn).Replace("{1}", parkCode);
                MethodConfig.Headers = headsTemp;
            }
            MethodConfig.UseHttpsVersion = true;
        }

        #region 登录取令牌
        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();
            //res.Data = "ead40de4aafc43998ea1db68324f8b39";
            //return res;
            string cacheKey = string.Format("{0}_{1}", MallID, "GetToken");
            if (!string.IsNullOrWhiteSpace(Token))
            {
                var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                if (cacheObj != null)
                {
                    res.Data = cacheObj.Token;
                    return res;
                }
            }

            try
            {
                await InitHeader("GetToken");
                result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string> {
                    MerchantId
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        res.Data = (string)contentJO["token"];
                        if (!string.IsNullOrWhiteSpace(Token))
                        {
                            //  2 * 60 * 60 = 7200; 设置提前过期  7200 - 5 * 60 = 6900
                            var expires_in = 6900;
                            var dateCache = DateTimeOffset.Now.AddSeconds(expires_in);
                            try
                            {
                                // var timeStamp = Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now.AddHours(2)).ToString();
                                var timeStamp = (string)contentJO["timeOut"];
                                if (!string.IsNullOrWhiteSpace(timeStamp))
                                {
                                    var dateExp = Util.TimeHelper.ConvertUnixTimeStampToDateTime(timeStamp);
                                    dateExp = dateExp.AddMinutes(-5);
                                    var timespan = dateExp - DateTimeOffset.Now;
                                    TimeZoneInfo localTimeZone = TimeZoneInfo.Local;
                                    dateCache = new DateTimeOffset(dateExp, localTimeZone.GetUtcOffset(DateTimeOffset.Now));
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                            var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, res.Data);
                            await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, dateCache);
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

        #region 查询停车费
        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var token = await LoginForToken();
                #region 参数准备
                List<object> dataItems = new List<object>();
                dataItems.Add(new
                {
                    parkCode = parkId,
                    voucherNo = !string.IsNullOrEmpty(plateNo) ? plateNo : barcode,
                });
                var pParam = new
                {
                    dataItems = dataItems
                };
                var objParam = new
                {
                    cno = MerchantId,
                    tn = token.Data,
                    p = pParam,
                    seqId = Guid.NewGuid().ToString().Replace("-", "")
                };
                #endregion
                var waitSign = string.Concat(Newtonsoft.Json.JsonConvert.SerializeObject(pParam), ParkFeeEncryptKey);
                var sign = EncryptHelper.StrToMd5All(waitSign).ToLower();
                await InitHeader("GetParkingPaymentInfo", sign, parkId);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                  Newtonsoft.Json.JsonConvert.SerializeObject(objParam)
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID, postData: "Header:" + MethodConfig.Headers + ";data:" + waitSign);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        if ((int)contentJO["dataItems"][0]["errorCode"] == 0)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["dataItems"][0]["outTradeNo"],//停车场交易号   
                                PlateNo = string.IsNullOrEmpty(plateNo) ? "" : plateNo,
                                Barcode = barcode,
                                EntryTime = DateTime.Parse((string)contentJO["dataItems"][0]["serviceStime"]),//入场时间
                                ParkingMinutes = (int)contentJO["dataItems"][0]["serviceFeeTime"] / 60,    // 停车时长（分钟）
                                ParkingTotalFee = (double)contentJO["dataItems"][0]["serviceFee"], // 单位(分)                          
                                ParkingFee = ((double)contentJO["dataItems"][0]["totalFee"] + (double)contentJO["dataItems"][0]["discountFee"]), // 单位(分)
                                FreeAmount = (double)contentJO["dataItems"][0]["discountFee"] + freeAmount, // 优惠总金额单位(分) 
                                PaidAmount = 0, // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = (string)contentJO["dataItems"][0]["errorMessage"];
                        }
                    }
                    else if ((int)contentJO["resultCode"] == 6)
                    {
                        string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
                        await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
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
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "OTHER";//修改的是PayTypeDict
                string payTypeName = "其他";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "ZFB";
                        payTypeName = "支付宝";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "YL";
                        payTypeName = "银联";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "WX";
                        payTypeName = "微信";
                        break;
                }
                if (order.OrderPrice == 0)
                {
                    payType = "YHJM";
                    payTypeName = "优惠全免（全免）";
                }

                var token = await LoginForToken();
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    #region 参数准备
                    List<object> dataItems = new List<object>();
                    string discountType = "";
                    string discountCode = "";
                    // 处理优惠
                    if (order.TotalDiscount > 0)
                    {
                        discountType = "ZF";
                        discountCode = "zf-" + order.OrderTradeNo;
                    }
                    dataItems.Add(new
                    {
                        outTradeNo = order.FeeID,
                        parkCode = order.ThirdParkCode,
                        bankType = string.IsNullOrWhiteSpace(payType) ? "卡券" : "",
                        payType = payType,
                        totalFee = (int)order.OrderPrice,
                        timeEnd = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        shouldFee = (int)order.ParkingFee,
                        discountFee = order.TotalDiscount,
                        discountType = discountType,
                        discountCode = discountCode,
                    });
                    var pParam = new
                    {
                        dataItems = dataItems
                    };
                    var objParam = new
                    {
                        cno = MerchantId,
                        tn = token.Data,
                        p = pParam,
                        seqId = Guid.NewGuid().ToString().Replace("-", "")
                    };
                    #endregion
                    var waitSign = string.Concat(Newtonsoft.Json.JsonConvert.SerializeObject(pParam), ParkFeeEncryptKey);
                    var sign = EncryptHelper.StrToMd5All(waitSign).ToLower();
                    await InitHeader("PayParkingFee", sign, order.ThirdParkCode);
                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                        Newtonsoft.Json.JsonConvert.SerializeObject(objParam)
                    }, 1, IsProduct, methodConfig: MethodConfig, pid: PID, postData: "Header:" + MethodConfig.Headers + ";data:" + waitSign);
                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["resultCode"] == 0)
                        {
                            var dataResult = (string)contentJO["dataItems"][0]["result"];
                            if (dataResult == "success")
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = string.Format("车场通知失败（result:{0}）", dataResult);
                            }
                        }
                        else if ((int)contentJO["resultCode"] == 113)
                        {
                            string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
                            await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                            // 过期重新获取token
                            token = await LoginForToken();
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