using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Nest;
using Newtonsoft.Json;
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
    ///  猫酷商城济南⻋场对接
    /// 地址：http://kctest.rkpcn.com
    //账号：mall
    //密码：
    //ZS9ztzPuREG3uGUuanh3vg5xsbUZhcZL6ypL7bHAJPUSqp8a7q+cVgD4G5UfKqPahgaF0LLqLpaPzcSEl5OngW5+wTVyIomdRo76++EWYZrgRNC2eFI+v189ymEyhdwhr8KQhA4BrlYTp3Vol8PXdI4ty3ahTQ9n3tQH1K3TjTE=
    /// </summary>
    public class RKPCNParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public RKPCNParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region Init

        private async Task Init(string method, string token = "")
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            if (method.ToUpper() != "GetToken".ToUpper())
            {
                string headsTemp = MethodConfig.Headers.Replace("{0}", token);
                MethodConfig.Headers = headsTemp;
            }
            MethodConfig.UseHttpsVersion = true;
            MethodConfig.Expect100Continue = false;
        }

        #endregion

        #region 获取Token

        public async Task<string> GetToken()
        {
            string token = string.Empty;
            try
            {
                string cacheKey = string.Format("{0}_{1}", MallID, "GetToken");
                if (!string.IsNullOrWhiteSpace(Token))
                {
                    var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                    if (cacheObj != null)
                    {
                        return cacheObj.Token;
                    }
                }

                var result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>() 
                {
                    MerchantId,
                    ParkFeeEncryptKey
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        token = (string)contentJO["data"]["token"];
                        if (!string.IsNullOrWhiteSpace(Token))
                        {
                            var expires_in = 7000;
                            try
                            {
                                int.TryParse((string)contentJO["data"]["expire"], out expires_in);
                            }
                            catch { }
                            var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, token);
                            await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(expires_in));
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
                var token = await GetToken();
                await Init("GetParkingPaymentInfo", token);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkId.ToString(),
                   plateNo
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));

                if (result.Code == 1)
                {
                    JObject contentJORes = JObject.Parse(result.Data.Response);
                    if ((int)contentJORes["code"] == 0)
                    {
                        var contentJO = (JObject)contentJORes["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = freeAmount + (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJORes["msg"];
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
                var token = await GetToken();
                await Init("PayParkingFee", token);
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
                        var deduction = GetCommonDetails(order);
                        var memberInfoHtml = Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo);
                        //if (string.IsNullOrWhiteSpace(memberInfoHtml))
                        //{
                        //    memberInfoHtml = memberInfoHtml.Replace("\"", "\\\"");
                        //}
                        var deductionHtml = Newtonsoft.Json.JsonConvert.SerializeObject(deduction);
                        //if (string.IsNullOrWhiteSpace(deductionHtml))
                        //{
                        //    deductionHtml = deductionHtml.Replace("\"", "\\\"");
                        //}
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
                           deductionHtml,
                           order.PayChannel.ToString(),
                           payType,
                          memberInfoHtml,
                        }, 1, IsProduct, methodConfig: MethodConfig, pid: PID, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["code"] == 0)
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

        #region
        private List<Deduction_Common> GetCommonDetails(ParkFeeOrder order)
        {
            var deduction = new List<Deduction_Common>();
            if (order.DeductionDetails?.Count > 0)
            {
                foreach (var item in order.DeductionDetails)
                {
                    string rightsName = "";
                    if (int.Parse(item.OrderRecord) <= 10)
                    {
                        rightsName = GetModelValue(string.Concat("StandardFeeName", item.OrderRecord), order);
                    }
                    else
                    {
                        rightsName = GetModelValue(string.Concat("CustomFeeName", item.OrderRecord), order);
                    }
                    deduction.Add(new Deduction_Common
                    {
                        Type = int.Parse(item.OrderRecord),
                        TypeName = rightsName,
                        Identify = item.Identify,
                        Amount = item.Amount,
                        Minutes = item.Minutes
                    });
                }
            }
            return deduction;
        }


        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #endregion

        #endregion

    }
}