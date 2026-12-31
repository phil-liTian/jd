using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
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
    /// 成都九方
    /// </summary>
    public class CD9FParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///
        /// </summary>
        /// <param name="mid"></param>
        public CD9FParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 登录加密
        private async Task<Tuple<string, string>> GetAppKey()
        {

            var obj = new
            {
                userName = MerchantId,
                password = Token,
            };
            var result = await HttpRequestUtil.SendRequest(MallID, "GetAppKey", new List<string> {
                    JsonConvert.SerializeObject(obj)
                }, 1, IsProduct, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((int)contentJO["code"] == 0)
                {
                    return new Tuple<string, string>((string)contentJO["data"][0]["appId"], (string)contentJO["data"][0]["key"]);
                }
                else
                {
                    throw new Exception((string)contentJO["msg"]);
                }
            }
            else
            {
                throw new Exception(string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message);
            }
        }
        private async Task<MethodConfig> GetMethodConfig(string method)
        {
            var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == method);
            var obj = await GetAppKey();
            var rondom = new Random();
            var r = rondom.Next(10000, 90999).ToString();
            var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
            var sign = EncryptHelper.StrToMd5All($"random{r}timestamp{timestamp}key{obj.Item2.ToLower()}");
            string headsTemp = methodconfig.Headers.Replace("{0}", obj.Item1).Replace("{1}", r).Replace("{2}", timestamp).Replace("{3}", sign);
            methodconfig.Headers = headsTemp;
            return methodconfig;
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
                List<object> couponList = new List<object>();
                if (freeMinutes > 0)
                {
                    var coupon = new
                    {
                        couponName = "时长优惠",
                        couponWay = "MINUSHOUR",
                        couponMoney = Math.Round((decimal)freeMinutes / 60, 2),
                        couponNum = memberCardID ?? Guid.NewGuid().ToString().Replace("-", "")
                    };
                    couponList.Add(coupon);
                }
                if (freeAmount > 0)
                {
                    var coupon = new
                    {
                        couponName = "金额优惠",
                        couponWay = "MINUSMONEY",
                        couponMoney = Math.Round((decimal)freeAmount / 100, 2),
                        couponNum = memberCardID ?? Guid.NewGuid().ToString().Replace("-", "")
                    };
                    couponList.Add(coupon);
                }

                var paramStr = JsonConvert.SerializeObject(new
                {
                    plateNumber = plateNo,
                    //coupons = couponList
                });
                var methodConfig = await GetMethodConfig("GetParkingPaymentInfo");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                    paramStr
                }, 1, IsProduct, pid: PID, methodConfig: methodConfig);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "0")
                    {
                        JObject dataJO = (JObject)contentJO["data"];
                        var serviceTime = 0;
                        #region 停车时长计算

                        try
                        {
                            string ParkingMinutesStr = (string)dataJO["stopTime"];
                            if (!string.IsNullOrWhiteSpace(ParkingMinutesStr))
                            {
                                if (ParkingMinutesStr.IndexOf("年") > -1)
                                {
                                    int yearIndex = ParkingMinutesStr.IndexOf("年");
                                    string year = ParkingMinutesStr.Substring(0, yearIndex + 1);
                                    int.TryParse(year.Replace("年", ""), out int yearInt);
                                    serviceTime += yearInt * 365 * 24 * 60;
                                    ParkingMinutesStr = ParkingMinutesStr.Substring(yearIndex + 1);
                                }
                                if (ParkingMinutesStr.IndexOf("天") > -1)
                                {
                                    int dayIndex = ParkingMinutesStr.IndexOf("天");
                                    string day = ParkingMinutesStr.Substring(0, dayIndex + 1);
                                    int.TryParse(day.Replace("天", ""), out int dayInt);
                                    serviceTime += dayInt * 24 * 60;
                                    ParkingMinutesStr = ParkingMinutesStr.Substring(dayIndex + 1);
                                }
                                if (ParkingMinutesStr.IndexOf("小时") > -1)
                                {
                                    int hourIndex = ParkingMinutesStr.IndexOf("小时");
                                    string hour = ParkingMinutesStr.Substring(0, hourIndex + 2);
                                    int.TryParse(hour.Replace("小时", ""), out int hourInt);
                                    serviceTime += hourInt * 60;
                                    ParkingMinutesStr = ParkingMinutesStr.Substring(hourIndex + 2);
                                }
                                if (ParkingMinutesStr.IndexOf("分") > -1)
                                {
                                    int minuteIndex = ParkingMinutesStr.IndexOf("分");
                                    string minute = ParkingMinutesStr.Substring(0, minuteIndex + 1);
                                    int.TryParse(minute.Replace("分", "").Replace("分钟", ""), out int minuteInt);
                                    serviceTime += minuteInt;
                                }
                            }
                        }
                        catch { }
                        #endregion

                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["payNo"],//停车场交易号   
                            EntryTime = DateTime.Parse((string)dataJO["inTime"]),//入场时间
                            ParkingMinutes = serviceTime,
                         //   ParkingMinutes = (int)dataJO["serviceTime"] / 60,    // 停车时长（分钟） 没值需要计算
                            ParkingTotalFee = (double)dataJO["chargeTotal"], // 单位(分)                          
                            ParkingFee = ((double)dataJO["discountAmount"] + (double)dataJO["charge"]), // 单位(分)
                            FreeAmount = (double)dataJO["discountAmount"] + freeAmount,
                            PaidAmount = 0,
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

                var methodconfig = await GetMethodConfig("PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {

                    if (order.ParkingFee > 0)
                    {
                        string payType = "OTHER";//修改的是PayTypeDict
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.AliNoSec:
                            case Park.Enum.PayType.AliMinPay:
                                payType = "ZFB";
                                break;
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.MpPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxMin:
                                payType = "WX";
                                break;
                            case Park.Enum.PayType.Cash:
                                payType = "XJ";
                                break;
                        }
                        var paramStr = JsonConvert.SerializeObject(new
                        {
                            payNo = order.FeeID,
                            payType = payType,
                            chargeTime= (order.PayTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss"),
                            charge = (int)order.OrderPrice
                        });
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                           paramStr
                        }, 1, IsProduct, pid: PID, methodConfig: methodconfig);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"dataItems\":[{\"attributes\":{\"retCode\":\"0\"}}],\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((string)contentJO["code"] == "0")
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

