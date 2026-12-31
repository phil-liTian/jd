using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class LimadingParkServiceV2 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 12100广州安华汇
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public LimadingParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        //static readonly string key = "42s076";
        //static readonly string secret = "xbsrui0plb3nwpod3n8yxlt1k6hqe1gt";

        public string Sign { get; private set; }
        public MethodConfig MethodConfig { get; private set; }

        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            //Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string secret = string.Empty;
            string code = string.Empty;
            string url = string.Empty;
            if (IsProduct)
            {
                url = Config.ProConfig.ParkUrl + MethodConfig.RelativeUrl;
                secret = Config.ProConfig.ParkFeeEncryptKey;
                code = Config.ProConfig.ParkEncryptKey;
            }
            else
            {
                url = Config.PreConfig.ParkUrl + MethodConfig.RelativeUrl;
                secret = Config.PreConfig.ParkFeeEncryptKey;
                code = Config.PreConfig.ParkEncryptKey;
            }

            var pars = dataDict;

            string[] arrKeys = pars.Keys.ToArray();
            Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            //data.Append(secret);
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(pars[key]))
                {
                    data.AppendFormat("{0}={1}&", key, pars[key]);
                }
            }
            data.Remove(data.Length - 1, 1);

            string accessCode = EncryptHelper.StrToMd5All(secret + data.ToString()).ToUpper();
            data.Append("&accessCode=" + accessCode);
            return url + "&" + data.ToString();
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
            //parkId = "2KMANXOE";
            //plateNo = "渝ASP888";
            if (freeAmount < 0)
            {
                freeAmount = 0;
            }
            var dataDict = new Dictionary<string, string>();
            dataDict.Add("parkId", parkId);
            dataDict.Add("duration", freeMinutes.ToString());
            dataDict.Add("plate", plateNo);
            dataDict.Add("deductFee", freeAmount.ConvertUnit(operators: '/').ToString());
            string url = await Init("GetParkingPaymentInfo", dataDict);
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", url, null, MethodConfig.ContentType);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["status"] == "Y")
                    {
                        var dataJO = contentJO["object"];
                        if (dataJO != null)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["order_no"],//停车场交易号                          
                                EntryTime = DateTime.ParseExact((string)dataJO["inTime"], "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture),
                                ParkingMinutes = (int)((double)dataJO["parkTime"] * 60),    // 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["price"] + (double)dataJO["deductionFee"]).ConvertUnit(), // 单位(分)                          
                                ParkingFee = ((double)dataJO["price"] + (double)dataJO["deductionFee"]).ConvertUnit(), // 单位(分)
                                FreeAmount = ((double)dataJO["deductionFee"]).ConvertUnit() // 优惠总金额，返回的金额应该是元
                                                                                           //PaidAmount = ((double)dataJO["paidValue"]).ConvertUnit(), // 已经支付过的金额
                            };
                        }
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
                int retryCount = MethodConfig != null ? MethodConfig.FailRetry : 0;
                int retryInterval = (MethodConfig != null) && (MethodConfig.RetryInterval > 1) ? MethodConfig.RetryInterval : 1;
                string payType = "0";
                string payTypeDesc = "";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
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
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                if (order.ParkingFee == 0)
                {
                    payType = "0";
                }
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("order_no", order.FeeID);
                dataDict.Add("payTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                dataDict.Add("payStatus", "SUCCESS");
                dataDict.Add("tradeType", "MALLCOO");
                dataDict.Add("payType", payType);
                dataDict.Add("paySerialid", order.PaymentPlatformTradeNo);
                dataDict.Add("actualFee", order.OrderPrice.ConvertUnit('/').ToString("0.00"));
                var deduction = new List<object>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        var model = new
                        {
                            Amount = ((double)item.Amount).ConvertUnit('/'),
                            Identify = item.Identify,
                            Minutes = item.Minutes,
                            Type = (int)item.Type,
                            freeName = item.RightsName
                        };
                        deduction.Add(model);
                    }
                    dataDict.Add("deductionDetails", JsonConvert.SerializeObject(deduction));
                    dataDict.Add("deductFee", ((double)order.DeductionDetails.Sum(x => x.Amount)).ConvertUnit('/').ToString());
                }
                else
                {
                    dataDict.Add("deductFee", "0");
                }
                var url = await Init("PayParkingFee", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", url, null, MethodConfig.ContentType);

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["status"] == "Y")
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

    }
}
