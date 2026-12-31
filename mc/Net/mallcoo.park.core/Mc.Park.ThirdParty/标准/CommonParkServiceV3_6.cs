using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 标准版包含登录,返回值为XML形式
    /// </summary>
    public class CommonParkServiceV3_6 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 商场ID 11407
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public CommonParkServiceV3_6(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }

        public MethodConfig MethodConfig { get; private set; }

        #endregion

        #region

        private async Task SetHeader(string method, string token)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            if (MethodConfig != null)
            {
                if (method == "LoginForToken")
                {
                    MethodConfig.UserAgent = "空";
                }
                else
                {
                    string header = string.Format(MethodConfig.Headers, token);
                    MethodConfig.Headers = header;
                }
                MethodConfig.Expect100Continue = false;
            }
            
        }

        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();
            
            try
            {
                string cacheKey = string.Format("{0}_{1}", MallID, "access_token");
                var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                if (cacheObj != null)
                {
                    res.Data = cacheObj.Token;
                    return res;
                }

                await SetHeader("LoginForToken", "");
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId,
                    ParkFeeEncryptKey,
                    TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString()
            }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    JObject Data = (JObject)contentJO["data"];
                    res.Data = (string)Data["Authorization"];

                    cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, res.Data);
                    await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(60));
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
                if (string.IsNullOrWhiteSpace(token.Data))
                {
                    err = "请检查token问题";
                    return res;
                }
                await SetHeader("GetParkingPaymentInfo", token.Data);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkId.ToString(),
                   plateNo,
                   barcode,
                   freeMinutes.ToString(),
                   freeAmount.ToString()
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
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
                var token = await LoginForToken();
                if (string.IsNullOrWhiteSpace(token.Data))
                {
                    err = "请检查token问题";
                    res.Data = false;
                    return res;
                }
                await SetHeader("PayParkingFee", token.Data);
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

                        //对象处理
                        var deduction = new List<DeductionDetail_WS>();
                        if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        {
                            foreach (var item in order.DeductionDetails)
                            {
                                DeductionDetail_WS model = new DeductionDetail_WS();
                                model.Amount = item.Amount;
                                model.Identify = item.Identify;
                                model.Minutes = item.Minutes;
                                model.Type = item.Type;
                                deduction.Add(model);
                            }
                        }

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.ThirdParkCode,
                           order.FeeID,
                           order.OrderTradeNo,
                           order.PaymentPlatformTradeNo,
                           order.PlateNo,
                           order.Barcode,
                           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           order.PayChannel.ToString(),
                           payType,
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),
                        }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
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

                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["resMsg"];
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
