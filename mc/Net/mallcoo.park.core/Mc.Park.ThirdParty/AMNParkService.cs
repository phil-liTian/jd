using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    public class AMNParkService : KtParkService
    {
        #region 安满能  供应商系列
        /// <summary>
        ///  安满能  供应商系列
        /// </summary>
        /// <param name="mid"></param>
        public AMNParkService(long mid, bool isProduct = false, long pid = 0)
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

                var opTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var sign = EncryptHelper.StrToMd5All(string.Format("{0}{1}{2}", ParkFeeEncryptKey, opTime, ""));
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                    plateNo,
                    freeMinutes.ToString(),
                    freeAmount.ToString(),
                    opTime,
                    sign,
                    barcode//add by wulefu 2018-04-19
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JObject contentJO = JObject.Parse(docRoot.InnerText);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["entryTime"], "yyyy-MM-dd HH:mm:ss", null),//入场时间
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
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

                var opTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var sign = EncryptHelper.StrToMd5All(string.Format("{0}{1}{2}", ParkFeeEncryptKey, opTime, order.FeeID));

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        string payType = "0";//修改的是PayTypeDict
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
                            case Park.Enum.PayType.UmsWxPay:
                                payType = "2";
                                break;
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.MpPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxMin:
                                payType = "3";
                                break;
                            case Park.Enum.PayType.Cash:
                                payType = "4";
                                break;
                        }
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                            order.FeeID,
                            order.OrderTradeNo,
                            order.PaymentPlatformTradeNo,
                            order.PlateNo,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            order.ParkingFee.ToString(),
                            order.OrderPrice.ToString(),
                            order.FreeAmount.ToString(),
                            order.PayChannel.ToString(),
                            payType,
                            GetDeduDetails(order.DeductionDetails),
                            order.MemberInfo!=null ? order.MemberInfo.Bonus.ToString() : "0",
                            order.MemberInfo!=null ? order.MemberInfo.CardGrade : "",
                            order.MemberInfo!=null ? order.MemberInfo.CardNo : "",
                            order.MemberInfo!=null ? order.MemberInfo.Mobile : "",
                            opTime,
                            sign,
                            order.Barcode//add by wulefu 2018-04-19
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\"><s:Body><PayParkingFeeResponse xmlns=\"http://tempuri.org/\"><PayParkingFeeResult>{\"resCode\":\"0\",\"resMsg\":\"\",\"Introduction\":\"猫酷处理0元逻辑\"}</PayParkingFeeResult></PayParkingFeeResponse></s:Body></s:Envelope>";
                    }

                    if (result.Code == 1)
                    {
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(result.Data.Response);
                        JObject contentJO = JObject.Parse(docRoot.InnerText);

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

        private string GetDeduDetails(List<DeductionDetail> dedus)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var dedu in dedus)
            {
                if (dedu.Type != Enum.DeductionType.ThirdPrivilege)
                {
                    sb.Append("<DeductionDetail xmlns=\"http://schemas.datacontract.org/2004/07/PkCenterAppEngineService\">");
                    sb.Append(dedu.ToString());
                    sb.Append("</DeductionDetail>");
                }
            }

            return sb.ToString();
        }
        #endregion
    }
}
