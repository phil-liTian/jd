using Mc.CacheEntity;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using Newtonsoft.Json;

namespace Mc.Park.ThirdParty
{ 
    /// <summary>
    /// 九方，添加通知优惠，总优惠，超过车费，按车费定优惠
    /// </summary>
    public class YiDianTingParkServiceV1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///一点停
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public YiDianTingParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig Init(string method)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var methodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            var config = IsProduct ? Config.ProConfig : Config.PreConfig;
            var authorization = Convert.ToBase64String(Encoding.Default.GetBytes($"{config.Token}:{timestamp}"));
            var sign = EncryptHelper.StrToMd5All($"{config.Token}:{timestamp}:{config.ParkFeeEncryptKey}").ToLower();
            methodConfig.RelativeUrl += sign;
            methodConfig.Headers = methodConfig.Headers.Replace("{0}", authorization);
            return methodConfig;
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
                var methodconfig = Init("GetParkingPaymentInfo");
                List<object> couponList = new List<object>();
                if (freeMinutes > 0)
                {
                    var coupon = new
                    {
                        couponName = $"优惠{freeMinutes}分钟",
                        reliefType = 4,
                        faceValue = "" + freeMinutes,
                        couponCode = Guid.NewGuid().ToString().Replace("-", "")
                    };
                    couponList.Add(coupon);
                }
                //if (freeAmount > 0)
                //{
                //    var coupon = new
                //    {
                //        couponName = $"优惠{freeAmount/100.0}元",
                //        reliefType = 1,
                //        faceValue = ""+freeAmount/100.0,
                //        couponCode = Guid.NewGuid().ToString().Replace("-","")
                //    };
                //    couponList.Add(coupon);
                //}
                var obj = new
                {
                    parkCode = parkId,
                    carCode = plateNo,
                    randomCode = barcode,
                    couponList
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    JsonConvert.SerializeObject(obj)
                }, 1, IsProduct, pid: PID, config: Config, methodConfig: methodconfig);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["status"] == 1)
                    {
                        var dataJo = contentJO["data"];
                        string couponListStr = null;
                        double freeAmountTotal = freeAmount;
                        if (freeMinutes > 0 && dataJo["couponList"] != null)
                        {
                            freeAmountTotal += (double)dataJo["couponList"][0]["couponValue"] * 100;
                            couponListStr = JsonConvert.SerializeObject(dataJo["couponList"]);
                        }
                        res.Data = new ParkingFeeInfo
                        {
                            FeeAttachID = couponListStr,
                            FeeId = (string)dataJo["parkingCode"],
                            EntryTime = DateTime.ParseExact((string)dataJo["enterDate"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = (int)dataJo["parkingTime"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJo["parkingFee"] * 100.0, // 单位(分)                          
                            ParkingFee = (double)dataJo["shouldPayValue"] * 100.0, // 单位(分)
                            FreeAmount = freeAmountTotal, // 优惠总金额
                            PaidAmount = (double)dataJo["paidValue"] * 100.0 // 已经支付过的金额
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
                err = $"接口异常：{ex.Message}";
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
                var methodconfig = Init("PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int payType = 0;
                if (order.OrderPrice == 0)
                {
                    payType = 8;
                }
                else
                {
                    switch (order.PayType)
                    {
                        case Park.Enum.PayType.AliAppPay:
                        case Park.Enum.PayType.AliWapPay:
                        case Park.Enum.PayType.AliPay:
                        case Park.Enum.PayType.AliPayWap:
                        case Park.Enum.PayType.AliJsPay:
                        case Park.Enum.PayType.AliMinPay:
                            payType = 5;
                            break;
                        case Park.Enum.PayType.AliNoSec:
                            payType = 17;
                            break;
                        case Park.Enum.PayType.UnionPayAllWay:
                        case Park.Enum.PayType.UnionPay:
                        case Park.Enum.PayType.UnionPayControl:
                            payType = 6;
                            break;
                        case Park.Enum.PayType.WeixinPay:
                        case Park.Enum.PayType.MpPay:
                        case Park.Enum.PayType.WftWx:
                        case Park.Enum.PayType.UmsWxPay:
                        case Park.Enum.PayType.WxMin:
                            payType = 4;
                            break;
                        case Park.Enum.PayType.WxNoSec:
                        case Park.Enum.PayType.WxPointNoSec:
                            payType = 21;
                            break;

                        case Park.Enum.PayType.Cash:
                            payType = 1;
                            break;
                    }
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var faceValue = ((double)order.TotalDiscount).ConvertUnit('/');
                        List<couponItemYDT> list = new List<couponItemYDT>();
                        double timeFreeAmount = 0;
                        if (!string.IsNullOrWhiteSpace(order.FeeAttachID))
                        {
                            try
                            {
                                var itemTime = JsonConvert.DeserializeObject<List<couponItemYDT>>(order.FeeAttachID);
                                timeFreeAmount = double.Parse(itemTime[0].couponValue.ToString());
                                list.Add(itemTime[0]);
                            }
                            catch (Exception ex){
                            }
                        }
                        if (order.FreeAmount > 0 && order.FreeAmount > timeFreeAmount)
                        {
                            couponItemYDT itemAmount = new couponItemYDT()
                            {
                                couponName = "优惠金额",
                                couponValue = decimal.Parse((order.FreeAmount.ConvertUnit('/') - timeFreeAmount).ToString()),
                                reliefType = 1,
                                faceValue = (decimal.Parse((order.FreeAmount.ConvertUnit('/') - timeFreeAmount).ToString())),
                                couponCode = Guid.NewGuid().ToString().Replace("-", "")
                            };
                            list.Add(itemAmount);
                        }
                        var obj = new
                        {
                            paymentMode = payType,
                            parkCode = order.ThirdParkCode,
                            parkingCode = order.FeeID,
                            chargeDate = order.CreateTime.ToString("yyyyMMddHHmmss"),
                            payDate = (order.PayTime ?? DateTime.Now).ToString("yyyyMMddHHmmss"),
                            actPayCharge = order.OrderPrice / 100.0,
                            payOrigin = 0,
                            billCode = order.OrderNo,
                            //couponList = order.FeeAttachID != null ? JsonConvert.DeserializeObject<object>(order.FeeAttachID) : null,
                            couponList = list
                        };
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>
                        {
                            JsonConvert.SerializeObject(obj)
                        }, 1, IsProduct, pid: PID, config: Config, methodConfig: methodconfig);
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
                err = $"接口异常:{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion
    }

    public class couponItemYDT
    {
        public string couponName { get; set; }

        public decimal couponValue { get; set; }
        
        public string couponCode { get; set; }

        public int reliefType { get; set; }
        
        public decimal faceValue { get; set; }
    }

}
