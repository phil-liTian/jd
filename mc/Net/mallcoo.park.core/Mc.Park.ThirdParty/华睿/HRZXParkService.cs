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
    /// 华睿智兴 -- 光明大仟里【12504】
    /// http://doc.falezx.com/apiDocs/getCarFee
    /// </summary>
    public class HRZXParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HRZXParkService(long mid, bool isProduct = false, long pid = 0)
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
                List<HRZXCoupon> couponList = new List<HRZXCoupon>();
                if (freeMinutes > 0)
                {
                    var coupon = new HRZXCoupon
                    {
                        isUse = 0,
                        parkingNo = parkId,
                        couponName = "时长优惠",
                        businessName = "猫酷",
                        discountType = 1,
                        discountValue = freeMinutes,
                        pushNum = "MC12345678",
                        couponNo =  Guid.NewGuid().ToString().Replace("-", "")
                    };
                    couponList.Add(coupon);
                }
                if (freeAmount > 0)
                {
                    var coupon = new HRZXCoupon
                    {
                        isUse = 0,
                        parkingNo = parkId,
                        couponName = "金额优惠",
                        businessName = "猫酷",
                        discountType = 2,
                        discountValue = (int)freeAmount,
                        pushNum = "MC12345678",
                        couponNo = Guid.NewGuid().ToString().Replace("-", "")
                    };
                    couponList.Add(coupon);
                }
                var paramStr = JsonConvert.SerializeObject(new
                {
                    parkingNo = parkId,
                    carNo = (!string.IsNullOrWhiteSpace(plateNo) ? plateNo : barcode),
                    couponList = JsonConvert.SerializeObject(couponList)
                });
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   paramStr
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        if ((bool)contentJO["success"])
                        {
                            JObject dataResult = (JObject)contentJO["result"];
                            int ParkingMinutes = 0;
                            DateTime EntryTime = DateTime.Now;
                            double totalAmount = 0;
                            double disAmount = 0;
                            try
                            {
                                EntryTime = DateTime.Parse((string)dataResult["chargeTime"]);
                                var diff = DateTime.Parse((string)dataResult["endChargeTime"]) - DateTime.Parse((string)dataResult["chargeTime"]);
                                ParkingMinutes = (int)diff.TotalMinutes;
                                if (!string.IsNullOrWhiteSpace((string)dataResult["totalAmount"]))
                                {
                                    totalAmount = (double)dataResult["totalAmount"];
                                }
                                if (!string.IsNullOrWhiteSpace((string)dataResult["disAmount"]))
                                {
                                    disAmount = (double)dataResult["disAmount"];
                                }
                            }
                            catch{}
                            res.Data = new ParkingFeeInfo()
                            {                         
                                EntryTime = EntryTime,
                                ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                                ParkingTotalFee = totalAmount, // 单位(分)                          
                                ParkingFee = totalAmount, // 单位(分)
                                FreeAmount = disAmount, // 优惠总金额
                                PaidAmount = 0, // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = (string)contentJO["message"];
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
                int payType = 3;
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = 2;
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = 1;
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = 0;
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var paramStr = JsonConvert.SerializeObject(new
                        {
                            parkingNo = order.ThirdParkCode,
                            carNo = (!string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode),
                            chargeTime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            totalAmount = (int)order.ParkingFee,
                            couponAmount = (int)order.OrderPrice,
                            disAmount = (int)order.TotalDiscount,
                            outTradeNo = order.OrderTradeNo,
                            payType = payType,
                            endChargeTime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            endTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        });
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           paramStr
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

                        if ((int)contentJO["code"] == 200)
                        {
                            res.Data = (bool)contentJO["success"];
                            err = (string)contentJO["message"];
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

    #region 优惠对象
    public class HRZXCoupon
    {
        /// <summary>
        /// 打折类型 1.时长减免 2.金额减免
        /// </summary>
        public int discountType { get; set; }

        /// <summary>
        /// 打折的值
        /// </summary>
        public int discountValue { get; set; }

        /// <summary>
        /// 时长优惠和金额优
        /// </summary>
        public string couponName { get; set; }

        /// <summary>
        /// 优惠券详情编号
        /// </summary>
        public string couponNo { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string businessName { get; set; }

        /// <summary>
        /// 发行的编号	
        /// </summary>
        public string pushNum { get; set; }

        /// <summary>
        /// 打折时间
        /// </summary>
        public string discountTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string endDate { get; set; }

        /// <summary>
        /// 是否使用[0.否 1.是]
        /// </summary>
        public int isUse { get; set; }

        /// <summary>
        /// 车场编号[由华睿智兴分配，每一个项目都有唯一的车场编号]
        /// </summary>
        public string parkingNo { get; set; }
    }
    #endregion
}
