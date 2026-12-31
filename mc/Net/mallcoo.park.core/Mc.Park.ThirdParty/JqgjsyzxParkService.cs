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
    /// 金桥国际商业中心 10541，10540
    /// </summary>
    public class JqgjsyzxParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 金桥国际商业中心
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public JqgjsyzxParkService(long mid, bool isProduct = false, long pid = 0)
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
            //parkId = "11111999991542014312";
            //freeAmount = 500;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    plateNo
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject dataJO = JObject.Parse(result.Data.Response);
                    if ((int)dataJO["Head"]["Code"] == 200)
                    {
                        JObject contentJO = (JObject)dataJO["Body"]["Data"];
                        if ((string)contentJO["Status"] != "未入场" && (string)contentJO["Status"] != "已支付")//第三方说明通过文字判断
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["BusID"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)contentJO["InDateTime"]),
                                ParkingMinutes = (int)contentJO["totalSecs"] / 60,    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJO["totalAmount"]) * 100, // 单位(分)                          
                                ParkingFee = ((double)contentJO["PayAmount"]) * 100, // 单位(分) 应付金额（优惠前）
                                FreeAmount = freeAmount, // 
                                // PaidAmount = ((double)contentJO["AlreadyPay"]), // 已经支付过的金额
                                FeeAttachID = (string)contentJO["totalSecs"] + "," + (string)contentJO["PaySecs"],//记录下来，缴费接口需要传入
                            };
                        }
                        else
                        {
                            err = (string)contentJO["Status"];
                        }
                    }
                    else
                    {
                        err = (string)dataJO["Head"]["ErrMsg"];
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
            /*
             {"code":"200","data":{"deductionAmount":10200,"entryTime":"2018-07-12 11:45:57","feeId":"100130,220010525,243514","paidAmount":0,"parkingMinutes":16036,"resCode":0,"resMsg":"ok","totalAmount":53500,"unPayAmount":53500},"msg":"ok"}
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
            ResponseModel<ParkExternCall> result1 = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "微信";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                        payType = "支付宝";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "现金";
                        break;
                }
                if (order.OrderPrice == 0)
                    payType = "无";

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            order.PlateNo,
                            (order.ParkingFee/100.0).ToString(),
                            order.OrderTradeNo,
                            (order.ParkingFee/100.0).ToString(),
                            order.FeeID,
                            payType,
                            !string.IsNullOrEmpty(order.FeeAttachID)?order.FeeAttachID.Split(',')[0]:"0",
                            !string.IsNullOrEmpty(order.FeeAttachID)?order.FeeAttachID.Split(',')[1]:"0",
                        }, 1, IsProduct, pid: PID);

                        if (order.FreeAmount > 0)
                        {
                            result1 = await HttpRequestUtil.SendRequest(MallID, "PayParkingFeeDiscount", new List<string>()
                            {
                                order.FeeID,
                                (order.FreeAmount/100.0).ToString(),
                            }, 1, IsProduct, pid: PID);
                        }
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1 && (order.FreeAmount == 0 || (order.FreeAmount > 0 && result1.Code == 1)))
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["Code"] == 200)
                        {
                            if (order.FreeAmount == 0)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                JObject contentJO1 = JObject.Parse(result1.Data.Response);
                                if ((int)contentJO1["Code"] == 200)
                                {
                                    res.Data = true;
                                    err = "";
                                }
                                else
                                {
                                    err = (string)contentJO1["Msg"];
                                }
                            }
                        }
                        else
                        {
                            err = (string)contentJO["Msg"];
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
