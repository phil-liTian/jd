using Mc.ClientUser.Service.ContractModel;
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
    public class AKWXCParkService : CommonParkServiceV3
    {
        #region 构造函数
        /// <summary>
        /// 测试 10067
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public AKWXCParkService(long mid, bool isProduct = false, long pid = 0)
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
                MallCardCModel mallCard = null;
                int vipGrade = 0;
                if (!string.IsNullOrWhiteSpace(cardNo) && !string.IsNullOrWhiteSpace(memberMobile))
                {
                    var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { CardNO = cardNo, MallID = Config.MallID, Mobile = memberMobile });
                    mallCard = mallCardRes.Data;
                    if (mallCard != null)
                    {
                        switch (mallCard.CardTitle.Substring(2))
                        {
                            case "积分卡":
                                vipGrade = 1;
                                break;
                            case "银卡":
                                vipGrade = 2;
                                break;
                            case "金卡":
                                vipGrade = 3;
                                break;
                            case "白金卡":
                                vipGrade = 4;
                                break;
                            case "黑卡":
                                vipGrade = 5;
                                break;
                           default:
                                vipGrade = 0;
                                break;
                        }

                    }
                }
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkId.ToString(),
                   plateNo,
                   barcode,
                   freeMinutes.ToString(),
                   (freeAmount / 100.0).ToString("f2"),
                   vipGrade.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"] * 100.0, // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"] * 100.0, // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"] * 100.0, // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"] * 100.0, // 已经支付过的金额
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
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.ThirdParkCode,
                           order.FeeID,
                           order.OrderTradeNo,
                           order.PaymentPlatformTradeNo,
                           order.PlateNo,
                           order.Barcode,
                           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           (Math.Round(order.ParkingFee / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString(),
                           (Math.Round(order.OrderPrice / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString(),
                           (Math.Round(order.FreeAmount / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.DeductionDetails.ConvertAll(x => x.ConvertAmount(x))),
                           order.PayChannel.ToString(),
                           payType,
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),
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
