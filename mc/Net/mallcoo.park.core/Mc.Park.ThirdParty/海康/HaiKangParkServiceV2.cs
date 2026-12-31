using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 海康，用密钥，有登录版 V1，与 HaiKangParkServiceV1通知的时间格式不同
    /// </summary>
    public class HaiKangParkServiceV2 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HaiKangParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public string Sign { get; private set; }
        public MethodConfig MethodConfig { get; private set; }

        private async Task SetHeader(string method, string token)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string appKey = string.Empty;
            string appSecret = string.Empty;
            string header = string.Format(MethodConfig.Headers, token);
            MethodConfig.Headers = header;
        }

        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            string cacheKey = string.Format("{0}_{1}", MallID, "LoginForToken");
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
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId,
                    ParkFeeEncryptKey
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    res.Data = (string)contentJO["access_token"];
                    if (!string.IsNullOrWhiteSpace(Token))
                    {
                        var expires_in = 7000;
                        try
                        {
                            int.TryParse((string)contentJO["expires_in"], out expires_in);
                        }
                        catch { }
                        var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, res.Data);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(expires_in));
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
                var token = await LoginForToken();
                await SetHeader("GetParkingPaymentInfo", token.Data);

                var pars = new Dictionary<string, object>();
                pars.Add("plateNo", plateNo);
                var postdata = JsonConvert.SerializeObject(pars);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   postdata
                }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "200")
                    {
                        var dataJO = contentJO["data"];
                        DateTime entryTime = DateTime.Now;
                        try
                        {
                            entryTime = Util.TimeHelper.ConvertUnixTimeStampToDateTime((string)dataJO["enterTime"]);
                        }
                        catch {}
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["billCode"],//停车场交易号                          
                            EntryTime = entryTime,
                            ParkingMinutes = (int)dataJO["parkPeriodTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["totalCost"]), // 单位(分)                         
                            ParkingFee = ((double)dataJO["payMoney"]), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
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
            //Init("PayParkingFee");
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
                        var token = await LoginForToken();
                        await SetHeader("PayParkingFee", token.Data);
                        string payType = "7";
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
                            case Park.Enum.PayType.AliNoSec:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.AliMinPay:
                                payType = "2";
                                break;
                            case Park.Enum.PayType.UnionPayAllWay:
                            case Park.Enum.PayType.UnionPay:
                            case Park.Enum.PayType.UnionPayControl:
                                payType = "5";
                                break;
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.MpPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.UmsWxPay:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxPointNoSec:
                            case Park.Enum.PayType.WxMin:
                                payType = "3";
                                break;
                        }

                        var pars = new Dictionary<string, object>();
                        pars.Add("billNo", order.FeeID);
                        pars.Add("thirdBillNo", order.OrderTradeNo);
                        pars.Add("payTime", GetPayedTime(order));
                        pars.Add("payType", payType);
                        pars.Add("payMoney", order.OrderPrice);
                        var postdata = JsonConvert.SerializeObject(pars);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postdata
                        }, 1, IsProduct, Config, MethodConfig, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"200\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["code"] == "200")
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

        private string GetPayedTime(ParkFeeOrder order)
        {
            string now = DateTime.Now.ToString("yyyyMMddHHmmss");
            if (null == order)
            {
                return now;
            }
            if (order.PayTime.HasValue)
            {
                DateTime df = DateTime.Parse("0001-01-01 00:00:00");
                if (df == order.PayTime.Value)
                {
                    return now;
                }
                return order.PayTime.Value.ToString("yyyyMMddHHmmss");
            }
            return now;
        }

    }
}
