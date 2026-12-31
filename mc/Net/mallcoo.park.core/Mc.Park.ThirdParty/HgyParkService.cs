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
    /// GarlandSquare 花果园购物中心 11248,11247
    /// 海豚
    /// </summary>
    public class HgyParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  
        /// </summary>
        /// <param name="mid"></param>
        public HgyParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 登录取令牌
        private async Task<string> LoginForToken()
        {
            string err = string.Empty;

            string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
            var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
            if (cacheObj != null)
            {
                return cacheObj.Token;
            }

            try
            {
                var result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> { }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        var token = (string)contentJO["token"];
                        cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, token);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddDays(30));
                        return token;
                    }
                    else
                    {
                        err = (string)contentJO["code"];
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
            throw new Exception(!string.IsNullOrEmpty(err) ? err : "获取token异常");
        }
        #endregion


        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private async Task<InterfaceConfig> SetHeader(string method, string token)
        {
            var config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            var methodConfig = config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            methodConfig.Headers = string.Format(methodConfig.Headers, token);
            return config;
        }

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
                var config = await SetHeader("GetParkingPaymentInfo", token);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                   plateNo,
                   barcode??""//目前是手机号
                }, 1, IsProduct, pid: PID, config: config, postData: "token:" + token);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        /*"payStatus": 3              //0,不需要支付;
                                //1,未支付,且需支付;
                                //2,未支付,但是使用优惠券抵扣掉，不需支付;
                                //3,未支付,但是使用优惠券抵扣掉，需支付抵扣不足的情况;
                                //4,已支付,未超时;
                                //5,已支付,且已超时，需要补缴
                                //6,不需支付,但是使用优惠券抵扣掉，不需支付;*/
                        //if ((int)contentJO["payStatus"] == 1 || (int)contentJO["payStatus"] == 3)
                        //{
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["orderNo"],//停车场交易号   
                            PlateNo = string.IsNullOrEmpty((string)contentJO["plate"]) ? "" : plateNo,
                            Barcode = barcode,
                            EntryTime = DateTime.Parse((string)contentJO["enterTime"]),//入场时间
                            ParkingMinutes = (int)(DateTime.Now - DateTime.Parse((string)contentJO["enterTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalPrice"] * 100.0, // 单位(分)                          
                            ParkingFee = ((double)contentJO["unpayPrice"] + (double)contentJO["discountPrice"]) * 100.0, // 单位(分)
                            FreeAmount = (double)((decimal)contentJO["discountAmount"] * (decimal)100.0 + (decimal)freeAmount), //不支持自算金额优惠 // 优惠总金额单位(分) 
                            PaidAmount = (double)((decimal)contentJO["payedPrice"] * (decimal)100.0), // 已经支付过的金额
                        };
                        //}
                        //else
                        //{
                        //    err = "不需要支付";// (string)contentJO["message"];
                        //}
                    }
                    else if ((int)contentJO["code"] == 30000 || (int)contentJO["code"] == 30001)//token30天过期，当接口返回 30000，登录超时，30001，账号异常时候，需要重新获取token
                    {
                        string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
                        await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                        return await GetParkingPaymentInfo(plateNo, barcode, cardNo, memberCardID, memberCardNo, memberMobile, freeMinutes, freeAmount, couponId, parkId);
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

                string payType = "54";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                        payType = "53";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "52";
                        break;
                }

                var token = await LoginForToken();
                var config = await SetHeader("PayParkingFee", token);
                //对象处理
                var deduction = new List<object>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        var model = new
                        {
                            Amount = item.Amount,
                            Identify = item.Identify,
                            Minutes = item.Minutes,
                            Type = (int)item.Type
                        };
                        deduction.Add(model);
                    }
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                        order.FeeID,
                        order.ThirdParkCode,
                        order.PlateNo,
                        payType,
                        order.OrderTradeNo,
                        order.Barcode ?? "",
                        (order.ParkingFee).ToString(),
                        (order.OrderPrice).ToString(),
                        (order.TotalDiscount).ToString(),
                        Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                        order.MemberInfo == null || string.IsNullOrEmpty(order.MemberInfo.CardNo) ?"":order.MemberInfo.CardNo
                        }, 1, IsProduct, pid: PID, config: config, postData: "token:" + token);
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
                        if ((int)contentJO["code"] == 200)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else if ((int)contentJO["code"] == 30000 || (int)contentJO["code"] == 30001)//token30天过期，当接口返回 30000，登录超时，30001，账号异常时候，需要重新获取token
                        {
                            string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
                            await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                            return await PayParkingFee(order);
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

