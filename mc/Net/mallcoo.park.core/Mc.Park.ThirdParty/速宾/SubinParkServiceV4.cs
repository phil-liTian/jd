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
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
   //北京远洋乐提纲12146
    /// </summary>
    public class SubinParkServiceV4 : BaseParkService
    {

        #region 构造函数
        public SubinParkServiceV4(long mid, bool isProduct = false, long pid = 0)

              : base(mid, isProduct, pid)
        {

        }
        #endregion


        private string Init(SortedDictionary<string, string> dataDict)
        {
            var config = IsProduct ? Config.ProConfig : Config.PreConfig;
            dataDict.Add("user", config.MerchantId);
            dataDict.Add("version", "1.0");
            dataDict.Add("requesttoken", Guid.NewGuid().ToString());
            dataDict.Add("timestamp", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString());
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                if (dataDict[key] != null)
                {
                    builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                }
            }
            var dataTime = DateTime.Now.ToString("yyyy-MM-dd");
            var arrString = builder.ToString() + dataTime + "&key=" + config.ParkFeeEncryptKey;
            var sign = EncryptHelper.StrToMd5All(arrString);
            dataDict.Add("sign", sign);
            var json = JsonConvert.SerializeObject(dataDict);
            return json;
        }

        #region 自动优惠

        private async Task<JObject> AutoDiscount(string plateNo, string barcode, string feeID, double freeAmount = 0, int freeMinute = 0)
        {
            JObject obj = null;
            var name = freeAmount > 0 ? "jezk" : "sjzk";
            var type = freeAmount > 0 ? "V" : "H";
            var val = freeAmount > 0 ? CommonHelper.ConvertUnit(freeAmount, '/').ToString() : (freeMinute / 60).ToString();
            var data = new
            {
                ticket = string.IsNullOrEmpty(plateNo) ? barcode : plateNo,
                way = string.IsNullOrEmpty(plateNo) ? "3" : "1",
                id = feeID,
                deviceid = "deviceid",
                name = name,
                type = type,
                val = val,
            };
            var dataDict = new SortedDictionary<string, string>
                {
                    { "method", "autodiscount" },
                    { "data",JsonConvert.SerializeObject(data)}

                };
            var bodyjson = Init(dataDict);
            var result = await HttpRequestUtil.SendRequest(MallID, "AutoDiscount", new List<string> {
               bodyjson
            }, 1, IsProduct, pid: PID);

            string err = "";
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((int)contentJO["code"] == 0)
                {
                    var dataJo = JObject.Parse((string)contentJO["data"]);
                    if ((bool)dataJo["result"])
                    {
                        obj = dataJo;
                    }
                    else
                    {
                        err = (string)dataJo["msg"];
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

            if (obj != null)
                return obj;
            else
                throw new Exception(err);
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
                var data = new
                {
                    ticket = string.IsNullOrEmpty(plateNo) ? barcode : plateNo,
                    way = string.IsNullOrEmpty(plateNo) ? "3" : "1",
                };
                var dataDict = new SortedDictionary<string, string>
                {
                    { "method", "getprice" },
                    { "data",JsonConvert.SerializeObject(data)}

                };
                var bodyjson = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {

                        var dataJo = JObject.Parse((string)contentJO["data"]);
                        if ((bool)dataJo["result"])
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJo["seq"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)dataJo["entry"]),
                                ParkingMinutes = (int)dataJo["time"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)dataJo["price"] * 100, // 单位(分)                          
                                ParkingFee = (double)dataJo["price"] * 100, // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = 0, // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = (string)dataJo["msg"];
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
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                string source = "mallcoo full";
                if (order.OrderPrice > 0)
                {
                    switch (order.PayType)
                    {
                        case Park.Enum.PayType.AliAppPay:
                        case Park.Enum.PayType.AliWapPay:
                        case Park.Enum.PayType.AliPay:
                        case Park.Enum.PayType.AliPayWap:
                        case Park.Enum.PayType.AliJsPay:
                        case Park.Enum.PayType.AliMinPay:
                            source = "mallcoo Alipay";
                            break;
                        case Park.Enum.PayType.AliNoSec:
                            source = "mallcoo Alipay WuGan";
                            break;
                        case Park.Enum.PayType.WeixinPay:
                        case Park.Enum.PayType.MpPay:
                        case Park.Enum.PayType.WftWx:
                        case Park.Enum.PayType.UmsWxPay:
                        case Park.Enum.PayType.WxMin:
                            source = "mallcoo Wechat";
                            break;
                        case Park.Enum.PayType.WxNoSec:
                        case Park.Enum.PayType.WxPointNoSec:
                            source = "mallcoo Wechat WuGan";
                            break;

                        case Park.Enum.PayType.Cash:
                            source = "mallcoo cash";
                            break;
                    }
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var data = new
                        {
                            ticket = string.IsNullOrEmpty(order.PlateNo) ? order.Barcode : order.PlateNo,
                            way = string.IsNullOrEmpty(order.PlateNo) ? "3" : "1",
                            id = order.FeeID,
                            discount = CommonHelper.ConvertUnit(order.FreeAmount, '/').ToString(),
                            amount = CommonHelper.ConvertUnit(order.OrderPrice, '/').ToString(),
                            source = source
                        };
                        var dataDict = new SortedDictionary<string, string>
                         {
                            { "method", "pay" },
                            { "data",JsonConvert.SerializeObject(data)}
                          };
                        var bodyjson = Init(dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>
                         {
                              bodyjson
                         }, 1, IsProduct, pid: PID);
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
                            var dataJo = JObject.Parse((string)contentJO["data"]);
                            if ((bool)dataJo["result"])
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)dataJo["msg"];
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
