using Mc.Mall.Code;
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
    /// <summary>
    ///  v0的区别。cardno传交易编号，vo传的是会员卡号
    /// </summary>
    public class WSZYParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID   【10244】【武商众圆广场】
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public WSZYParkService(long mid, bool isProduct = false, long pid = 0)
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
                   parkId.ToString(),
                   plateNo,
                   barcode,
                   freeMinutes.ToString(),
                   freeAmount.ToString(),
                   memberMobile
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
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"] + freeAmount, //优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                            OfflineDeduction = (string)contentJO["offlineDeduction"], // 线下优惠描述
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
                    case Park.Enum.PayType.CmbNoSecPay:
                    case Park.Enum.PayType.CmbPay:
                        payType = "26";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        if (order.MemberInfo != null && string.IsNullOrWhiteSpace(order.MemberInfo.UserMobile))
                        {
                            order.MemberInfo.UserMobile = "";//null转为空字符串 modified by fmf@20180108
                        }

                        //对象处理
                        var deduction = new List<DeductionDetail_WS>();
                        if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        {
                            foreach (var item in order.DeductionDetails)
                            {
                                DeductionDetail_WS model = new DeductionDetail_WS();
                                model.Amount = item.Amount;
                                model.Identify = item.Identify;
                                model.Minutes = item.Minutes;
                                //4：第三方优惠.当是第三方优惠的时候都传
                                if (item.Identify.IndexOf("WSPN_RightsID_") > -1)//WSPN_RightsID_这个判断前缀，来自”车牌优惠“对接接口
                                {
                                    model.Type = Enum.DeductionType.ThirdPrivilege;
                                }
                                else
                                {
                                    if (item.Type.GetValue() == 9)
                                    {
                                        model.Type = Enum.DeductionType.Bonus;
                                    }
                                    else
                                    {
                                        model.Type = item.Type;
                                    }
                                }
                                //model.Type = item.Type;
                                deduction.Add(model);
                            }
                        }

                        //临时处理order.MemberInfo，因为第三方车场不接受Null，需要把Null改成""
                        //edit by wulefu 2018-08-30
                        #region
                        try
                        {
                            var paymentPlatformTradeNo = !string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? order.PaymentPlatformTradeNo : "";
                            if (order.MemberInfo == null)
                            {
                                order.MemberInfo = new ParkMemberInfo();
                            }
                            if (order.MemberInfo.UserMobile == null)
                            {
                                order.MemberInfo.UserMobile = "";
                            }
                            if (order.MemberInfo.Mobile == null)
                            {
                                order.MemberInfo.Mobile = "";
                            }
                            if (order.MemberInfo.CardID == null)
                            {
                                order.MemberInfo.CardID = "";
                            }
                            if (order.MemberInfo.CardNo == null)
                            {
                                order.MemberInfo.CardNo = "";
                            }
                            if (order.MemberInfo.CardGrade == null)
                            {
                                order.MemberInfo.CardGrade = "";
                            }
                            order.MemberInfo.CardNo = paymentPlatformTradeNo;
                        }
                        catch
                        {

                        }
                        #endregion


                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.ThirdParkCode,
                           order.FeeID,
                           order.OrderTradeNo,
                           order.PaymentPlatformTradeNo,
                           order.PlateNo,
                           order.Barcode,
                           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction).ToLower(),
                           order.PayChannel.ToString(),
                           payType,
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo).ToLower(),
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "<soapenv:Body><PayParkingFeeResponse soapenv:encodingStyle='http://schemas.xmlsoap.org/soap/encoding/'><PayParkingFeeReturn xsi:type='xsd: string'>{\"resCode\":\"0\",\"resMsg\":\"\",\"Introduction\":\"猫酷处理0元逻辑\"}</PayParkingFeeReturn></PayParkingFeeResponse></soapenv:Body>";
                    }

                    if (result.Code == 1)
                    {
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(result.Data.Response);
                        JObject contentJO = JObject.Parse(docRoot.InnerText);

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

class DeductionDetail_WS
{
    /// <summary>
    /// 抵扣类型
    /// </summary>
    public Mc.Park.Enum.DeductionType Type { get; set; }

    /// <summary>
    /// 抵扣标识 （积分为积分数，其他均为ID）
    /// </summary>
    public string Identify { get; set; }

    /// <summary>
    /// 抵扣时长
    /// </summary>
    public int Minutes { get; set; }

    /// <summary>
    /// 抵扣金额
    /// </summary>
    public double Amount { get; set; }
}