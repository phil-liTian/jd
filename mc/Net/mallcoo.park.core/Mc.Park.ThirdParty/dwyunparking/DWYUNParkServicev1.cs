using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///  临时文档
    ///  http://127.0.0.1:8072//openapi/open/v3/queryPrice
    ///  http://127.0.0.1:8072//openapi/open/v3/prePay
    /// </summary>
    public class DWYUNParkServicev1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public DWYUNParkServicev1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        //appId：6E28LH0Z appSecret：aab8mlgfhqjdurn9ki0wer0fc2pzlngz4y1wi3s4 车场编号：1922213829253701634

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private async Task<Tuple<string, string>> Init(string method, SortedDictionary<string, object> dataDict, long timestamp)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            StringBuilder builder = new StringBuilder();
            builder.AppendFormat($"appId{MerchantId}timestamp{timestamp}appSecret{ParkFeeEncryptKey}");
            foreach (var key in dataDict.Keys)
            {
                if (!string.IsNullOrWhiteSpace(dataDict[key].ToString()))
                {
                    builder.AppendFormat("{0}{1}", key, dataDict[key]);
                }
            }
            var paramStr = builder.ToString();
            var sign = EncryptHelper.StrToMd5All(paramStr).ToUpper();
            MethodConfig.UseHttpsVersion = true;
            return new Tuple<string, string>(sign, paramStr);
        }

        #region 停车费查询
        /// <summary>
        /// 停车费查询接口MD5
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
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                SortedDictionary<string, object> sortDic = new SortedDictionary<string, object>();
                sortDic.Add("parkId", parkId);
                sortDic.Add("plateNumber", plateNo);
                if (freeMinutes > 0)
                {
                    sortDic.Add("type", 1);
                    sortDic.Add("derateAmount", freeMinutes);
                }
                else if (freeAmount > 0)
                {
                    sortDic.Add("type", 2);
                    sortDic.Add("derateAmount", freeAmount.ConvertUnit('/').ToString("#0.##"));
                }
                sortDic.Add("needMoney", 1);
                sortDic.Add("preUse", 1);

                var dataStr = await Init("GetParkingPaymentInfo", sortDic, timestamp);
               
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    MerchantId,
                    timestamp.ToString(),
                    dataStr.Item1,
                    Newtonsoft.Json.JsonConvert.SerializeObject(sortDic)
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: dataStr.Item2);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200 && (bool)contentJO["success"])
                    {
                        JObject contentDataJO = (JObject)(contentJO["data"]);
                        DateTime now = DateTime.Now;
                        DateTime inTime = now;
                        int parkMinutes = 0;
                        try
                        {
                            inTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentDataJO["arriveTime"]);
                            parkMinutes = CommonHelper.GetParkingMunitesByTime(now, inTime);
                        }
                        catch { }
                        double freeAmountFromPark = 0;
                        double money = 0;
                        string derate = (string)contentDataJO["derate"];
                        if (!string.IsNullOrWhiteSpace(derate))
                        {
                            var moneyModel = JObject.Parse(derate);
                            money = ((double)moneyModel["money"]).ConvertUnit();
                            freeAmountFromPark = ((double)contentDataJO["price"]).ConvertUnit() - money;
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentDataJO["orderId"],//停车场交易号                          
                            EntryTime = inTime,
                            ParkingMinutes = parkMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentDataJO["price"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)contentDataJO["price"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmountFromPark, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                        };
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
                int payChannelStr = 2;//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payChannelStr = 1;
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payChannelStr = 0;
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        //对象处理
                        var parkId = order.ThirdParkCode;
                        var orderId = order.FeeID;
                        var plateNumber = order.PlateNo;
                        var total = order.OrderPrice.ConvertUnit('/').ToString("#0.##");
                        var fee = "0";
                        var remark = "notifySucess";
                        var payTime = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Parse(CommonHelper.GetPayedTime(order.PayTime))).ToString();
                        var tradeNo = order.OrderTradeNo;
                        var payChannel = payChannelStr.ToString();
                        var payType = "MAOKU_PAY";
                       

                        var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                        SortedDictionary<string, object> sortDic = new SortedDictionary<string, object>();
                        sortDic.Add("parkId", parkId);
                        sortDic.Add("orderId", orderId);
                        sortDic.Add("plateNumber", plateNumber);
                        sortDic.Add("total", total);
                        sortDic.Add("fee", fee);
                        sortDic.Add("remark", remark);
                        sortDic.Add("payTime", payTime);
                        sortDic.Add("tradeNo", tradeNo);
                        sortDic.Add("payChannel", payChannel);
                        sortDic.Add("payType", payType);
                        if (order.FreeMinutes > 0)
                        {
                            sortDic.Add("type", 1);
                            sortDic.Add("derateAmount", order.FreeMinutes.ToString("#0.##"));
                        }
                        else if (order.TotalDiscount > 0)
                        {
                            // 计算面额
                            sortDic.Add("type", 2);
                            var freeAmountTotal = order.DeductionDetails.Sum(x => x.Amount);
                            sortDic.Add("derateAmount", ((double)freeAmountTotal).ConvertUnit('/').ToString("#0.##"));
                        }

                        var dataStr = await Init("PayParkingFee", sortDic, timestamp);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            MerchantId,
                            timestamp.ToString(),
                            dataStr.Item1,
                            Newtonsoft.Json.JsonConvert.SerializeObject(sortDic)
                       }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: dataStr.Item2);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\": 200,\"success\": true,\"message\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 200 && (bool)contentJO["success"])
                        {
                            res.Data = true;
                            err = "";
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


