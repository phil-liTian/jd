using Confluent.Kafka;
using Mc.ClientUser.Service.ContractModel;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///  白玉兰定制接口
    /// </summary>
    public class BYLParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public BYLParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region Init 需要签名

        private Tuple<string, string> GetSign(string method, string uri, string timestamp, string body, string nonce)
        {

            string message = $"{method}\n{uri}\n{timestamp}\n{nonce}\n{body}\n{ParkFeeEncryptKey}\n";
            string MD5 = EncryptHelper.StrToMd5All(message).ToLower();
            return new Tuple<string, string>(MD5, message);
        }

        private async Task<string> Init(string method, string timestamp, string body = "")
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            string nonce = Guid.NewGuid().ToString("n").ToUpper();

            // nonce = "593BEC0C930BF1AFEB40B4A08C8FB242";

            string methodType = method == "GetParkingPaymentInfo" ? "GET" : "POST";
            var uri = MethodConfig.RelativeUrl;
            if (!string.IsNullOrWhiteSpace(uri))
            {
                uri = uri.Split('?')[0];
            }

            var signTemp = GetSign(methodType, uri, timestamp, body, nonce);
            var sign = signTemp.Item1;
            string headsTemp = MethodConfig.Headers.Replace("{0}", $"MD5 appid=\"{Token}\"##nonce_str=\"{nonce}\"##signature=\"{sign}\"##timestamp=\"{timestamp}\"");

            MethodConfig.Headers = headsTemp;
            MethodConfig.UseHttpsVersion = true;
            MethodConfig.Expect100Continue = false;
            return signTemp.Item2;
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
                DateTime now = DateTime.Now;
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(now).ToString();

                // timestamp = "1688977898";

                var signOri = await Init("GetParkingPaymentInfo", timestamp);

                string type = !string.IsNullOrWhiteSpace(plateNo) ? "1" : "2";
                string typeBarcode = !string.IsNullOrWhiteSpace(plateNo) ? plateNo : barcode;
                string paramsGet = $"FeeEndTime={HttpUtility.UrlEncode(now.ToString("yyyy-MM-dd HH:mm:ss")).Replace("+", "%20").ToUpper()}&id={HttpUtility.UrlEncode(typeBarcode).ToUpper()}&type={type}&orgCode={MerchantId}&timestamp={timestamp}&IsMemeber=0&sign=";

                //DateTime nowT = DateTime.Parse("2024-11-21 00:12:12");
                //paramsGet = $"FeeEndTime={HttpUtility.UrlEncode(nowT.ToString("yyyy-MM-dd HH:mm:ss")).Replace("+", "%20").ToUpper()}&id={HttpUtility.UrlEncode(typeBarcode).ToUpper()}&type={type}&orgCode={MerchantId}&timestamp={timestamp}&IsMemeber=0&sign=";

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   paramsGet
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers) + ":" + signOri);

                if (result.Code == 1)
                {
                    JObject contentJORes = JObject.Parse(result.Data.Response);
                    if ((int)contentJORes["code"] == 0)
                    {
                        var contentJOResult = (JArray)contentJORes["result"];
                        if (contentJOResult.Count > 0)
                        {
                            bool hasFee = false;
                            string msg = string.Empty;
                            for (var i = 0; i < contentJOResult.Count; i++)
                            {
                                var contentJO = (JObject)contentJOResult[i];
                                if ((int)contentJO["CardStatus"] == 0)
                                {
                                    BylParkFeeInfoDTO temp = new BylParkFeeInfoDTO();
                                    temp.CardNo = (string)contentJO["CardNo"];
                                    temp.CardType = (string)contentJO["CardType"];
                                    temp.EntryDevice = (int)contentJO["EntryDevice"];
                                    temp.EntryTime = (string)contentJO["EntryTime"];
                                    temp.FeeEndTime = (string)contentJO["FeeEndTime"];
                                    temp.FeeStartTime = (string)contentJO["FeeStartTime"];
                                    temp.FeeType = (int)contentJO["FeeType"];

                                    res.Data = new ParkingFeeInfo()
                                    {
                                        FeeId = (string)contentJO["Id"],//停车场交易号                          
                                        EntryTime = DateTime.Parse((string)contentJO["EntryTime"]),
                                        ParkingMinutes = (int)contentJO["StopTime"],    // 停车时长（分钟）
                                        ParkingTotalFee = (double)contentJO["PayFee"], // 单位(分)                          
                                        ParkingFee = (double)contentJO["PayFee"], // 单位(分)
                                        FreeAmount = freeAmount, // 优惠总金额
                                        PaidAmount = 0, // 已经支付过的金额
                                        FeeAttachID = Newtonsoft.Json.JsonConvert.SerializeObject(temp)
                                    };
                                    hasFee = true;
                                    break;
                                }
                                else
                                {
                                    switch ((int)contentJO["CardStatus"])
                                    {
                                        case 1:
                                            msg = "已经支付,还在允许出场时间内";
                                            break;
                                        case 2:
                                            msg = "已经出场";
                                            break;
                                        case 3:
                                            msg = "签约用户无需付费";
                                            break;
                                        case 4:
                                            msg = "其它错误";
                                            break;
                                    }

                                }
                            }
                            if (!hasFee)
                            {
                                err = !string.IsNullOrWhiteSpace(msg) ? msg : "未查询到相关车辆待缴信息";
                            }
                        }
                        else
                        {
                            err = "未查询到相关车辆信息";
                        }
                    }
                    else
                    {
                        err = (string)contentJORes["message"];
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
                        var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                        var temp = Newtonsoft.Json.JsonConvert.DeserializeObject<BylParkFeeInfoDTO>(order.FeeAttachID);

                        //对象处理
                        var deduction = GetCommonDetails(order);

                        var obj = new
                        {
                            CardNo = temp.CardNo,
                            CardType = temp.CardType,
                            DiscountFee = order.TotalDiscount,
                            DiscountList = new List<string>(),
                            EntryDevice = temp.EntryDevice,
                            EntryTime = temp.EntryTime,
                            FeeEndTime = temp.FeeEndTime,
                            FeeStartTime = temp.FeeStartTime,
                            FeeType = temp.FeeType,
                            Id = order.FeeID,
                            OrderNo = order.FeeID,
                            PayFee = (int)order.ParkingFee,
                            PayTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            PayType = payType,
                            PlateNo = order.PlateNo,
                            WXFee = (int)order.OrderPrice,
                            orgCode = MerchantId,
                            sign = "",
                            timestamp = timestamp
                        };
                        //, Newtonsoft.Json.JsonConvert.SerializeObject(obj)
                        var signOri = await Init("PayParkingFee", timestamp);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           Newtonsoft.Json.JsonConvert.SerializeObject(obj),
                        }, 1, IsProduct, methodConfig: MethodConfig, pid: PID, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers) + ":" + Newtonsoft.Json.JsonConvert.SerializeObject(obj) + ":" + signOri);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"message\":\"猫酷处理0元逻辑\"}";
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

    public class BylParkFeeInfoDTO
    {
        public string CardNo { get; set; }

        public string CardType { get; set; }

        public int EntryDevice { get; set; }

        public string EntryTime { get; set; }

        public string FeeEndTime { get; set; }

        public string FeeStartTime { get; set; }

        public int FeeType { get; set; }


    }


}