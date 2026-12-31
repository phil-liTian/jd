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
    /// 宜泊停车
    /// </summary>
    public class YbtcParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID   10255(环球Mall)
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public YbtcParkService(long mid, bool isProduct = false, long pid = 0)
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
                var Params = new
                {
                    carno = plateNo,
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   MerchantId,
                   EncryptHelper.StrToMd5All(string.Concat(Newtonsoft.Json.JsonConvert.SerializeObject(Params), /*MerchantId,*/ ParkFeeEncryptKey)),
                   plateNo
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJOR = JObject.Parse(result.Data.Response);
                    if ((int)contentJOR["state"] == 0)
                    {
                        var contentJO = contentJOR["result"];
                        res.Data = new ParkingFeeInfo()
                        {
                            ParkCode = (string)contentJO["parkcode"],//停车场编号                     
                            EntryTime = DateTime.Parse((string)contentJO["entertime"]),
                            ParkingMinutes = (int)contentJO["moneytime"],    // 停车时长（分钟）
                            ParkingTotalFee = Math.Round((double)contentJO["conamount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                            ParkingFee = Math.Round((double)contentJO["conamount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = !string.IsNullOrWhiteSpace(contentJOR.Value<string>("desc")) ? (string)contentJOR["desc"] : "车场系统错误";
                        switch ((int)contentJOR["state"])
                        {
                            case -1001001:
                                err = "系统错误";
                                break;
                            case -1001003:
                                err = "参数不完整";
                                break;
                            case -1001007:
                                err = "签名不正确";
                                break;
                            case -1102001:
                                err = "合作商信息错误";
                                break;
                            case -1101602:
                                err = "支付停车费用失败";
                                break;
                            case -1101603:
                                err = "查询停车费用失败";
                                break;
                            case -1108005:
                                err = "查询超时";
                                break;
                            case -1104001:
                                err = "车辆未入场";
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var Params = new
                        {
                            parkcode = order.ThirdParkCode,
                            carno = order.PlateNo,
                            conamount = Math.Round(order.ParkingFee / (double)100.0, 2, MidpointRounding.AwayFromZero).ToString("f2"),
                            entertime = DateTime.Parse(order.EntryTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            exittime = order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                            Qn = order.OrderTradeNo,
                        };

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           MerchantId,
                           EncryptHelper.StrToMd5All(string.Concat(Newtonsoft.Json.JsonConvert.SerializeObject(Params), /*MerchantId,*/ ParkFeeEncryptKey)),
                           Params.parkcode,
                           Params.carno,
                           Params.conamount.ToString(),
                           Params.entertime,
                           Params.exittime,
                           Params.Qn,
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"state\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["state"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = !string.IsNullOrWhiteSpace(contentJO.Value<string>("desc")) ? (string)contentJO["desc"] : "车场系统错误";
                            switch ((int)contentJO["state"])
                            {
                                case -1001001:
                                    err = "系统错误";
                                    break;
                                case -1001003:
                                    err = "参数不完整";
                                    break;
                                case -1001007:
                                    err = "签名不正确";
                                    break;
                                case -1102001:
                                    err = "合作商信息错误";
                                    break;
                                case -1101602:
                                    err = "支付停车费用失败";
                                    break;
                                case -1101603:
                                    err = "查询停车费用失败";
                                    break;
                                case -1108005:
                                    err = "查询超时";
                                    break;
                                case -1104001:
                                    err = "车辆未入场";
                                    break;
                            }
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
