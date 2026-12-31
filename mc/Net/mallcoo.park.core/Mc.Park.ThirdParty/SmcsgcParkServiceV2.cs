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
    /// <summary>
    /// SM成都成华城市广场
    /// 宜泊停车
    /// </summary>
    public class SmcsgcParkServiceV2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID 11545 11544
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public SmcsgcParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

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
                var parms = new
                {
                    parkId = parkId,
                    plateNo = plateNo,
                    barcode = barcode ?? "",
                    freeMinutes = freeMinutes,
                    freeAmount = freeAmount,
                };
                var parmsJson = Newtonsoft.Json.JsonConvert.SerializeObject(parms);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   MerchantId,
                   EncryptHelper.StrToMd5All(string.Concat(parmsJson, ParkFeeEncryptKey)),
                   parmsJson
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            ParkCode = parkId,//停车场编号   
                            FeeId = (string)contentJO["feeId"],
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinute"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"] + (double)contentJO["deductionAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                            FeeAttachID = (string)contentJO["exitTime"],
                        };
                    }
                    else
                    {
                        err = !string.IsNullOrWhiteSpace(contentJO.Value<string>("resMsg")) ? (string)contentJO["resMsg"] : "车场系统错误";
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

                string payType = "0";//4其他支付方式
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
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
                        payType = "3";
                        break;
                    default:
                        payType = "0";
                        break;
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    DateTime exitTime = DateTime.Now;
                    DateTime.TryParse(order.FeeAttachID, out exitTime);
                    if (order.ParkingFee > 0)
                    {
                        var parms = new
                        {
                            parkId = order.ThirdParkCode,
                            feeId = order.FeeID,
                            orderNo = order.OrderTradeNo,
                            thirdTradeNo = string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? order.OrderTradeNo : order.PaymentPlatformTradeNo,
                            plateNo = order.PlateNo,
                            barcode = order.Barcode,
                            payTime = order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                            unPayAmount = (order.OrderPrice - order.ChargeAmount),
                            amount = order.ParkingFee,
                            deductionAmount = order.TotalDiscount,
                            deductionDetails = order.DeductionDetails,
                            payChannel = 0,
                            payType = payType,
                            exitTime = exitTime
                        };
                        var parmsJson = Newtonsoft.Json.JsonConvert.SerializeObject(parms);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           MerchantId,
                           EncryptHelper.StrToMd5All(string.Concat(parmsJson,ParkFeeEncryptKey)),
                           parmsJson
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

                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = !string.IsNullOrWhiteSpace(contentJO.Value<string>("resMsg")) ? (string)contentJO["resMsg"] : "车场系统错误";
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

