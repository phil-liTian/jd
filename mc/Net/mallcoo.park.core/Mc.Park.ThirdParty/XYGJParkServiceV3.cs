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

    /// <summary>
    /// 云云接口
    /// 不支持时长，猫酷算金额优惠
    /// 在V2的基础上，通知接口的优惠总金额以实际优惠为准
    /// </summary>
    public class XYGJParkServiceV3 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public XYGJParkServiceV3(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>
        /// 停车费查询接口
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="cardNo"></param>
        /// <param name="memberCardID"></param>
        /// <param name="memberCardNo"></param>
        /// <param name="memberMobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="couponId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string  err=string.Empty;
            ResponseModel <ParkExternCall> result=null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var config = IsProduct ? Config.ProConfig : Config.PreConfig;
                var sign = EncryptHelper.StrToMd5All($"{config.ParkFeeEncryptKey}{parkId}").ToLower();
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "GetParkingPaymentInfo");
                string headsTemp = methodconfig.Headers.Replace("{a}", sign);
                methodconfig.Headers = headsTemp;
                var obj = new
                {
                    parkNumber = parkId,
                    plate = plateNo ?? "",
                    ticketCode = barcode ?? "",
                    orderId = "",
                    wxOpenId = "",
                    couponTime = "0"
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    JsonConvert.SerializeObject(obj)
                }, 1, IsProduct, pid: PID,methodConfig: methodconfig); 

                if (result.Code == 1)
                {
                    JObject conentJO = JObject.Parse(result.Data.Response);
                    if (((string)conentJO["status"]).ToLower() == "success")
                    {

                        var dataJo = conentJO["datas"];
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)dataJo["orderId"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJo["inTime"]),
                            ParkingMinutes = (int)dataJo["stopTimeTotal"],
                            ParkingTotalFee = (double)dataJo["payCharge"] * 100,//实付金额                      
                            ParkingFee = ((double)dataJo["payCharge"]) * 100,//实付金额
                            FreeAmount = freeAmount,
                            PaidAmount = 0,
                            FeeAttachID= JsonConvert.SerializeObject(new
                            {
                                outTradeNo = (string)dataJo["outTradeNo"],
                                getTime = (string)dataJo["getTime"]
                            })

                        };
                        res.Data = parkingFeeInfo;

                    }
                    else
                    {
                        err = (string)conentJO["errorCode"];
                    }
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



        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();
            try
            {
                var config = IsProduct ? Config.ProConfig : Config.PreConfig;
                var sign = EncryptHelper.StrToMd5All($"{config.ParkFeeEncryptKey}{order.ThirdParkCode}").ToLower();
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                string headsTemp = methodconfig.Headers.Replace("{a}", sign);
                methodconfig.Headers = headsTemp;
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "云优惠";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                        payType = "支付宝";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "微信";
                        break;
                }
                var paylist = new List<object>();
                if (order.OrderPrice > 0)
                {
                    paylist.Add(new
                    {
                        realCharge = (order.OrderPrice / 100).ToString("f2"),
                        payType = payType + "支付",
                        transactionID = order.PaymentPlatformTradeNo
                    });
                }
                if (order.TotalDiscount > 0)
                {
                    paylist.Add(new
                    {
                        realCharge = (order.TotalDiscount / 100.0).ToString("f2"),
                        payType = "优惠",
                        transactionID = Guid.NewGuid().ToString("N")
                    });
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        JObject getParkFeeReturn = JObject.Parse(order.FeeAttachID);
                        var obj = new
                        {
                            orderId = order.FeeID,
                            parkNumber = order.ThirdParkCode,
                            plate = order.PlateNo,
                            ticketCode = order.FeeID,
                            payCharge = (order.ParkingFee / 100).ToString("f2"),
                            realCharge = (order.ParkingFee / 100).ToString("f2"),
                            payTime = (order.PayTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss"),
                            payType,
                            payChannel = "自主缴费",
                            getTime = (string)getParkFeeReturn["getTime"],
                            outTradeNo = (string)getParkFeeReturn["outTradeNo"],
                            transactionID = order.OrderTradeNo,
                            payList = paylist
                        };
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            JsonConvert.SerializeObject(obj)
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
                        JObject conentJO = JObject.Parse(result.Data.Response);

                        if (((string)conentJO["status"]).ToLower() == "success")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)conentJO["errorCode"];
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

    }
}