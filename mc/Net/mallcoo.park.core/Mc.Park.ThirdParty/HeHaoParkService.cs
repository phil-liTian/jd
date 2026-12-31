using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 和皓停车缴费
    /// </summary>
    public class HeHaoParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 和皓停车 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HeHaoParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private static string format = "yyyyMMddHHmmss";

        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID && x.PID == PID);
            string signAnd = string.Empty;
            var pars = new Dictionary<string, string>();
            if (method == "GetToken")
            {
                string auzId = string.Empty;
                if (IsProduct)
                {
                    auzId = Config.ProConfig.ParkEncryptKey;
                    signAnd = "&txnTokenCode=" + Config.ProConfig.ParkFeeEncryptKey;
                }
                else
                {
                    auzId = Config.PreConfig.ParkEncryptKey;
                    signAnd = "&txnTokenCode=" + Config.ProConfig.ParkFeeEncryptKey;
                }
                pars.Add("auzId", auzId);
            }
            pars.Add("reqTxnSsn", Guid.NewGuid().ToString("N"));
            pars.Add("reqTxnTm", DateTime.Now.ToString(format));
            pars.Add("auzType", "car");
            pars.Add("version", "1.0");
            if (method != "GetToken")
            {
                var token = await GetToken();
                if (token != null && token.Code == 1)
                {
                    JObject contentJO = JObject.Parse(token.Data);
                    pars.Add("txnTokenId", (string)contentJO["txnTokenId"]);
                    signAnd = "&txnTokenCode=" + (string)contentJO["txnTokenCode"];
                }
                else
                    return string.Empty;
            }

            if (dataDict != null)
            {
                foreach (var d in dataDict)
                {
                    pars.Add(d.Key, d.Value);
                }
            }

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = signAnd
            };
            string sign = verifier.GetSign(pars);

            pars.Add("signAture", sign);
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            return json;
        }

        private readonly string HEHAO_TOKEN = "HEHAO_TOKEN";

        private int getTokenCount = 0; //获取token次数

        #region 查费 
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var dataDict = new Dictionary<string, string>();
                //dataDict.Add("service", "parkhub.order.infoForFreeMins");
                dataDict.Add("carNo", plateNo);
                if (parkId != "-1")
                    dataDict.Add("carParkId", parkId);

                var data = await Init("GetParkingPaymentInfo", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["respCode"].ToString() == "0000")
                    {
                        DateTime date;
                        DateTime.TryParseExact((string)contentJO["carInTm"], format, CultureInfo.CurrentCulture, DateTimeStyles.None, out date);
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["carPayId"],//订单号
                            EntryTime = date,//入场时间
                            ParkingMinutes = (int)((double)contentJO["carParkLen"]),    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["orderTotalAmt"] * 100, // 单位(分)                          
                            ParkingFee = (double)contentJO["waitPayAmt"] * 100, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount= (double)contentJO["alrdyPayAmt"] * 100
                        };


                    }
                    else if (contentJO["respCode"].ToString() == "1009" && getTokenCount <= 3)
                    {
                        await GetToken(true);
                        return await GetParkingPaymentInfo(plateNo, barcode, cardNo, memberCardID, memberCardNo, memberMobile, freeMinutes, freeAmount, couponId, parkId);
                    }
                    else
                    {
                        err = (string)contentJO["respMsg"];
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

        #region 获取token
        private async Task<ResponseModel<string>> GetToken(bool retry = false)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                if (!retry)
                {
                    var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(HEHAO_TOKEN);
                    if (cacheObj != null)
                    {
                        res.Data = cacheObj.Token;
                        return res;
                    }
                }
                var dataDict = new Dictionary<string, string>();
                var data = await Init("GetToken", dataDict);
                getTokenCount++;
                result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["respCode"].ToString() == "0000")
                    {
                        string token = result.Data.Response;
                        var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, HEHAO_TOKEN, token);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddHours(23));
                        res.Data = token;
                    }
                    else
                    {
                        err = (string)contentJO["respMsg"];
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
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();
            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                #region 支付申请
                var applyRes = "fail";
                for (int i = -1; (i < retryCount) && !string.IsNullOrEmpty(applyRes); i++)
                {
                    applyRes = await ApplyPayParkingFee(order.FeeID);
                    if (!string.IsNullOrEmpty(applyRes))
                        await Task.Delay(retryInterval * 1000);
                }
                err = applyRes;
                #endregion
                if (string.IsNullOrEmpty(err))
                {
                    string payType = "03";//修改的是PayTypeDict
                    switch (order.PayType)
                    {
                        case Park.Enum.PayType.AliAppPay:
                        case Park.Enum.PayType.AliWapPay:
                        case Park.Enum.PayType.AliPay:
                        case Park.Enum.PayType.AliPayWap:
                        case Park.Enum.PayType.AliNoSec:
                        case Park.Enum.PayType.AliJsPay:
                        case Park.Enum.PayType.AliMinPay:
                            payType = "04";
                            break;
                        /*  case Park.Enum.PayType.UnionPayAllWay:
                          case Park.Enum.PayType.UnionPay:
                          case Park.Enum.PayType.UnionPayControl:
                              payType = "2";
                              break;*/
                        case Park.Enum.PayType.WeixinPay:
                        case Park.Enum.PayType.MpPay:
                        case Park.Enum.PayType.WftWx:
                        case Park.Enum.PayType.WxNoSec:
                        case Park.Enum.PayType.WxMin:
                            payType = "03";
                            break;
                    }

                    var dataDict = new Dictionary<string, string>();
                    dataDict.Add("carPayId", order.FeeID);
                    dataDict.Add("payState", "00");
                    dataDict.Add("payTxnTm", DateTime.Now.ToString(format));
                    var deduction = new List<object>();
                    var payModel = new
                    {
                        payTm = DateTime.Now.ToString(format),
                        payTxnNo = order.PaymentPlatformTradeNo,
                        payType = payType,
                        payAmt = order.OrderPrice.ConvertUnit('/'),
                    };
                    deduction.Add(payModel);
                    if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                    {
                        foreach (var item in order.DeductionDetails)
                        {
                            string type = "05";
                            if (item.Type == Enum.DeductionType.Allowance)
                                type = "05";
                            else if (item.Type == Enum.DeductionType.Bonus)
                                type = "06";
                            else if (item.Type == Enum.DeductionType.Coupon)
                                type = "05";
                            else if (item.Type == Enum.DeductionType.Right)
                                type = "05";
                            var model = new
                            {
                                payTm = DateTime.Now.ToString(format),
                                payTxnNo = item.Identify,
                                payType = type,
                                payAmt = ((double)item.Amount) / 100,
                            };
                            deduction.Add(model);
                        }
                    }
                    dataDict.Add("payList", JsonConvert.SerializeObject(deduction));
                    var data = await Init("payParkingFee", dataDict);
                    JObject contentJOData = JObject.Parse(data);
                    var dataObjDict = new Dictionary<string, object>();
                    foreach (var prop in contentJOData.Properties())
                    {

                        if (prop.Name != "payList")
                        {
                            dataObjDict.Add(prop.Name, prop.Value);
                        }
                        else
                        {
                            dataObjDict.Add(prop.Name, deduction);
                        }
                    }
                    data = JsonConvert.SerializeObject(dataObjDict);

                    for (int i = -1; (i < retryCount) && !res.Data; i++)
                    {

                        if (order.ParkingFee > 0)
                        {
                            result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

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
                            if (contentJO["respCode"].ToString() == "0000")
                            {
                                res.Data = true;
                                err = "";
                            }
                            else if (contentJO["respCode"].ToString() == "1009" && getTokenCount <= 3)
                            {
                                await GetToken(true);
                                return await PayParkingFee(order);
                            }
                            else
                            {
                                err = (string)contentJO["respMsg"];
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

        public async Task<string> ApplyPayParkingFee(string feeId)
        {

            var dataDict = new Dictionary<string, string>();
            dataDict.Add("carPayId", feeId);
            var data = await Init("ApplyPayParkingFee", dataDict);
            var result = await HttpRequestUtil.SendRequest(MallID, "ApplyPayParkingFee", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if (contentJO["respCode"].ToString() == "0000")
                {
                    return "";
                }
                else if (contentJO["respCode"].ToString() == "1009" && getTokenCount <= 3)
                {
                    await GetToken(true);
                    return await ApplyPayParkingFee(feeId);
                }
                else
                {
                    return (string)contentJO["respMsg"];
                }
            }
            return "缴费申请出错";
        }
        #endregion
    }
}
