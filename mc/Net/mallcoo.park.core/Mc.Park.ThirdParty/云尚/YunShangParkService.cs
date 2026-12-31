using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Microsoft.AspNetCore.DataProtection;
using MongoDB.Bson;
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
     /// 供应商：云尚
     /// </summary>
    public class YunShangParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public YunShangParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public MethodConfig MethodConfig { get; private set; }

        #region 加密
        private class dataRes
        {
            public string sign { get; set; }
            public string nonce { get; set; }
            public long timestamp { get; set; }
            public string encrypteData { get; set; }
            public string jsonString { get; set; }
        }
        private async Task<dataRes> GetData(string method, Dictionary<string, object> dataParam)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
             
            var appid = MerchantId;
            long timestamp = YunShangAESUtil.getTimeStamp();
           // timestamp = 1748054153346;

            SortedDictionary<string, string> pars = new SortedDictionary<string, string>();
            pars.Add("appid", appid);
            pars.Add("timestamp", timestamp.ToString());
            var sign = YunShangAESUtil.Sign(ParkFeeEncryptKey, pars);

            //随机字符串
            var nonce = YunShangAESUtil.GetRandomNonce(12);
            //nonce = "A8z/RG/cmiboOqgv";
            nonce = nonce.Substring(0, Math.Min(12, nonce.Length));

            dataParam = dataParam.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
            string jsonString = JsonConvert.SerializeObject(dataParam);
            var encrypteData = YunShangAESUtil.Encrypt(jsonString, nonce, ParkFeeEncryptKey);

            var res = new dataRes()
            {
                sign = sign,
                nonce = nonce,
                timestamp = timestamp,
                encrypteData = encrypteData,
                jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(pars)
            };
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
                var data = new Dictionary<string, object>();
                data.Add("parkId", parkId);
                data.Add("carNumber", plateNo);

                var signRes = await GetData("GetParkingPaymentInfo", data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    MerchantId,
                    signRes.sign,
                    signRes.nonce,
                    signRes.timestamp.ToString(),
                    signRes.encrypteData
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(data) + "|" + signRes.jsonString);

                if (result.Code == 1)
                {
                    var resultDataResponse = result.Data.Response;
                    JObject contentJO = JObject.Parse(resultDataResponse);
                    if ((int)contentJO["code"] == 200)
                    {
                        var dataJO = (JObject)contentJO["data"];
                        DateTime inTime = DateTime.Now;
                        string FeeAttachIDStr = string.Empty;
                        try
                        {
                            DateTime.TryParse((string)dataJO["inTime"], out inTime);
                            try
                            {
                                FeeAttachIDStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                                {
                                    EntryTime = inTime,
                                    ParkingMinutes = (int)dataJO["durationTime"]
                                });
                            }
                            catch { }
                        }
                        catch (Exception)
                        {
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["orderCode"],//停车场交易号             
                            EntryTime = inTime,
                            ParkingMinutes = (int)dataJO["durationTime"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJO["realAmount"], // 单位(分)                          
                            ParkingFee = (double)dataJO["realAmount"], // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0,
                            FeeAttachID = FeeAttachIDStr // 查下定制优惠所需信息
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                int payType = 0;//修改的是PayTypeDict
                string pay_type_name = "wechat";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = 10401;
                        pay_type_name = "alipay";
                        break;
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = 10301;
                        pay_type_name = "wechat";
                        break;
                }

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var data = new Dictionary<string, object>(); 
                        data.Add("orderCode", order.FeeID);
                        data.Add("parkId", order.ThirdParkCode); 
                        data.Add("carNumber", order.PlateNo);
                        data.Add("amountReceivable", order.ParkingFee.ToString());
                        data.Add("amountReal", (order.OrderPrice - order.ChargeAmount).ToString());
                        data.Add("amountReduce", order.TotalDiscount.ToString());  
                        data.Add("durationTime", order.ParkingMinutes.ToString());
                        data.Add("outTradeNo", order.OrderTradeNo);
                        if (order.OrderPrice - order.ChargeAmount > 0)
                        {
                            data.Add("wxTradeNo", order.PaymentPlatformTradeNo);
                        }
                        data.Add("payTime", order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        var nowHandleTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        data.Add("handleTime", nowHandleTime);
                        data.Add("payChannel", pay_type_name);
                        data.Add("payKind", "applet");
                        data.Add("remark", "云尚小程序支付");
                        if (order.TotalDiscount > 0)
                        {
                            data.Add("reducePrefix", "云尚金额券");
                            Preferential preferential = new Preferential();
                            preferential.qno = Guid.NewGuid().ToString("n").ToUpper();
                            preferential.qpname = "金额券";
                            preferential.qpmz = order.FreeAmount.ConvertUnit('/').ToString("f2");
                            preferential.qptype = "coupon0103";
                            List<Preferential> coupons = new List<Preferential>();
                            coupons.Add(preferential);
                            data.Add("coupons", coupons);
                        }
                        
                        var signRes = await GetData("PayParkingFee", data);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            MerchantId,
                            signRes.sign,
                            signRes.nonce,
                            signRes.timestamp.ToString(),
                            signRes.encrypteData
                        }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(data) + "|" + signRes.jsonString);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"msg\":\"猫酷处理0元逻辑\",\"code\": 200,\"data\":\"\"}";
                    }

                    if (result.Code == 1)
                    {
                        var resultDataResponse = result.Data.Response;
                        JObject contentJO = JObject.Parse(resultDataResponse);

                        if ((int)contentJO["code"] == 200)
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

        public class pay_item
        {
            public string pay_sn { get; set; }
            public int pay_type { get; set; }
            public string pay_type_name { get; set; }
            public int pay_amount { get; set; }
            public string pay_time { get; set; }
        }

        public class Preferential 
        {
            public string qno { get; set; }
            public string qpname { get; set; }
            public string qpmz { get; set; }
            public string qptype { get; set; }
        }


        #endregion


    }
}
