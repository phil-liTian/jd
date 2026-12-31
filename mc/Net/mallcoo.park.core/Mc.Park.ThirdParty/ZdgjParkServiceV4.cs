using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 道尔
    /// 优惠金额+猫酷优惠金额+实收金额 = 应收
    /// </summary>
    public class ZdgjParkServiceV4 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  
        /// </summary>
        /// <param name="mid"></param>
        public ZdgjParkServiceV4(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 登录取令牌
        private async Task<string> LoginForToken(string parkId)
        {
            string err = string.Empty;

            string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
            var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
            if (cacheObj != null)
            {
                return cacheObj.Token;
            }
            var result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    parkId
                }, 1, IsProduct, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((int)contentJO["status"] == 1)
                {
                    cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, (string)contentJO["data"]);
                    await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(110));
                    return (string)contentJO["data"];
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
            throw new Exception(err);
        }

        private async Task<MethodConfig> GetConfig(string method, string parkId)
        {
            var token = await LoginForToken(parkId);
            var config = Config.MethodConfigs.Find(x => x.Method == method);
            config.Headers = string.Format(config.Headers, token);
            return config;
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
                var config = await GetConfig("GetParkingPaymentInfo", parkId);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                   parkId,
                   plateNo
                }, 1, IsProduct, methodConfig: config, pid: PID);
                if (result.Code == 1)
                {
                    if (result.Data.Response.Contains("token invalid"))
                    {
                        string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
                        await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                        err = "网络错误，请重试";
                    }
                    else
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["head"]["status"] == 1)
                        {
                            var body = contentJO["body"];
                            if (body != null)
                            {
                                res.Data = new ParkingFeeInfo()
                                {
                                    FeeId = "",//停车场交易号   
                                    PlateNo = plateNo,
                                    Barcode = barcode,
                                    EntryTime = DateTime.Parse(DateTime.Parse((string)body["inTime"]).ToString("yyyy-MM-dd HH:mm:ss")),//入场时间
                                    ParkingMinutes = (int)body["chargeDuration"],    // 停车时长（分钟）
                                    ParkingTotalFee = (double)body["amount"] * 100.0, // 单位(分)                          
                                    ParkingFee = ((double)body["payCharge"] + (double)body["discountAmount"]) * 100.0, // 单位(分)
                                    FreeAmount = ((double)body["discountAmount"] * 100.0) + freeAmount, // 优惠总金额单位(分) 
                                    PaidAmount = 0, // 已经支付过的金额
                                };
                            }
                            else
                            {
                                err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
                            }
                        }
                        else
                        {
                            err = (string)contentJO["head"]["message"];
                        }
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

                string payType = "1";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "1";
                        break;
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    var config = await GetConfig("PayParkingFee", order.ThirdParkCode);

                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                        order.ThirdParkCode,
                        order.PlateNo,
                        order.EntryTime,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        order.ParkingMinutes.ToString(),
                        ((decimal)order.ParkingFee/100m).ToString(),
                        ((decimal)order.TotalDiscount/100m).ToString(),
                        payType,
                        order.OrderTradeNo,
                        ((decimal)order.OrderPrice/100m).ToString(),
                    }, 1, IsProduct, methodConfig: config, pid: PID);

                    if (result.Code == 1)
                    {
                        if (result.Data.Response.Contains("token invalid"))
                        {
                            string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
                            await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                            err = "网络错误，请重试";
                        }
                        else
                        {
                            JObject contentJO = JObject.Parse(result.Data.Response);
                            if ((int)contentJO["head"]["status"] == 1)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)contentJO["head"]["msg"];
                            }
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

