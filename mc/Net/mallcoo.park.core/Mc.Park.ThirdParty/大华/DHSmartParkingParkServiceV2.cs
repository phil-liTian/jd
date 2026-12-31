using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///  供应商：大华. Smart Parking
    ///  https://[ip]:[port]/sp/login 获取accessToken
    ///  与DHSmartParkingParkServiceV1区别，更换数据类型
    /// </summary>
    public class DHSmartParkingParkServiceV2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  
        /// <
        /// /summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public DHSmartParkingParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>
        /// 时间戳转日期
        /// </summary>
        /// <param name="timestamp"></param>
        /// <param name="format">seconds|秒，</param>
        /// <returns></returns>
        public DateTime TimestampToDateTime(string timestamp, string format = "seconds")
        {
            long unixTimeStamp;
            long.TryParse(timestamp, out unixTimeStamp);
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            if (format.Equals("seconds"))
            {
                return startTime.AddSeconds(unixTimeStamp);
            }
            return startTime.AddMilliseconds(unixTimeStamp);
        }

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private async Task Init(string method)
        {
            //Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            //MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            //string headsTemp = MethodConfig.Headers.Replace("{0}", token);
            //MethodConfig.Headers = headsTemp;

            //MethodConfig.UseHttpsVersion = true;
            //MethodConfig.Expect100Continue = false;
        }

        #region Login

        async Task<string> Login()
        {
            string token = string.Empty;
            try
            {
                string cacheKey = string.Format("{0}_{1}_{2}", MallID, PID, "Login");
                if (!string.IsNullOrWhiteSpace(Token))
                {
                    var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                    if (cacheObj != null)
                    {
                        return cacheObj.Token;
                    }
                }

                await Init("Login");

                string methodName = "/sp/login";
                var paramObj = new
                {
                    method = methodName,
                    sessionId = Guid.NewGuid().ToString().Replace("-", ""),
                    info = new
                    {
                        userName = MerchantId,
                        passWord = ParkFeeEncryptKey
                    }
                };

                var result = await HttpRequestUtil.SendRequest(MallID, "Login", new List<string>()
                {
                   JsonConvert.SerializeObject(paramObj)
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["result"] && (int)contentJO["code"] == 200)
                    {
                        if ((string)contentJO["info"]["code"] == "0000" && (bool)contentJO["info"]["success"])
                        {
                            JObject info = (JObject)contentJO["info"];
                            JArray tokenData = (JArray)info["data"];
                            token = (string)tokenData[0]["accessToken"];
                            if (!string.IsNullOrWhiteSpace(Token))
                            {
                                var expires_in = 30 * 60;
                                try
                                {
                                    int.TryParse((string)tokenData[0]["expireInSeconds"], out expires_in);
                                }
                                catch { }
                                var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, token);
                                await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(expires_in));
                            }
                        }
                    }
                }
                return token;
            }
            catch (Exception)
            {
                throw new Exception("获取token失败");
            }
        }


        async Task<string> GetBasicInfo()
        {
            try
            {
                var token = await Login();

                string methodName = "/sp/parkinglot/getBasicInfo";
                var paramObj = new
                {
                    method = methodName,
                    sessionId = token,
                    info = new
                    {
                    }
                };

                var result = await HttpRequestUtil.SendRequest(MallID, "GetBasicInfo", new List<string>()
                {
                   JsonConvert.SerializeObject(paramObj)
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["result"] && (int)contentJO["code"] == 200)
                    {
                        if ((string)contentJO["info"]["code"] == "0000" && (bool)contentJO["info"]["success"])
                        {
                             
                        }
                    }
                }
                return token;
            }
            catch (Exception)
            {
                throw new Exception("获取token失败");
            }
        }

        #endregion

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
                var token = await Login();
                if (string.IsNullOrWhiteSpace(token))
                {
                    err = "登录失败token";
                    result = new ResponseModel<ParkExternCall>();
                    result.Code = 1000;
                    return res;
                }
                //await Init("GetParkingPaymentInfo");
                string methodName = "sp/charge/payCost";
                var paramObj = new
                {
                    method = methodName,
                    sessionId = token,
                    info = new
                    {
                        carNum = plateNo,
                        parkingLotCode = parkId
                    }
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    JsonConvert.SerializeObject(paramObj)
                }
                , 1, IsProduct, methodConfig: MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    //if (!string.IsNullOrWhiteSpace(result.Data.Response) && result.Data.Response.IndexOf("access_token") > -1 && result.Data.Response.IndexOf("invalid") > -1)
                    //{
                    //    string cacheKey = string.Format("{0}_{1}", MallID, "GetToken");
                    //    await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                    //    err = "token失效，请重新缴费";
                    //    return res;
                    //}
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["result"] && (int)contentJO["code"] == 200)
                    {
                        if ((string)contentJO["info"]["code"] == "0000" && (bool)contentJO["info"]["success"])
                        {
                            JObject info = (JObject)contentJO["info"];
                            JArray data = (JArray)info["data"];
                            JObject dataJO = (JObject)data[0];

                            if (dataJO != null)
                            {
                                res.Data = new ParkingFeeInfo()
                                {
                                    FeeId = (string)dataJO["carAccessCurId"],//停车场交易号      
                                    EntryTime = DateTime.Parse((string)dataJO["inParkTime"]),//TimestampToDateTime((string)dataJO["inParkTime"], "ms"),
                                    ParkingMinutes = ((int)dataJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                                    //ParkingTotalFee = ((double)dataJO["receivableMoney"]).ConvertUnit(), // 单位(分)                          
                                    ParkingFee = ((double)dataJO["receivableMoney"]).ConvertUnit(), // 单位(分)
                                    FreeAmount = freeAmount, // 优惠总金额
                                    PaidAmount = dataJO["payedMoney"] != null ? ((double)dataJO["payedMoney"]).ConvertUnit() : 0, // 已经支付过的金额
                                };
                                res.Data.ParkingTotalFee = ((double)dataJO["receivableMoney"]).ConvertUnit() + res.Data.PaidAmount;
                            }
                            else
                            {
                                err = "未查询到相关入场记录";
                            }
                        }
                        else
                        {
                            err = (string)contentJO["info"]["errMsg"];
                        }
                    }
                    else
                    {
                        err = (string)contentJO["info"]["errMsg"];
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var token = await Login();
                        if (string.IsNullOrWhiteSpace(token))
                        {
                            err = "登录失败token";
                            result = new ResponseModel<ParkExternCall>();
                            result.Code = 1000;
                            return res;
                        }
                        int feeTypeV = 9;// 默认全优惠都使用9
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
                            case Park.Enum.PayType.AliNoSec:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.AliMinPay:
                                feeTypeV = 9;
                                break;
                            case Park.Enum.PayType.MpPay:
                                feeTypeV = 16;
                                break;
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxMin:
                            case Park.Enum.PayType.WxPointNoSec:
                                feeTypeV = 10;
                                break;
                        }

                        string methodName = "sp/charge/notify";
                        var paramObj = new
                        {
                            method = methodName,
                            sessionId = token,
                            info = new
                            {
                                carAccessCurId = order.FeeID,
                                carNum = order.PlateNo,
                                consumeMoney = order.ParkingFee.ConvertUnit('/'),
                                consumeTimeStr = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                favorableAmount = ((double)order.TotalDiscount).ConvertUnit('/'),
                                favorabeType = 5,
                                feeAmount = order.OrderPrice.ConvertUnit('/'),
                                feeType = feeTypeV,
                                orderStatus = 3,
                                parkingLotCode = order.ThirdParkCode,
                                serialNumber = order.OrderTradeNo
                            }
                        };

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           JsonConvert.SerializeObject(paramObj)
                        }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\": 200,\"info\": {\"code\": \"0000\",\"errMsg\": \"\",\"success\": true},\"result\": true}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((bool)contentJO["result"] && (int)contentJO["code"] == 200)
                        {
                            if ((string)contentJO["info"]["code"] == "0000" && (bool)contentJO["info"]["success"])
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = "支付停车费失败1";
                            }
                        }
                        else
                        {
                            err = "支付停车费失败";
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