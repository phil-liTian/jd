using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Nest;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 车场供应商-赛泊停车系统
    /// 文档内容：无文档
    /// </summary>
    public class SaiBoNoParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mid"></param>
        public SaiBoNoParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
        }
        #endregion

        #region 登录

        public async Task<string> GetToken()
        {
            string cacheKey = string.Format("{0}_{1}_{2}", MallID, PID, "ParkToken");
            if (!string.IsNullOrWhiteSpace(Token))
            {
                var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                if (cacheObj != null)
                {
                    return cacheObj.Token;
                }
            }
           
            string token = string.Empty;
            var result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>()
            {
                MerchantId,
                ParkFeeEncryptKey
            }, 1, IsProduct, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((int)contentJO["subCode"] == 1000 || (int)contentJO["subCode"] == 0)
                {
                    try
                    {
                        token = (string)contentJO["bizContent"];
                    }
                    catch (Exception)
                    {
                        token = (string)contentJO["data"]["bizContent"];
                    }
                    if (!string.IsNullOrWhiteSpace(Token))
                    {
                        var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, token);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddHours(110));
                    }
                }
                else
                {
                    throw new Exception($"{contentJO["subCode"]}");
                }
            }
            return token;
        }

        #endregion


        #region 初始化头部
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public MethodConfig MethodConfig { get; private set; }

        private async Task<string> Init(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            var token = await GetToken();

            string headsTemp = MethodConfig.Headers.Replace("{a}", token);
            MethodConfig.Headers = headsTemp;
            return token;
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
                var token = await Init("GetParkingPaymentInfo");
                int freehour = freeMinutes / 60;
                var paramObj = new
                {
                    plateId = plateNo,
                    hour = freehour
                };

                string dataStr = Newtonsoft.Json.JsonConvert.SerializeObject(paramObj);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   dataStr
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 1000)
                    {
                        var inTime = DateTime.Parse((string)contentJO["data"]["inTime"]);
                        var outTime = DateTime.Parse((string)contentJO["data"]["outTime"]);
                        // 计算停车时长
                        TimeSpan parkingDuration = outTime - inTime;
                        int minutes = (int)parkingDuration.TotalMinutes;
                        var parkFee = (double)contentJO["data"]["payCharge"];
                        double hourFree = 0;
                        try
                        {
                            if (freeMinutes > 0)
                            {
                                hourFree = (double)contentJO["data"]["hourMoney"];
                            }
                        }
                        catch { }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["data"]["orderId"],//停车场交易号                          
                            EntryTime = inTime,
                            ParkingMinutes = minutes,    // 停车时长（分钟）
                            ParkingTotalFee = parkFee, // 单位(分)                          
                            ParkingFee = parkFee, // 单位(分)
                            FreeAmount = freeAmount + hourFree, // 优惠总金额
                            FeeAttachID = (string)contentJO["data"]["outTime"]
                        };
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                int payType = 51;//修改的是PayTypeDict
                //switch (order.PayType)
                //{
                //    case Park.Enum.PayType.AliAppPay:
                //    case Park.Enum.PayType.AliWapPay:
                //    case Park.Enum.PayType.AliPay:
                //    case Park.Enum.PayType.AliPayWap:
                //    case Park.Enum.PayType.AliNoSec:
                //    case Park.Enum.PayType.AliJsPay:
                //    case Park.Enum.PayType.AliMinPay:
                //        payType = 3;
                //        break;
                //    case Park.Enum.PayType.WeixinPay:
                //    case Park.Enum.PayType.MpPay:
                //    case Park.Enum.PayType.WftWx:
                //    case Park.Enum.PayType.WxNoSec:
                //    case Park.Enum.PayType.WxPointNoSec:
                //    case Park.Enum.PayType.WxMin:
                //        payType = 2;
                //        break;
                //}
                var token = await Init("PayParkingFee");
                var paramObj = new
                {
                    orderId = order.FeeID,
                    plateId = order.PlateNo,
                    parkId = order.ThirdParkCode,
                    parkName = order.ParkName,
                    openId = "",
                    payMode = payType,
                    payTime = order.FeeAttachID,
                    realCharge = (order.ParkingFee).ToString("#0.##"),
                    payCharge = (order.ParkingFee).ToString("#0.##"),
                    //couponId = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now),
                    //couponMoney = order.TotalDiscount,
                    tagId = order.OrderTradeNo,
                };

                string dataStr = Newtonsoft.Json.JsonConvert.SerializeObject(paramObj);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           dataStr
                        }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code \": 1000,\"msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["code"] == 1000)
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
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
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
                return order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            return now;
        }
    }
}
