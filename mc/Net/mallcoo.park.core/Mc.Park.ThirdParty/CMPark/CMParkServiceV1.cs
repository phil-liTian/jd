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
    /// CM Park
    /// </summary>
    public class CMParkServiceV1 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public CMParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public string Sign { get; private set; }
        public MethodConfig MethodConfig { get; private set; }

        private async Task SetHeader(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            MethodConfig.UseHttpsVersion = true;
        }

        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();
            await SetHeader("LoginForToken");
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
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    res.Data = (string)contentJO["token"];
                    if (!string.IsNullOrWhiteSpace(Token))
                    {
                        var expires_in = 7000;
                        try
                        {
                            int.TryParse((string)contentJO["expire"], out expires_in);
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
                await SetHeader("GetParkingPaymentInfo");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   token.Data,
                   plateNo,
                   freeAmount.ToString(),
                   freeMinutes.ToString()
                }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject dataJO = JObject.Parse(result.Data.Response);
                    if ((int)dataJO["code"] == 1)
                    {
                        var contentJO = (JObject)dataJO["data"];
                        if ((int)contentJO["present"] == 1)//已在场
                        {
                            DateTime entryTime = DateTime.Now;
                            try
                            {
                                entryTime = Util.TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["timestamp"], 1000);
                            }
                            catch { }
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["id"],//停车场交易号                          
                                EntryTime = entryTime,
                                ParkingMinutes = (int)contentJO["duration"],    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分)                         
                                ParkingFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分)
                                FreeAmount = ((double)contentJO["discount"]), // 优惠总金额
                                PaidAmount = 0, // 已经支付过的金额
                                FeeAttachID = Newtonsoft.Json.JsonConvert.SerializeObject(new FeeAttachIDCMParkOBJ()
                                {
                                    order = (string)contentJO["id"],
                                    duration = (string)contentJO["duration"],
                                    in_at = (string)contentJO["timestamp"]
                                })
                            };
                        }
                        else
                        {
                            err = "车辆未入场";
                        }
                    }
                    else
                    {
                        err = (string)dataJO["error"];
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
                        var token = await LoginForToken();
                        await SetHeader("PayParkingFee");
                        FeeAttachIDCMParkOBJ temp = Newtonsoft.Json.JsonConvert.DeserializeObject<FeeAttachIDCMParkOBJ>(order.FeeAttachID);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            token.Data,
                            order.PlateNo,
                            string.IsNullOrEmpty(order.PayOrderID)? "" : "5253" + order.PayOrderID,
                            order.OrderTradeNo,
                            GetPayedTime(order),
                            order.OrderPrice.ToString(),
                            order.TotalDiscount.ToString(),
                            "停车优惠",
                            GetCreatedTime(order),
                            temp.order,
                            temp.duration,
                            temp.in_at,
                        }, 1, IsProduct, Config, MethodConfig, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["code"] == "1")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["error"];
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
            if (null == order)
            {
                return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 1000).ToString();
            }
            if (order.PayTime.HasValue)
            {
                DateTime df = DateTime.Parse("0001-01-01 00:00:00");
                if (df == order.PayTime.Value)
                {
                    return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 1000).ToString();
                }
                return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(order.PayTime.Value, 1000).ToString();
            }
            return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 1000).ToString();
        }

        private string GetCreatedTime(ParkFeeOrder order)
        {
            return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(order.CreateTime, 1000).ToString();
        }

        #region
        protected class FeeAttachIDCMParkOBJ
        {
            public string order { get; set; }
            public string duration { get; set; }
            public string in_at { get; set; }
        }
        #endregion
    }
}
