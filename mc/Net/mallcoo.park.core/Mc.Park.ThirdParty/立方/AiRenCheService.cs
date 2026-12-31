using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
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
    /// https://www.airenche.com/
    /// AI 人车管理平台开放接口规范--车场部分
    /// </summary>
    public class AiRenCheService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public AiRenCheService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        public MethodConfig MethodConfig { get; private set; }

        #region 加密等操作

        private async Task SetHeadCookie(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            var stamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now);
            var sign = EncryptHelper.StrToMd5All($"{stamp}{ParkFeeEncryptKey}").ToLower();
            MethodConfig.Cookie = $"stamp={stamp};sign={sign}";
        }


        /// <summary>
        ///  
        /// </summary>
        /// <param name="dic"></param>
        /// <returns></returns>
        public static Tuple<string, string> GetSign(Dictionary<string, string> dic)
        {
            string result = string.Empty;
            StringBuilder content = new StringBuilder();
            if (dic != null)
            {
                foreach (var item in dic)
                {
                    content.AppendFormat($"{item.Key}={item.Value}&");
                }
                result = EncryptHelper.StrToMd5All($"{content.ToString().TrimEnd('&')}").ToLower();
            }
            return new Tuple<string, string>(result, content.ToString().TrimEnd('&'));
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
                //string cacheKey = string.Format("{0}_{1}_{2}", MallID, "APICreateTmpOrder", plateNo);
                //if (!string.IsNullOrWhiteSpace(Token))
                //{
                //    var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                //    if (cacheObj != null)
                //    {
                //        var tempR = cacheObj.Token;
                //        var dataR = Newtonsoft.Json.JsonConvert.DeserializeObject<ParkingFeeInfo>(tempR);
                //        // 注意要修改优惠金额，猫酷算的金额优惠，每次需要用实时优惠金额
                //        dataR.FreeAmount = freeAmount;
                //        res.Data = dataR;
                //        return res;
                //    }
                //}
                var data = new
                {
                    sid = parkId,
                    rid = MerchantId,
                    carno = plateNo
                };
                await SetHeadCookie("GetParkingPaymentInfo");
                var dataParam = Newtonsoft.Json.JsonConvert.SerializeObject(data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                  dataParam,
                  parkId,
                  $"&rid={MerchantId}&carno={WebUtility.UrlEncode(plateNo)}"
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID, postData: MethodConfig.Cookie);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["result"] == 0)
                    {
                        var dataInfo = (JObject)(contentJO["data"]);
                        int ParkingMinutes = 0;
                        DateTime EntryTime = DateTime.Now;
                        try
                        {
                            var parkSec = (int)dataInfo["parktime"];
                            ParkingMinutes = (int)Math.Ceiling(parkSec / (double)60.0);
                            EntryTime = EntryTime.AddSeconds(-parkSec);
                        }
                        catch { }
                        res.Data = new ParkingFeeInfo()
                        {
                           // FeeId = (string)dataInfo["tradeno"],//订单号
                            EntryTime = EntryTime,
                            ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataInfo["price"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataInfo["price"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                        };
                        //if (!string.IsNullOrWhiteSpace(Token))
                        //{
                        //    // 成功的情况下记录下缓存信息，3s内使用
                        //    var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, Newtonsoft.Json.JsonConvert.SerializeObject(res.Data));
                        //    await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(3));
                        //}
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
                // 预下单, 调整到查费时候进行。
                var orderSubmit = await APICreateTmpOrder(order.ThirdParkCode, order.PlateNo);
                if (orderSubmit.Code == -1)
                {
                    err = orderSubmit.Message;
                    return res;
                }
                string tradeno = orderSubmit.Data;
                //string tradeno = order.FeeID;
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = string.Empty;//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "ALIPAY";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = "WECHAT";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                int version = 1;
                int resultValue = 0;
                string paytime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyyMMddHHmmss") : DateTime.Now.ToString("yyyyMMddHHmmss");
                var totalAmount = (int)order.ParkingFee;

                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("pay_type", payType);
                dic.Add("paytime", paytime);
                dic.Add("total_amount", totalAmount.ToString());
                dic.Add("tradeno", tradeno);
                dic.Add("version", version.ToString());
                dic.Add("key", ParkFeeEncryptKey);
                var sign = GetSign(dic);

                var data = new
                {
                    result = resultValue,
                    msg = "success",
                    version = version,
                    paytime = paytime,
                    tradeno = tradeno,
                    pay_type = payType,
                    total_amount = totalAmount,
                    sign = sign.Item1
                };

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            Newtonsoft.Json.JsonConvert.SerializeObject(data),
                            order.ThirdParkCode
                        }, 1, IsProduct, pid: PID, postData: sign.Item2);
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

                        if ((string)contentJO["code"] == "success")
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


        private async Task<ResponseModel<string>> APICreateTmpOrder(string parkId, string plateNo)
        {
            string err = string.Empty;
            ResponseModel<string> res = new ResponseModel<string>();
            res.Code = -1;
            var data = new
            {
                sid = parkId,
                rid = MerchantId,
                carno = plateNo
            };
            await SetHeadCookie("APICreateTmpOrder");
            var dataParam = Newtonsoft.Json.JsonConvert.SerializeObject(data);

            var result = await HttpRequestUtil.SendRequest(MallID, "APICreateTmpOrder", new List<string> {
                    dataParam,
                    parkId,
                    $"&rid={MerchantId}&carno={WebUtility.UrlEncode(plateNo)}"
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((int)contentJO["result"] == 0)
                {
                    var dataInfo = (JObject)(contentJO["data"]);
                    res.Code = 1;
                    res.Data = (string)dataInfo["tradeno"];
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
            res.Message = err;
            return res;
        }
        #endregion

    }
}