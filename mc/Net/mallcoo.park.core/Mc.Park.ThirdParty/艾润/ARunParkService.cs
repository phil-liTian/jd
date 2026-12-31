using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 艾润停车场 线下版本
    /// </summary>
    public class ARunParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ARunParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        string Init(string method, Dictionary<string, string> dataDict)
        {
            string appid = string.Empty;
            string appsecret = string.Empty;
            if (IsProduct)
            {
                appid = Config.ProConfig.MerchantId;
                appsecret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                appid = Config.PreConfig.MerchantId;
                appsecret = Config.PreConfig.ParkFeeEncryptKey;
            }
            dataDict.Add("appid", appid);
            dataDict.Add("timestamp", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString());
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = appsecret
            };
            string sign = verifier.GetSign1(dataDict);

            dataDict.Add("sign", sign.ToLower());
            var postdata = verifier.GetFormContent(dataDict);
            return postdata;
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
                dataDict.Add("park_code", parkId);
                dataDict.Add("vpl_number", plateNo);
            
                var data = Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["status"] == 1)
                    {
                        var charge = contentJO["data"]["charge"];
                        var total_fee = ((double)charge["total_charge"]);
                        var due = ((double)charge["due"]);
                        var unpaid = ((double)charge["unpaid"]);
                        var freeByMinute = total_fee - due;
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["data"]["id"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["data"]["in"]["time"]),
                            ParkingMinutes = (int)Math.Ceiling((int)charge["duration"] / (double)60.0),    // 停车时长（分钟）
                            ParkingTotalFee = total_fee, // 单位(分)                         
                            ParkingFee = unpaid + freeByMinute, // 单位(分) 应付金额（优惠前）
                            FreeAmount = freeAmount + freeByMinute, // 
                            PaidAmount = ((double)charge["paid"]), // 已经支付过的金额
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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "1";//微信
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "2";
                        break;
                }
                if (order.OrderPrice == 0)
                    payType = "5";//积分抵扣

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("serial_number", order.OrderTradeNo);
                dataDict.Add("bill_id", order.FeeID);
                dataDict.Add("vpl_number", order.PlateNo);
                dataDict.Add("park_code", order.ThirdParkCode);
                dataDict.Add("amount", order.ParkingFee.ToString());
                dataDict.Add("pay_type", payType);
                var data = Init("", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            data
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"status\":\"1\",\"message\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["status"] == 1)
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