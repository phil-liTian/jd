using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///  E8 park
    /// </summary>
    public class E8CommonParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public E8CommonParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>
        /// 时间戳转日期
        /// </summary>
        /// <param name="timestamp"></param>
        /// <param name="format">seconds|秒，</param>
        /// <returns></returns>
        public DateTime TimestampToDateTime(string timestamp, string format = "seconds")
        {
            long unixTimeStamp;
            long.TryParse(timestamp, out unixTimeStamp);
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            if (format.Equals("seconds"))
            {
                return startTime.AddSeconds(unixTimeStamp);
            }
            return startTime.AddMilliseconds(unixTimeStamp);
        }

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private async Task<string> Init(string method, SortedDictionary<string, object> dataDict, long timestamp)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                if (!string.IsNullOrWhiteSpace(dataDict[key].ToString()))
                {
                    builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                }
            }
            var paramStr = builder.ToString() + ($"timestamp={timestamp}");
            paramStr = (MethodConfig.RelativeUrl + paramStr).ToUpper();
            var sign = EncryptHelper.StrToMd5All(paramStr + ParkFeeEncryptKey).ToUpper();
            
            string headsTemp = MethodConfig.Headers.Replace("{0}", MerchantId).Replace("{1}", timestamp.ToString()).Replace("{2}", sign);
            MethodConfig.Headers = headsTemp;

            MethodConfig.UseHttpsVersion = true;
            //MethodConfig.Expect100Continue = false;
            return paramStr;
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
                var recordInfo = await GetCarRecord(parkId, plateNo);
                if (recordInfo.Code != 1 || recordInfo.Data == null || recordInfo.Data.setMealRuleId == 0)
                {
                    err = !string.IsNullOrWhiteSpace(recordInfo.Message) ? recordInfo.Message : "入场记录未查到";
                    return res;
                }
                var outTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var inTime = recordInfo.Data.inTime;
                var obj = new
                {
                    parkId = parkId,
                    plateNO = plateNo,
                    ruleId = recordInfo.Data.setMealRuleId,
                    currentInOut = new
                    {
                        inTime = inTime,
                        outTime = outTime
                    },
                    //  isTest = false
                };
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                SortedDictionary<string, object> sortDic = new SortedDictionary<string, object>();
                sortDic.Add("parkId", parkId);
                sortDic.Add("plateNO", plateNo);
                sortDic.Add("ruleId", recordInfo.Data.setMealRuleId);
               // sortDic.Add("isTest", false);
                var dataStr = await Init("GetParkingPaymentInfo", sortDic, timestamp);
                var objStr = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
                byte[] bytesToConvert = Encoding.UTF8.GetBytes(objStr);
                string base64String = Convert.ToBase64String(bytesToConvert);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    base64String
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: objStr + ":" + JsonConvert.SerializeObject(MethodConfig.Headers) + ":" + dataStr);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0 && (bool)contentJO["success"])
                    {
                        var contentData = (JObject)contentJO["result"];
                        var fee = (double)contentData["fee"];
                        if (fee > 0)
                        {
                            var feeList = await GetCarFeeList(parkId, plateNo, inTime, outTime);
                            if (feeList.Code != 1)
                            {
                                err = !string.IsNullOrWhiteSpace(recordInfo.Message) ? recordInfo.Message : "缴费记录异常";
                                return res;
                            }
                            fee = fee - feeList.Data;
                        }

                        res.Data = new ParkingFeeInfo()
                        {
                            //  FeeId = (string)contentData["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse(recordInfo.Data.enterTime),
                            ParkingMinutes = (int)recordInfo.Data.parkLongTime,    // 停车时长（分钟）
                            ParkingTotalFee = fee, // 单位(分)                          
                            ParkingFee = fee, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                            FeeAttachID = recordInfo.Data.cloudCarInId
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
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = "1";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        //对象处理
                        //var deduction = GetCommonDetails(order);
                        var parkId = Token;
                        var mainid = string.IsNullOrWhiteSpace(order.PayOrderID) ? Guid.NewGuid().ToString() : order.PayOrderID;
                        var orderId = order.OrderTradeNo;
                        var payno = order.OrderTradeNo;
                        var paytype = 0;
                        var paystyle = payType;
                        var price = (int)order.OrderPrice;
                        var usercode = "";
                        var licenseNumber = order.PlateNo;
                        var paystarttime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        var payEndTime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        var amount = (int)order.ParkingFee;
                        var deductionamount = order.TotalDiscount;
                        var parkinid = order.FeeAttachID;
                        var vouchertype = 1;
                        var payadd = "";

                        var obj = new
                        {
                            parkId = parkId,
                            mainid = mainid, // 支付订单ID
                            orderId = orderId, // 订单ID（进出场时传计费payid） 
                            payno = payno, // 商户订单号
                            paytype = paytype,
                            paystyle = paystyle,
                            price = price,
                            usercode = usercode,
                            licenseNumber = licenseNumber,
                            paystarttime = paystarttime,
                            payendtime = payEndTime,
                            amount = amount,
                            deductionamount = deductionamount,
                            parkinid = parkinid,
                            vouchertype = vouchertype,
                            payadd = payadd,
                            //payprice = 0,
                        };
                        var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                        SortedDictionary<string, object> sortDic = new SortedDictionary<string, object>();
                        sortDic.Add("parkId", parkId);
                        sortDic.Add("mainid", mainid);
                        sortDic.Add("orderId", orderId);
                        sortDic.Add("payno", payno);
                        sortDic.Add("paytype", paytype);
                        sortDic.Add("paystyle", paystyle);
                        sortDic.Add("price", price);
                        sortDic.Add("usercode", usercode);
                        sortDic.Add("licenseNumber", licenseNumber);
                        sortDic.Add("paystarttime", paystarttime);
                        sortDic.Add("payendtime", payEndTime);
                        sortDic.Add("amount", amount);
                        sortDic.Add("deductionamount", deductionamount);
                        sortDic.Add("parkinid", parkinid);
                        sortDic.Add("vouchertype", vouchertype);
                        sortDic.Add("payadd", payadd);

                        var dataStr = await Init("PayParkingFee", sortDic, timestamp);
                        var objStr = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
                        byte[] bytesToConvert = Encoding.UTF8.GetBytes(objStr);
                        string base64String = Convert.ToBase64String(bytesToConvert);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            base64String
                       }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: objStr + ":" + JsonConvert.SerializeObject(MethodConfig.Headers) + ":" + dataStr);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"returnCode\":\"1000000\",\"resMsg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["returnCode"] == 1000000)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["returnMsg"];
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

        #region 查询场内记录

        public class E8CarRecord
        {
            public long setMealRuleId { get; set; }

            public string enterTime { get; set; }

            public string inTime { get; set; }

            public string outTime { get; set; }

            public int parkLongTime { get; set; }

            public string cloudCarInId { get; set; }

        }

        /// <summary>
        /// 查询场内记录
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ResponseModel<E8CarRecord>> GetCarRecord(string parkId, string plateNo)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<E8CarRecord> res = new ResponseModel<E8CarRecord> ();

            try
            {
                var obj = new
                {
                    PageIndex = 1,
                    MaxResultCount = 10,
                    QueryDto = new
                    {
                        parkId = parkId,
                        plate = plateNo,
                        credentialType = 0,
                    }
                };
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                SortedDictionary<string, object> sortDic = new SortedDictionary<string, object>();
                sortDic.Add("PageIndex", 1);
                sortDic.Add("MaxResultCount", 10);
                var dataStr = await Init("GetCarRecord", sortDic, timestamp);
                var objStr = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
                byte[] bytesToConvert = Encoding.UTF8.GetBytes(objStr);
                string base64String = Convert.ToBase64String(bytesToConvert);
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarRecord", new List<string>
                {
                   base64String
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: objStr + ":" + JsonConvert.SerializeObject(MethodConfig.Headers) + ":" + dataStr);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0 && (bool)contentJO["success"])
                    {
                        JObject resultObject = (JObject)contentJO["result"];
                       
                        JArray array = (JArray)resultObject["item"];
                        if (array?.Count > 0)
                        {
                            var first = array[0];
                            int parkLongTime = 0;
                            var nowDate = DateTime.Now;
                            var enterTime = DateTime.Parse((string)first["enterTime"]);
                            var second = (decimal)first["parkLongTime"];
                            if (second == 0)
                            {
                                parkLongTime = (int)((nowDate - enterTime).TotalMinutes);
                            }
                            else
                            {
                                parkLongTime = (int)second;
                            }
                            res.Data = new E8CarRecord()
                            {
                                enterTime = enterTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                setMealRuleId = (long)first["setMealRuleId"],
                                parkLongTime = parkLongTime,
                                inTime = enterTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                outTime = nowDate.ToString("yyyy-MM-dd HH:mm:ss"),
                                cloudCarInId = (string)first["cloudCarInId"],
                            };
                        }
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

        #region 查询缴费记录

        public async Task<ResponseModel<double>> GetCarFeeList(string parkId, string plateNo, string inTime, string outTime)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<double> res = new ResponseModel<double>();

            try
            {
                var obj = new
                {
                    PageIndex = 1,
                    MaxResultCount = 100,
                    QueryDto = new
                    {
                        parkId = parkId,
                        plateNO = plateNo,
                        enterStartTime = inTime,
                        enterEndTime = outTime
                    }
                };
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                SortedDictionary<string, object> sortDic = new SortedDictionary<string, object>();
                sortDic.Add("PageIndex", 1);
                sortDic.Add("MaxResultCount", 100);
                var dataStr = await Init("GetCarFeeList", sortDic, timestamp);
                var objStr = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
                byte[] bytesToConvert = Encoding.UTF8.GetBytes(objStr);
                string base64String = Convert.ToBase64String(bytesToConvert);
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarFeeList", new List<string>
                {
                   base64String
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: objStr + ":" + JsonConvert.SerializeObject(MethodConfig.Headers) + ":" + dataStr);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0 && (bool)contentJO["success"])
                    {
                        JObject resultObject = (JObject)contentJO["result"];
                        double totalPaid = 0;
                        JArray array = (JArray)resultObject["item"];
                        if (array?.Count > 0)
                        {
                            for (var i = 0; i < array.Count; i++)
                            {
                                var itemA = array[i];
                                totalPaid += ((double)itemA["totalFee"] * 100);
                            }
                        }
                        res.Data = totalPaid;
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
    }
}