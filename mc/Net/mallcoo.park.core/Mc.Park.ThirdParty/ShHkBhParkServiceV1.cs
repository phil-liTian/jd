using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.Park.ThirdParty
{
    public class ShHkBhParkServiceV1 : BaseParkService
    {
        #region 构造函数

        /// <summary>
        /// V1  支付通知，实际优惠调整
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public ShHkBhParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(SortedDictionary<string, string> dataDict)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                if (!string.IsNullOrEmpty(dataDict[key]))
                {
                    builder.AppendFormat("{0}={1}", key, dataDict[key]);
                }
            }
            var arrString = builder.ToString() + "secret=" + ParkFeeEncryptKey;

            var sign = EncryptHelper.StrToMd5All(arrString).ToUpper();
            dataDict.Add("sign", sign);
            var json = JsonConvert.SerializeObject(dataDict);
            return json;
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "GetParkingPaymentInfo");
                string headsTemp = methodconfig.Headers.Replace("{a}", EncryptHelper.StrToMd5All($"{parkId}{Token}").ToUpper());
                methodconfig.Headers = headsTemp;

                SortedDictionary<string, string> dataDict = null;
                if (!string.IsNullOrEmpty(plateNo))
                {
                    dataDict = new SortedDictionary<string, string>
                {
                    { "parkNo", parkId},
                    { "plate", plateNo },
                };
                }
                else
                {
                    dataDict = new SortedDictionary<string, string>
                {
                    { "parkNo", parkId},
                    { "ticketCode", barcode },
                };
                }

                var bodyjson = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID, methodConfig: methodconfig);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["status"] == "success")
                    {
                        JObject data = (JObject)contentJO["datas"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)data["orderId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)data["inTime"]),
                            ParkingMinutes = (int)data["stopTimeTotal"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)data["charge"] * 100, // 单位(分)                          
                            ParkingFee = (double)data["payCharge"] * 100, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = (double)data["paidTotal"] * 100, // 已经支付过的金额
                            FeeAttachID = (string)data["outTradeNo"]
                        };
                    }
                    else
                    {
                        err = (string)contentJO["errorCode"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = $"接口异常：{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
            /*
             */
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
                int retryCount = methodconfig.FailRetry;
                int retryInterval = methodconfig != null && methodconfig.RetryInterval > 1 ? methodconfig.RetryInterval : 1;
                string headsTemp = methodconfig.Headers.Replace("{a}", EncryptHelper.StrToMd5All($"{order.ThirdParkCode}{Token}").ToUpper());
                methodconfig.Headers = headsTemp;
                string payType = "微信";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                        payType = "支付宝";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "微信";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "现金";
                        break;
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new SortedDictionary<string, string>
                        {
                            {"parkNo", order.ThirdParkCode},
                            {"orderId", order.FeeID},
                            {"plate", order.PlateNo},
                            {"outTradeNo", order.FeeAttachID},
                            {"payCharge", (order.OrderPrice/100).ToString("f2")},
                            {"saleCharge", (((double)order.TotalDiscount).ConvertUnit('/')).ToString("f2")},
                            {"payType", payType},
                            {"getTime", order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss")??DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")},
                            {"transactionId", order.OrderNo},
                        };
                        var postjoin = Init(dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postjoin
                        }, 1, IsProduct, pid: PID, methodConfig: methodconfig);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"status\":\"success\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((string)contentJO["status"] == "success")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["errorCode"];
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
                err = $"接口异常:{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "GetCarLocInfoList");
                string headsTemp = methodconfig.Headers.Replace("{a}", EncryptHelper.StrToMd5All($"{parkId}{Token}").ToUpper());
                methodconfig.Headers = headsTemp;

                SortedDictionary<string, string> dataDict = null;
                if (!string.IsNullOrEmpty(plateNo))
                {
                    dataDict = new SortedDictionary<string, string>
                {
                    { "parkNo", parkId},
                    { "plate", plateNo },
                };
                }
                var bodyjson = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID, methodConfig: methodconfig);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["status"] == "success")
                    {
                        JArray datas = (JArray)contentJO["datas"];
                        if (datas != null && datas.Count > 0)
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var data in datas)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    FloorName = (string)data["lc"],
                                    SpaceNo = (string)data["parkingNo"],
                                    PlateNo = plateNo,
                                    EntryTime = (string)data["inTime"],
                                    CarImage = (string)data["picBase64"],
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorCode"];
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
