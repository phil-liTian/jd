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
    /// 停简单平台 1.0
    /// </summary>
    public class TjdParkService : BaseParkService
    {

        #region 构造函数 
        /// <summary>
        /// 构造函数 
        /// </summary>
        /// <param name="mid"></param>
        public TjdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 查询停车费
        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var paramObjs = new
                {
                    service = "tcroute.parkinginfo.orderInfo",
                    carNum = plateNo,
                    freeMins = (freeMinutes).ToString(),
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    charset = "utf-8",
                    version = "1.0",
                    partner = MerchantId
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> { paramObjs.carNum, paramObjs.freeMins, EncryptHelper.GetSignByMD5(ParkFeeEncryptKey, paramObjs, false, true, "=", "&"), paramObjs.partner, paramObjs.timestamp }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["returnCode"] == "T")
                    {
                        if ((int)contentJO["isSuccess"] == 0)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["tradeId"],//停简单交易号                          
                                EntryTime = DateTime.ParseExact((string)contentJO["dateIn"], "yyyyMMddHHmmss", null),//入场时间
                                ParkingMinutes = (int)Math.Ceiling((int)contentJO["parkTime"] / (double)60.0),    // 停车时长（分钟）
                                ParkingTotalFee = Math.Round((double)contentJO["totalAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                                ParkingFee = Math.Round((double)contentJO["unPayAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)
                                FreeAmount = freeAmount + Math.Round((double)contentJO["deductionAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 优惠总金额
                                PaidAmount = Math.Round((double)contentJO["paidAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = (string)contentJO["errorMSG"];
                        }
                    }
                    else
                    {
                        err = (string)contentJO["returnMsg"];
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
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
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
                    var paramObj = new
                    {
                        service = "tcroute.parkinginfo.deductioninfo",
                        version = "1.0",
                        partner = MerchantId,
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        charset = "utf-8",
                        tradeId = order.FeeID, // 停简单订单号
                        deductionAmount = (Math.Round(order.ParkingFee / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString()//抵扣金额(停车场折扣券抵扣金额，非停简单支付金额)
                    };

                    if (order.ParkingFee > 0)
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> { EncryptHelper.GetSignByMD5(ParkFeeEncryptKey, paramObj, false, true, "=", "&"), paramObj.partner, paramObj.timestamp, paramObj.tradeId, paramObj.deductionAmount }, 1, IsProduct, pid: PID);
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"returnCode\": \"T\",\"isSuccess\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((string)contentJO["returnCode"] == "T")
                        {
                            if ((int)contentJO["isSuccess"] == 0)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)contentJO["errorMSG"];
                            }
                        }
                        else
                        {
                            err = (string)contentJO["returnMsg"];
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
