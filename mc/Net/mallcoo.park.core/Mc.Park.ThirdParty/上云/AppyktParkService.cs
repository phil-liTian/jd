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
    /// 上云
    /// </summary>
    public class AppyktParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public AppyktParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }

        private async Task<Tuple<string, string>> Init(string method, string methodName, Dictionary<string, string> dataDict, string dataJsonString)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID && x.PID == PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string appid = string.Empty;
            string secret = string.Empty;
            if (IsProduct)
            {
                appid = Config.ProConfig.MerchantId;
                secret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                appid = Config.PreConfig.MerchantId;
                secret = Config.PreConfig.ParkFeeEncryptKey;
            }

            string tempHeader = MethodConfig.Headers.Replace("{a}", appid);
            MethodConfig.Headers = tempHeader;

            var pars = new Dictionary<string, string>();
            pars.Add("timeStamp", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString());
            pars.Add("serviceName", methodName);
            pars.Add("data", dataJsonString);
            //if (dataDict != null)
            //{
            //    foreach (var d in dataDict)
            //    {
            //        pars.Add(d.Key, d.Value);
            //    }
            //}

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            var signModel = verifier.GetSignWithSecretName(pars);

            pars.Add("sign", signModel.Item2.ToLower());
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            return new Tuple<string, string>(signModel.Item1, json);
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("queryType", "0");
                if (!string.IsNullOrEmpty(plateNo))
                {
                    dataDict.Add("carnumber", plateNo);
                }
                else
                {
                    dataDict.Add("carnumber", barcode);
                }
                dataDict.Add("source", "1");
                var pars = await Init("GetParkingPaymentInfo", "queryParkingBill", dataDict, Newtonsoft.Json.JsonConvert.SerializeObject(dataDict));
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { pars.Item2 }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: pars.Item1);

                if (result.Code == 1)
                {
                    JObject contentJORes = JObject.Parse(result.Data.Response);
                    if ((int)contentJORes["state"] == 200)
                    {
                        var contentJO = JObject.Parse((string)contentJORes["data"]);
                        int.TryParse((string)contentJO["parkingTime"], out int parkMunite);
                        DateTime inTime = DateTime.Now.AddMinutes(-parkMunite);
                        try
                        {
                            inTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["inTime"]);
                        }
                        catch {}
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["orderNo"],//停车场交易号      
                            FeeAttachID = (string)contentJO["accountId"],//订单核算id
                            EntryTime = inTime,
                            ParkingMinutes = parkMunite,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["orderMoney"]), // 单位(分)                          
                            ParkingFee = ((double)contentJO["paymentAmount"]), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJORes["errMsg"];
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
                string payMethod = "MINIPAY";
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
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "1";
                        break;
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new Dictionary<string, string>();
                        dataDict.Add("parkId", order.ThirdParkCode);
                        dataDict.Add("orderNo", order.FeeID);
                        dataDict.Add("outTradeNo", order.OrderTradeNo);
                        dataDict.Add("tradeStatus", "SUCCESS");
                        dataDict.Add("totalAmount", order.ParkingFee.ToString());
                        dataDict.Add("discountAmount", order.TotalDiscount.ToString());
                        dataDict.Add("payTime", GetPayedTime(order));
                        dataDict.Add("payType", payType);
                        dataDict.Add("payMethod", payMethod);
                        var pars = await Init("PayParkingFee", "notifyBill", dataDict, Newtonsoft.Json.JsonConvert.SerializeObject(dataDict));
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() { pars.Item2 }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: pars.Item1);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"state\":\"200\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["state"] == 200)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["errMsg"];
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
            DateTime now = DateTime.Now;
            if (null == order)
            {
                return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(now).ToString();
            }
            if (order.PayTime.HasValue)
            {
                DateTime df = DateTime.Parse("0001-01-01 00:00:00");
                if (df == order.PayTime.Value)
                {
                    return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(now).ToString();
                }
                return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(order.PayTime.Value).ToString();
            }
            return Util.TimeHelper.ConvertDateTimeToUnixTimeStamp(now).ToString();
        }
    }
}
