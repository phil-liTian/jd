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
    public class XuHuiParkServiceV1 : BaseParkService
    {
        #region 构造函数

        /// <summary>
        /// 旭辉集团,支付回调（支付时间处理，兼容免密）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public XuHuiParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(Dictionary<string, object> dataDict, string method)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            dataDict.Add("app_id", MerchantId);
            dataDict.Add("charset", "utf-8");
            dataDict.Add("sign_type", "NONE");
            dataDict.Add("format", "json");
            dataDict.Add("version", "1.0");
            dataDict.Add("method", method);
            dataDict.Add("timestamp", timestamp);

            var arrString = JsonConvert.SerializeObject(dataDict);
            var sign = EncryptHelper.RSAFromPkcs8Sign(arrString, ParkFeeEncryptKey);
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
                var couponList = new List<Dictionary<string, string>>();
                if (freeAmount > 0)
                {
                    couponList.Add(new Dictionary<string, string>()
                    {
                      { "couponId", Guid.NewGuid().ToString() },
                      { "couponType", "02" },
                      { "discountValue",freeAmount.ToString()},
                    });
                }
                if (freeMinutes > 0)
                {
                    couponList.Add(new Dictionary<string, string>()
                    {
                      { "couponId", Guid.NewGuid().ToString() },
                      { "couponType", "01" },
                      { "discountValue",freeMinutes.ToString()},
                    });
                }
                var dataDict = new Dictionary<string, object>
                {
                    { "parkCode", parkId },
                    { "plate", plateNo },
                    { "localOrderId", Guid.NewGuid().ToString()},
                };
                if (couponList.Count > 0)
                {
                    dataDict.Add("coupons", couponList);
                }
                var bodyjson = Init(dataDict, "parking.openapi.v2.order.queryBill");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject retJo = JObject.Parse(result.Data.Response);
                    if ((int)retJo["ret_code"] == 200)
                    {

                        var contentJo = retJo["content"];
                        if ((int)contentJo["code"] == 200 || (int)contentJo["code"] == 9999 || (int)contentJo["code"] == 8888 || (int)contentJo["code"] == 6666)
                        {

                            var dataJo = contentJo["data"];
                            var parkingFeeInfo = new ParkingFeeInfo
                            {
                                FeeId = (string)dataJo["localOrderId"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)dataJo["enterTime"]),
                                ParkingMinutes = (int)dataJo["parkingTime"] / 60,
                                ParkingTotalFee = (double)dataJo["totalAmount"] * 100, // 单位(分)    因为total返回0                      
                                ParkingFee = (double)dataJo["unpaidAmount"] * 100 + (double)dataJo["discountAmount"] * 100,
                                FreeAmount = (double)dataJo["discountAmount"] * 100, // 优惠总金额
                                PaidAmount = 0,
                            };
                            if(dataJo["coupons"] != null)
                            {
                                var coupons = (JArray)dataJo["coupons"];
                                var clist = new List<object>();
                                foreach (var pls in coupons)
                                {
                                    var obj = new
                                    {
                                        couponId = (string)pls["couponId"],
                                        currDiscountPrice=((double)pls["currDiscountPrice"]*100).ToString(),
                                        currDiscountTime= (string)pls["currDiscountTime"],
                                        type= couponList.FirstOrDefault(n=>n["couponId"]== (string)pls["couponId"])==null?"02": couponList.FirstOrDefault(n => n["couponId"] == (string)pls["couponId"])["couponType"]
                                    };
                                    clist.Add(obj);
                                }
                                parkingFeeInfo.FeeAttachID = JsonConvert.SerializeObject(clist);

                            }
                            res.Data = parkingFeeInfo;
                        }
                        else
                        {
                            err = (string)contentJo["msg"];
                        }
                    }
                    else
                    {
                        err = (string)retJo["ret_msg"];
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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig?.FailRetry ?? 0;
                int retryInterval = methodconfig != null && methodconfig.RetryInterval > 1 ? methodconfig.RetryInterval : 1;
                string payType = "01";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                        payType = "02";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "03";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "01";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "00";
                        break;
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new Dictionary<string, object>
                        {
                            {"parkCode", order.ThirdParkCode },
                            {"plate", order.PlateNo },
                            {"localOrderId", order.FeeID},
                            {"totalAmount", order.ParkingFee.ToString()},
                            {"unpayAmount", (order.OrderPrice - order.ChargeAmount).ToString()},
                            {"thirdDiscountAmount", "0"},
                            {"discountAmount", order.TotalDiscount.ToString()},
                            {"payMethod", payType},
                            {"payChannel", "06"},
                            {"thirdName","猫酷"}
                        };
                        var postjoin = Init(dataDict, "parking.openapi.v2.order.createPayOrder");
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postjoin
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"ret_code\":\"200\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject retJo = JObject.Parse(result.Data.Response);
                        if ((int)retJo["ret_code"] == 200)
                        {
                            var contentJo = retJo["content"];
                            if ((int)contentJo["ret_code"] == 200)
                            {

                                var tradeId = (string)contentJo["data"]["tradeId"];
                                var callbackResult = await PayParkingFeeCallBack(order, tradeId);
                                if (callbackResult.Item1)
                                {
                                    res.Data = true;
                                    err = "";
                                }
                                else
                                {
                                    err = callbackResult.Item2;
                                }

                            }
                            else
                            {
                                err = (string)contentJo["ret_msg"];
                            }
                        }
                        else
                        {
                            err = (string)retJo["ret_msg"];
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


        private async Task<Tuple<bool, string>> PayParkingFeeCallBack(ParkFeeOrder order, string tradeId)
        {
            var dataDict = new Dictionary<string, object>
                        {
                            { "parkCode", order.ThirdParkCode },
                            { "tradeId", tradeId },
                            {"thirdTradeId", order.OrderTradeNo},
                            {"thirdName", "猫酷"},
                            {"paidTime", GetPayedTime(order)}
                        };
            var postjoin = Init(dataDict, "parking.openapi.v2.order.payCallBack");
            var result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFeeCallBack", new List<string>()
                        {
                            postjoin
                        }, 1, IsProduct, pid: PID);
            var errmsg = "";
            if (result.Code == 1)
            {
                JObject retJo = JObject.Parse(result.Data.Response);
                if ((int)retJo["ret_code"] == 200)
                {
                    var contentJo = retJo["content"];
                    if ((int)contentJo["ret_code"] != 200)
                    {
                        errmsg = (string)contentJo["ret_msg"];
                    }
                    else
                    {
                        await CouponSync(order, tradeId);
                    }
                }
                else
                {
                    errmsg = (string)retJo["ret_msg"];
                }
            }
            else
            {
                errmsg = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
            }
            if (string.IsNullOrEmpty(errmsg))
            {
                return new Tuple<bool, string>(true, string.Empty);
            }
            else
            {
                return new Tuple<bool, string>(false, errmsg);
            }
        }

        private async Task CouponSync(ParkFeeOrder order,string tradeId)
        {
            try
            {
                if (order.FeeAttachID != null)
                {
                    var array = JArray.Parse(order.FeeAttachID);
                    if (array != null && array.Count > 0)
                    {
                        var list = new List<object>();
                        foreach (var pls in array)
                        {
                            var obj = new
                            {
                                couponId=(string)pls["couponId"],
                                thirdName = "猫酷",
                                parkCode=order.ThirdParkCode,
                                status ="00",
                                plate=order.PlateNo,
                                tradeId= tradeId,
                                type= (string)pls["type"],
                                currDiscountPrice= (string)pls["currDiscountPrice"],
                                discountValue= (string)pls["type"]=="02"? (string)pls["currDiscountPrice"] : (string)pls["currDiscountTime"],

                            };
                            list.Add(obj);
                        }
                        var dataDict = new Dictionary<string, object>
                        {
                            { "couponSyncRequestListJson", JsonConvert.SerializeObject(list) },
                        };
                        var postjoin = Init(dataDict, "parking.openapi.v2.order.syncCoupon");
                        await HttpRequestUtil.SendRequest(MallID, "CouponSync", new List<string>()
                        {
                            postjoin
                        }, 1, IsProduct, pid: PID);
                    }
                }
            }
            catch (Exception ex)
            {
                //次接口不计较是否成功或者失败
            }

        }

        private string GetPayedTime(ParkFeeOrder order)
        {
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if (null == order)
            {
                return now;
            }
            if (order.PayTime.HasValue)
            {
                DateTime df = DateTime.Parse("0001-01-01 00:00:00");
                if (df == order.PayTime.Value)
                {
                    return now;
                }
                return order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            return now;
        }
        #endregion
    }
}
