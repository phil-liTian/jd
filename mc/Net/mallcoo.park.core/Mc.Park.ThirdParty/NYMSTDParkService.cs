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
    public class NYMSTDParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID  【10367】【南益美岁天地】
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public NYMSTDParkService(long mid, bool isProduct = false, long pid = 0)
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   ParkFeeEncryptKey,
                   plateNo,
                   freeAmount.ToString(),
                   freeMinutes.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["status"] == "success")
                    {
                        JObject data = (JObject)contentJO["datas"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)data["recordId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)data["inTime"]),
                            ParkingMinutes = (int)data["stopTimeTotal"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)data["charge"], // 单位(分)                          
                            ParkingFee = (double)data["payCharge"], // 单位(分)
                            FreeAmount = (double)data["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)data["paidTotal"], // 已经支付过的金额
                        };
                    }
                    else
                    {
                        var errorCode = (string)contentJO["errorCode"];
                        switch (errorCode)
                        {
                            case "600004":
                                err = "MQ超时";
                                break;
                            case "600006":
                                err = "算费失败,云上无入场记录";
                                break;
                            case "600007":
                                err = "MQ服务器未连接";
                                break;
                            case "900001":
                                err = "算费异常";
                                break;
                            case "100003":
                                err = "停车场算费异常";
                                break;
                            default:
                                err = "车场查费接口异常";
                                break;
                        }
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
                JObject getParkFeeReturn = JObject.Parse(order.Extensions);
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           ParkFeeEncryptKey,
                           order.FeeID,
                           order.PlateNo,
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           "微信",
                           (string)getParkFeeReturn["datas"]["getTimes"],
                           order.FreeMinutes.ToString(),
                           ((decimal)order.FreeAmount-(decimal)order.FreeMinutesValue).ToString("f2"),
                           "[0,0]",
                           order.OrderNo
                        }, 1, IsProduct, pid: PID);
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
                            err = "通知车场失败！";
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
