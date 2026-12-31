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
    /// 天津大悦城停车缴费接口
    /// </summary>
    public class TjJoycityParkService : BaseParkService
    {
        #region 构造函数 46
        /// <summary>
        /// 构造函数 46
        /// </summary>
        /// <param name="mid"></param>
        public TjJoycityParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
            //MallIDList = new List<long> { 46 };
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
                var timeStamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                var nonce = CommonHelper.getString(6);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                    timeStamp,
                    nonce,
                    EncryptHelper.CreateSN(timeStamp, nonce, "GetParkingPaymentInfo"),
                    plateNo,
                    freeMinutes.ToString(),
                    freeAmount.ToString()
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["entryTime"], "yyyy-MM-dd HH:mm:ss", null),//入场时间
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = Math.Round((double)contentJO["totalAmount"], 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                            ParkingFee = Math.Round((double)contentJO["unPayAmount"], 2, MidpointRounding.AwayFromZero), // 单位(分)
                            FreeAmount = Math.Round((double)contentJO["deductionAmount"], 2, MidpointRounding.AwayFromZero), // 优惠总金额
                            PaidAmount = Math.Round((double)contentJO["paidAmount"], 2, MidpointRounding.AwayFromZero), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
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
                    if (order.ParkingFee > 0)
                    {
                        var timeStamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                        var nonce = CommonHelper.getString(6);
                        string payType = "0";//修改的是PayTypeDict
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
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
                            case Park.Enum.PayType.AliNoSec:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.WxMin:
                                payType = "3";
                                break;
                            case Park.Enum.PayType.Cash:
                                payType = "4";
                                break;
                        }
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                            timeStamp,
                            nonce,
                            EncryptHelper.CreateSN(timeStamp, nonce, "PayParkingFee"),
                            order.FeeID, order.PlateNo,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            order.ParkingFee.ToString(),
                            order.OrderPrice.ToString(),
                            order.FreeAmount.ToString(),
                            payType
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

                        if ((string)contentJO["resCode"] == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["resMsg"];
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
