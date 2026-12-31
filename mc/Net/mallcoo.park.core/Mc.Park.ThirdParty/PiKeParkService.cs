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
    public class PiKeParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 【12213】【成都环贸ICD】【对接披克车场查缴费】
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public PiKeParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }

        #region 初始化
        private async Task<Dictionary<string, string>> Init(string method, Dictionary<string, string> head)
        {
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string appid = string.Empty;
            string appKey = string.Empty;
            string methodName = string.Empty;
            string version = string.Empty;
            methodName = MethodConfig.RelativeUrl;
            if (IsProduct)
            {
                appid = Config.ProConfig.ParkEncryptKey;
                appKey = Config.ProConfig.ParkFeeEncryptKey;
                version = Config.ProConfig.Token;
            }
            else
            {
                appid = Config.PreConfig.ParkEncryptKey;
                appKey = Config.PreConfig.ParkFeeEncryptKey;
                version = Config.PreConfig.Token;
            }


            string[] arrKeys = head.Keys.ToArray();
            //Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(head[key]))
                {
                    data.AppendFormat("{0}={1}&", key, head[key]);
                }
            }
            string signStr = data.ToString();

            string sign = EncryptHelper.StrToMd5All(signStr + "key=" + appKey).ToUpper();
            head.Add("mac", sign);
            return head;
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
                var dataDict = new Dictionary<string, object>();
                var rd = new Random();
                var str = DateTime.Now.ToString("HHmmssfff") + rd.Next(1000000, 9999999);
                var head = new Dictionary<string, string>();
                head.Add("mcode", "200106");
                head.Add("mid", str);
                head.Add("date", DateTime.Now.ToString("yyyyMMdd"));
                head.Add("time", DateTime.Now.ToString("HHmmss"));
                head.Add("ver", "0001");
                head.Add("msgatr", "20");
                head.Add("safeflg", "11");
                head = await Init("GetParkingPaymentInfo", head);
                var body = new Dictionary<string, object>();
                body.Add("system", 8);

                if (!string.IsNullOrEmpty(barcode))
                    body.Add("cardno", barcode);
                else if (!string.IsNullOrEmpty(plateNo))
                    body.Add("vehicleno", plateNo);
                if (freeAmount > 0)
                {
                    body.Add("coupon_type", 1);
                    body.Add("coupon_value", freeAmount.ConvertUnit('/').ToString());
                }
                else if (freeMinutes > 0)
                {
                    body.Add("coupon_type", 0);
                    body.Add("coupon_value", (freeMinutes / 60).ToString());
                }
                body.Add("payment", -1);
                body.Add("paymode", -1);
                body.Add("devid", parkId);
                dataDict.Add("head", new List<Dictionary<string, string>> { head });
                dataDict.Add("body", new List<Dictionary<string, object>> { body });

                var data = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);



                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                  data
                }, 1, IsProduct, Config, MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentResult = JObject.Parse(result.Data.Response);
                    var resultHead = JArray.Parse(contentResult["head"].ToString());
                    if ((string)resultHead[0]["rcode"] == "0000")
                    {
                        var resultBody = JArray.Parse(contentResult["body"].ToString());
                        var contentJO = JObject.Parse(resultBody[0].ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["uid"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["indate"] + (string)contentJO["intime"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = (int)contentJO["times"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalfee"] * 100, // 单位(分)                          
                            ParkingFee = (double)contentJO["lastfee"] * 100 + (double)contentJO["discfee"] * 100, // 单位(分)
                            FreeAmount = (double)contentJO["discfee"] * 100, // 优惠总金额
                            PaidAmount = (double)contentJO["historyfee"] * 100, // 已经支付过的金额
                            FeeAttachID = str
                        };
                    }
                    else
                    {
                        err = (string)resultHead[0]["desc"];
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
                string payType = "120901";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "121001";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "120401";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "120901";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "120101";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var dataDict = new Dictionary<string, object>();
                var rd = new Random();
                var str = DateTime.Now.ToString("HHmmssfff") + rd.Next(1000000, 9999999);
                var head = new Dictionary<string, string>();
                head.Add("mcode", "200107");
                head.Add("mid", str);
                head.Add("date", DateTime.Now.ToString("yyyyMMdd"));
                head.Add("time", DateTime.Now.ToString("HHmmss"));
                head.Add("ver", "0001");
                head.Add("msgatr", "20");
                head.Add("safeflg", "11");
                head = await Init("PayParkingFee", head);
                var body = new Dictionary<string, object>();
                body.Add("system", 8);
                if (!string.IsNullOrEmpty(order.PlateNo))
                {
                    body.Add("vehicleno", order.PlateNo);
                }
                else
                {
                    body.Add("cardno", order.Barcode);
                }
                var freeAmount = order.FreeAmount;
                var freeMinutes = order.DeductionDetails.Sum(n => n.Minutes);
                if (freeAmount > 0)
                {
                    body.Add("coupon_type", 1);
                    body.Add("coupon_value", freeAmount.ConvertUnit('/').ToString());
                }
                else if (freeMinutes > 0)
                {
                    body.Add("coupon_type", 0);
                    body.Add("coupon_value", (freeMinutes / 60).ToString());
                }
                body.Add("payfee", order.OrderPrice.ConvertUnit('/').ToString());
                body.Add("paymode", 5);
                body.Add("paydate", DateTime.Now.ToString("yyyyMMdd"));
                body.Add("paytime", DateTime.Now.ToString("HHmmss"));
                body.Add("devid", order.ParkID);
                dataDict.Add("head", new List<Dictionary<string, string>> { head });
                dataDict.Add("body", new List<Dictionary<string, object>> { body });

                var data = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> { data }, 1, IsProduct, Config, MethodConfig, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"head\":[{\"rcode\":\"0000\"}],\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentResult = JObject.Parse(result.Data.Response);
                        var resultHead = JArray.Parse(contentResult["head"].ToString());
                        if ((string)resultHead[0]["rcode"] == "0000")
                        {
                            res.Data = true;
                        }
                        else
                        {
                            err = (string)resultHead[0]["desc"];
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
