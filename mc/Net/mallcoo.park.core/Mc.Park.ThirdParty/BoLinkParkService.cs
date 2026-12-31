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
    /// 供应商：bolink
    /// 星光购物中心10039
    /// </summary>
    public class BoLinkParkService : CommonParkServiceV3
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public BoLinkParkService(long mid, bool isProduct = false, long pid = 0)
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
                var data = new
                {
                    service_name = "GetParkingPaymentInfo",
                    parkId = parkId.ToString(),
                    PlateNo = plateNo,
                    freeMinutes = freeMinutes,
                    freeAmount = (freeAmount / 100.0)
                };
                var obj = new
                {
                    service_name = "pass_through",
                    uuid = Guid.NewGuid().ToString(),
                    union_id = Token,
                    park_id = parkId.ToString(),
                    data = data
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    JsonConvert.SerializeObject(obj)

                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["state"] == 1)
                    {
                        var jobject =JsonConvert.DeserializeObject<JObject>((string)contentJO["msg"]);
                        if ((int)jobject["state"] == 1)
                        {
                            var dataJO = jobject["data"];
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["feeId"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)dataJO["entryTime"]),
                                ParkingMinutes = (int)dataJO["parkingMinutes"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)dataJO["totalAmount"] * 100.0, // 单位(分)                          
                                ParkingFee = (double)dataJO["unPayAmount"] * 100.0+ (double)dataJO["deductionAmount"] * 100.0, // 单位(分)
                                FreeAmount = (double)dataJO["deductionAmount"] * 100.0, // 优惠总金额
                                PaidAmount = (double)dataJO["paidAmount"] * 100.0, // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = (string)jobject["errmsg"];
                        }
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var data = new
                        {
                            service_name = "PayParkingFee",
                            parkId = order.ThirdParkCode,
                            PlateNo = order.PlateNo,
                            feeId = order.FeeID,
                            payTime= order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            unPayAmount = order.OrderPrice / 100,
                            amount=order.OrderPrice/100,
                            deductionAmount=order.TotalDiscount/100
                        };
                        var obj = new
                        {
                            service_name = "pass_through",
                            uuid = Guid.NewGuid().ToString(),
                            union_id = Token,
                            park_id = order.ThirdParkCode,
                            data = data
                        };
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                             JsonConvert.SerializeObject(obj)
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"state\":\"1\",\"msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["state"] == 1)
                        {
                            var jobject = JsonConvert.DeserializeObject<JObject>((string)contentJO["msg"]);
                            if ((int)jobject["state"] == 1)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)jobject["errmsg"];
                            }
                        }
                        else
                        {
                            err = (string)contentJO["msg"];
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
