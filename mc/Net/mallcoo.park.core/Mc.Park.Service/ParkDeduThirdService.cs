
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using Mc.MVip.Contract.Param;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Model;
using Mc.ClientUser.Service.ContractModel;
using Mc.Park.Entity;
using Mc.Mall.Code;

namespace Mc.Park.Service
{
    public class ParkDeduThirdService : BasicParkService
    {
        /// <summary>
        ///  获取第三方优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardID"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public ParkDeduThirdEntity GetThirdParkDedu(long mallID, MallCardCModel mallCard, ParkFeeOrder order, out string err, string anyPara = "")
        {//此处除了无感支付，其他情况时order=null
            if (ConfigUtil.EnvironmentType != 2)
            {
                return GetThirdParkDeduTest(mallID: mallID, mallCard: mallCard, order: order, err: out err, anyPara: anyPara);
            }

            err = string.Empty;
            ParkDeduThirdEntity dedu = new ParkDeduThirdEntity();

            try
            {
                ApiResult<string> calcVipParkFree = null;
                JObject contentJO = null;
                switch (mallID)
                {
                    case 212:
                        #region 阳光新业
                        var calcVipParkFreeAny = MallCardOutSideHelper.Any(mallID, "CalcVipParkFree", new List<string>() { mallCard.RefID });

                        if (calcVipParkFreeAny.m == 1)
                        {
                            dedu.DeduMinutes = double.Parse(calcVipParkFreeAny.d.Response.GetXmlElementText("VipTypeFree", true)) * 60 + double.Parse(calcVipParkFreeAny.d.Response.GetXmlElementText("SaleFree", true)) * 60;
                            dedu.DeduIds = calcVipParkFreeAny.d.Response.GetXmlString("serverbillids");
                            dedu.DeduInfo = calcVipParkFreeAny.d.Response.GetXmlElementText("Hello", true);//.SubStringByLength(40);
                            dedu.Message = calcVipParkFreeAny.d.Response.GetXmlElementText("msg", true);
                        }
                        else
                        {
                            err = calcVipParkFreeAny._e;
                        }

                        if (dedu.DeduInfo != null && dedu.DeduInfo.Length > 20)
                            dedu.DeduInfo = dedu.DeduInfo.Substring(0, 20);
                        break;
                    #endregion
                    case 10502:
                    case 10570:
                        #region 成都华润万象城,深圳华润万象天地
                        if (anyPara != "")
                        {
                            contentJO = JObject.Parse(anyPara);
                            string parkingFee = (string)contentJO["parkingFee"];

                            calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                            {
                                Method = "CalcVipParkFree",
                                //一会儿再修改字段值来获取
                                Args = new List<string>() { mallCard.RefID, parkingFee },
                                MallID = mallID
                            });

                            if (calcVipParkFree.Code == 1)
                            {
                                JObject JO = JObject.Parse(calcVipParkFree.Data);

                                dedu.DeduAmount = (double)JO["RETURN_DATA"]["BenefitAmt"] * 100;
                                dedu.DeduIds = (string)JO["RETURN_DATA"]["CampId"];
                                dedu.DeduInfo = (string)JO["RETURN_DATA"]["CampName"];
                                dedu.Message = (string)JO["RETURN_DATA"]["CampName"];
                                dedu.DeduMinutes = 0;
                            }
                            else
                            {
                                err = calcVipParkFree.Message;
                            }

                            if (dedu.DeduInfo != null && dedu.DeduInfo.Length > 20)
                                dedu.DeduInfo = dedu.DeduInfo.Substring(0, 20);
                        }
                        break;
                    #endregion
                    case 10070:
                        #region 龙盛国际商业广场
                        if (mallCard.RefID == "")
                        {
                            //测试第三方优惠
                            dedu.DeduIds = "testid";
                            dedu.DeduMinutes = 0;
                            dedu.DeduAmount = 100;
                            dedu.DeduInfo = "第三方优惠1元";
                        }
                        break;
                    #endregion
                    case 10132:
                    case 10131:
                    case 10233:
                        #region 上海恒隆广场
                        var data = new
                        {
                            PhoneCountryCode = "86",
                            //BenefitCode = "B00013"
                            MobileNumber = mallCard.Mobile,
                        };
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "GetBenefitList",//"GetBenefitItem",
                            //一会儿再修改字段值来获取
                            Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(data) },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["ReturnCode"] == 0)
                            {
                                JArray contentJA = (JArray)contentJO["BenefitList"];
                                if (contentJA?.Count > 0)
                                {
                                    foreach (var item in contentJA)
                                    {
                                        if ((int)item["RemainUseTimes"] == 0)
                                            break;
                                        dedu.DeduIds = (string)item["BenefitCode"];//DateTime.Now.ToString("yyyyMMddHHmmss");
                                        if ((int)item["ParkingFeeType"] == 1)
                                        {
                                            dedu.DeduMinutes = (double)item["FreeParkingHours"] * 60;
                                        }
                                        else
                                        {
                                            dedu.DeduAmount = (double)item["FreeParkingAmount"] * 100;
                                        }
                                        dedu.DeduInfo = (string)item["BenefitName"];
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                err = (string)contentJO["ReturnMessage"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        /*GetBenefitItem {"BenefitItem":{"BenefitCode":"B00013","BenefitName":"免费停车2小时","LimitedUseTimes":1,"BenefitType":100000006,"BenefitBeginDate":"2018-05-01","BenefitEndDate":"2118-12-31","FreeParkingHours":2,"FreeParkingAmount":30.0000,"ParkingFeeType":0,"RemainUseTimes":0},"ReturnCode":0,"ReturnMessage":null,"ReturnTime":"2018-06-28 11:03:53"}
                         ParkingRedemption {"RewardRedempResultList":null,"BenifitRedempResult":{"RedempCode":"BR180628000013","BenefitCode":"B00013","CreateTime":"2018-06-28 14:02:11","RedempResultFlag":0,"RedempResultMessage":null},"AvailablePoints":0,"RedeemedPoints":0,"ReturnCode":0,"ReturnMessage":"权益兑换成功","ReturnTime":"2018-06-28 14:02:39"}
                         VoidParkingRedemption {"AvailablePoints":2600480,"RedeemedPoints":76980,"RefundablePoints":0,"UnRefundablePoints":0,"UnRefundableReason":null,"ReturnCode":0,"ReturnMessage":"","ReturnTime":"2018-06-28 14:00:13"}
                         */
                        break;
                    #endregion
                    default:
                        #region 标准版第三方优惠
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "CalcVipParkFree",
                            //一会儿再修改字段值来获取
                            Args = new List<string>() { mallCard.RefID },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["m"] == 1)
                            {
                                dedu.DeduIds = (string)contentJO["d"]["DeduIds"];
                                dedu.DeduMinutes = (double)contentJO["d"]["DeduMinutes"];
                                dedu.DeduAmount = (double)contentJO["d"]["DeduAmount"];
                                dedu.DeduInfo = (string)contentJO["d"]["DeduInfo"];
                            }
                            else
                            {
                                err = (string)contentJO["e"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        break;
                        #endregion
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
            return dedu;
        }

        /// <summary>
        /// 核销第三方优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardID"></param>
        /// <param name="plateNo"></param>
        /// <param name="parkingMinutes"></param>
        /// <param name="timeBegin">入场时间</param>
        /// <param name="timeEnd">离场时间</param>
        /// <param name="bonus">扣减积分</param>
        /// <param name="vipTypeFree">卡类型可享受优惠小时数</param>
        /// <param name="saleFree">消费可享受优惠小时数</param>
        /// <param name="deduIds">该会员当日消费记录ID数组</param>
        /// <param name="payTypeCode"></param>
        /// <param name="payMoney"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool UseThirdParkDedu(long mallID, ParkFeeOrder order, out string err, string anyPara = "")
        {
            if (ConfigUtil.EnvironmentType != 2)
            {
                return UseThirdParkDeduTest(mallID: mallID, order: order, err: out err, anyPara: anyPara);
            }

            err = string.Empty;
            bool flag = false;

            try
            {
                ApiResult<string> calcVipParkFree = null;
                switch (mallID)
                {
                    case 212:
                        #region 阳光新业
                        var payments = string.Format("<BillPayment><PayTypeCode>{0}</PayTypeCode><PayMoney>{1}</PayMoney></BillPayment>", order.PayType.GetValue(), order.OrderPrice);
                        var calcVipParkFreeAny = MallCardOutSideHelper.Any(mallID, "MarkVipSalePark", new List<string>()
                    {
                            order.MemberInfo.CardID,
                            order.PlateNo,
                            order.ParkingMinutes.ToString(),
                            order.EntryTime,
                            order.PayTime.HasValue ?order.PayTime.Value.ToString("yyyy-MM-dd") :DateTime.Now.ToString("yyyy-MM-dd"),
                            order.Bonus.ToString(),
                            "0.0",
                            "0.0",
                            order.ThirdPrivilegeID,
                            payments
                    });
                        if (calcVipParkFreeAny.m == 1)
                            flag = true;
                        else
                            err = calcVipParkFreeAny._e;
                        break;
                    #endregion
                    case 10502:
                    case 10570:
                        #region 成都华润万象城,深圳华润万象天地
                        if (anyPara != "")
                        {
                            //JObject contentJO = JObject.Parse(anyPara);
                            //string serialNo = (string)contentJO["serialNo"];
                            //string parkingFee = (string)contentJO["parkingFee"];
                            AnyParam para = new AnyParam()
                            {
                                Method = "MarkVipSalePark",
                                Args = new List<string>() { order.MemberInfo.CardID, order.OrderTradeNo, order.ParkingFee.ToString() },
                                MallID = mallID
                            };
                            calcVipParkFree = MallCardOutSideHelper.AnyMallCard(para);

                            //var calcVipParkFree = MallCardOutSideHelper.Any(mallID, "CalcVipParkFree", new List<string>() { cardID, parkingFee });

                            if (calcVipParkFree.Code == 1)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = calcVipParkFree.Message;
                            }
                        }
                        else
                        {
                            flag = true;
                        }
                        break;
                    #endregion
                    case 10070:
                        #region 龙盛国际商业广场
                        if (order.MemberInfo.CardID == "")
                        {
                            //测试第三方优惠
                            flag = true;
                        }
                        break;
                    #endregion
                    case 10132:
                    case 10131:
                    case 10233:
                        #region 上海恒隆广场
                        var data = new
                        {
                            PhoneCountryCode = "86",
                            MobileNumber = order.MemberInfo.Mobile,
                            ParkingCode = string.Concat(order.FeeID, DateTime.Now.ToString("HHmmss")),
                            BenefitCode = order.ThirdPrivilegeID//"B00013"
                        };
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "ParkingRedemption",
                            Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(data) },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            var contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["ReturnCode"] == 0 && (int)contentJO["BenifitRedempResult"]["RedempResultFlag"] == 0)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = (string)contentJO["ReturnMessage"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        break;
                    #endregion
                    default:
                        #region 标准版
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "MarkVipSalePark",
                            //一会儿再修改字段值来获取
                            Args = new List<string>() { order.MemberInfo.CardID, order.ThirdPrivilegeID, "" },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            JObject contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["m"] == 1)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = (string)contentJO["e"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        break;
                        #endregion
                }

            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return flag;
        }

        /// <summary>
        ///  获取第三方优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardID"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public ParkDeduThirdEntity GetThirdParkDeduTest(long mallID, MallCardCModel mallCard, ParkFeeOrder order, out string err, string anyPara = "")
        {//此处除了无感支付，其他情况时order=null
            err = string.Empty;
            ParkDeduThirdEntity dedu = new ParkDeduThirdEntity();

            try
            {
                ApiResult<string> calcVipParkFree = null;
                JObject contentJO = null;
                switch (mallID)
                {
                    case 212:
                        #region 阳光新业
                        var calcVipParkFreeAny = MallCardOutSideHelper.Any(mallID, "CalcVipParkFree", new List<string>() { mallCard.RefID });

                        if (calcVipParkFreeAny.m == 1)
                        {
                            dedu.DeduMinutes = double.Parse(calcVipParkFreeAny.d.Response.GetXmlElementText("VipTypeFree", true)) * 60 + double.Parse(calcVipParkFreeAny.d.Response.GetXmlElementText("SaleFree", true)) * 60;
                            dedu.DeduIds = calcVipParkFreeAny.d.Response.GetXmlString("serverbillids");
                            dedu.DeduInfo = calcVipParkFreeAny.d.Response.GetXmlElementText("Hello", true);//.SubStringByLength(40);
                            dedu.Message = calcVipParkFreeAny.d.Response.GetXmlElementText("msg", true);
                        }
                        else
                        {
                            err = calcVipParkFreeAny._e;
                        }

                        if (dedu.DeduInfo != null && dedu.DeduInfo.Length > 20)
                            dedu.DeduInfo = dedu.DeduInfo.Substring(0, 20);
                        break;
                    #endregion
                    case 10502:
                    case 10570:
                        #region 成都华润万象城,深圳华润万象天地
                        if (anyPara != "")
                        {
                            contentJO = JObject.Parse(anyPara);
                            string parkingFee = (string)contentJO["parkingFee"];

                            calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                            {
                                Method = "CalcVipParkFree",
                                //一会儿再修改字段值来获取
                                Args = new List<string>() { mallCard.RefID, parkingFee },
                                MallID = mallID
                            });

                            if (calcVipParkFree.Code == 1)
                            {
                                JObject JO = JObject.Parse(calcVipParkFree.Data);

                                dedu.DeduAmount = (double)JO["RETURN_DATA"]["BenefitAmt"] * 100;
                                dedu.DeduIds = (string)JO["RETURN_DATA"]["CampId"];
                                dedu.DeduInfo = (string)JO["RETURN_DATA"]["CampName"];
                                dedu.Message = (string)JO["RETURN_DATA"]["CampName"];
                                dedu.DeduMinutes = 0;
                            }
                            else
                            {
                                err = calcVipParkFree.Message;
                            }

                            if (dedu.DeduInfo != null && dedu.DeduInfo.Length > 20)
                                dedu.DeduInfo = dedu.DeduInfo.Substring(0, 20);
                        }
                        break;
                    #endregion
                    case 10070:
                        #region 龙盛国际商业广场
                        if (mallCard.RefID == "")
                        {
                            //测试第三方优惠
                            dedu.DeduIds = "testid";
                            dedu.DeduMinutes = 0;
                            dedu.DeduAmount = 100;
                            dedu.DeduInfo = "第三方优惠1元";
                        }
                        break;
                    #endregion
                    case 10132:
                    case 10131:
                    case 10233:
                        #region 上海恒隆广场
                        var data = new
                        {
                            PhoneCountryCode = "86",
                            //BenefitCode = "B00013"
                            MobileNumber = mallCard.Mobile,
                        };
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "GetBenefitList",//"GetBenefitItem",
                            //一会儿再修改字段值来获取
                            Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(data) },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["ReturnCode"] == 0)
                            {
                                JArray contentJA = (JArray)contentJO["BenefitList"];
                                if (contentJA?.Count > 0)
                                {
                                    foreach (var item in contentJA)
                                    {
                                        if ((int)item["RemainUseTimes"] == 0)
                                            break;
                                        dedu.DeduIds = (string)item["BenefitCode"];//DateTime.Now.ToString("yyyyMMddHHmmss");
                                        if ((int)item["ParkingFeeType"] == 1)
                                        {
                                            dedu.DeduMinutes = (double)item["FreeParkingHours"] * 60;
                                        }
                                        else
                                        {
                                            dedu.DeduAmount = (double)item["FreeParkingAmount"] * 100;
                                        }
                                        dedu.DeduInfo = (string)item["BenefitName"];
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                err = (string)contentJO["ReturnMessage"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        /*GetBenefitItem {"BenefitItem":{"BenefitCode":"B00013","BenefitName":"免费停车2小时","LimitedUseTimes":1,"BenefitType":100000006,"BenefitBeginDate":"2018-05-01","BenefitEndDate":"2118-12-31","FreeParkingHours":2,"FreeParkingAmount":30.0000,"ParkingFeeType":0,"RemainUseTimes":0},"ReturnCode":0,"ReturnMessage":null,"ReturnTime":"2018-06-28 11:03:53"}
                         ParkingRedemption {"RewardRedempResultList":null,"BenifitRedempResult":{"RedempCode":"BR180628000013","BenefitCode":"B00013","CreateTime":"2018-06-28 14:02:11","RedempResultFlag":0,"RedempResultMessage":null},"AvailablePoints":0,"RedeemedPoints":0,"ReturnCode":0,"ReturnMessage":"权益兑换成功","ReturnTime":"2018-06-28 14:02:39"}
                         VoidParkingRedemption {"AvailablePoints":2600480,"RedeemedPoints":76980,"RefundablePoints":0,"UnRefundablePoints":0,"UnRefundableReason":null,"ReturnCode":0,"ReturnMessage":"","ReturnTime":"2018-06-28 14:00:13"}
                         */
                        break;
                    #endregion
                    default:
                        #region 标准版第三方优惠
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "CalcVipParkFree",
                            //一会儿再修改字段值来获取
                            Args = new List<string>() { mallCard.RefID },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["m"] == 1)
                            {
                                dedu.DeduIds = (string)contentJO["d"]["DeduIds"];
                                dedu.DeduMinutes = (double)contentJO["d"]["DeduMinutes"];
                                dedu.DeduAmount = (double)contentJO["d"]["DeduAmount"];
                                dedu.DeduInfo = (string)contentJO["d"]["DeduInfo"];
                            }
                            else
                            {
                                err = (string)contentJO["e"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        break;
                        #endregion
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
            return dedu;
        }

        /// <summary>
        /// 核销第三方优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardID"></param>
        /// <param name="plateNo"></param>
        /// <param name="parkingMinutes"></param>
        /// <param name="timeBegin">入场时间</param>
        /// <param name="timeEnd">离场时间</param>
        /// <param name="bonus">扣减积分</param>
        /// <param name="vipTypeFree">卡类型可享受优惠小时数</param>
        /// <param name="saleFree">消费可享受优惠小时数</param>
        /// <param name="deduIds">该会员当日消费记录ID数组</param>
        /// <param name="payTypeCode"></param>
        /// <param name="payMoney"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool UseThirdParkDeduTest(long mallID, ParkFeeOrder order, out string err, string anyPara = "")
        {
            err = string.Empty;
            bool flag = false;

            try
            {
                ApiResult<string> calcVipParkFree = null;
                switch (mallID)
                {
                    case 212:
                        #region 阳光新业
                        var payments = string.Format("<BillPayment><PayTypeCode>{0}</PayTypeCode><PayMoney>{1}</PayMoney></BillPayment>", order.PayType.GetValue(), order.OrderPrice);
                        var calcVipParkFreeAny = MallCardOutSideHelper.Any(mallID, "MarkVipSalePark", new List<string>()
                    {
                            order.MemberInfo.CardID,
                            order.PlateNo,
                            order.ParkingMinutes.ToString(),
                            order.EntryTime,
                            order.PayTime.HasValue ?order.PayTime.Value.ToString("yyyy-MM-dd") :DateTime.Now.ToString("yyyy-MM-dd"),
                            order.Bonus.ToString(),
                            "0.0",
                            "0.0",
                            order.ThirdPrivilegeID,
                            payments
                    });
                        if (calcVipParkFreeAny.m == 1)
                            flag = true;
                        else
                            err = calcVipParkFreeAny._e;
                        break;
                    #endregion
                    case 10502:
                    case 10570:
                        #region 成都华润万象城,深圳华润万象天地
                        if (anyPara != "")
                        {
                            //JObject contentJO = JObject.Parse(anyPara);
                            //string serialNo = (string)contentJO["serialNo"];
                            //string parkingFee = (string)contentJO["parkingFee"];
                            AnyParam para = new AnyParam()
                            {
                                Method = "MarkVipSalePark",
                                Args = new List<string>() { order.MemberInfo.CardID, order.OrderTradeNo, order.ParkingFee.ToString() },
                                MallID = mallID
                            };
                            calcVipParkFree = MallCardOutSideHelper.AnyMallCard(para);

                            //var calcVipParkFree = MallCardOutSideHelper.Any(mallID, "CalcVipParkFree", new List<string>() { cardID, parkingFee });

                            if (calcVipParkFree.Code == 1)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = calcVipParkFree.Message;
                            }
                        }
                        else
                        {
                            flag = true;
                        }
                        break;
                    #endregion
                    case 10070:
                        #region 龙盛国际商业广场
                        if (order.MemberInfo.CardID == "")
                        {
                            //测试第三方优惠
                            flag = true;
                        }
                        break;
                    #endregion
                    case 10132:
                    case 10131:
                    case 10233:
                        #region 上海恒隆广场
                        var data = new
                        {
                            PhoneCountryCode = "86",
                            MobileNumber = order.MemberInfo.Mobile,
                            ParkingCode = string.Concat(order.FeeID, DateTime.Now.ToString("HHmmss")),
                            BenefitCode = order.ThirdPrivilegeID//"B00013"
                        };
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "ParkingRedemption",
                            Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(data) },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            var contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["ReturnCode"] == 0 && (int)contentJO["BenifitRedempResult"]["RedempResultFlag"] == 0)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = (string)contentJO["ReturnMessage"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        break;
                    #endregion
                    default:
                        #region 标准版
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "MarkVipSalePark",
                            //一会儿再修改字段值来获取
                            Args = new List<string>() { order.MemberInfo.CardID, order.ThirdPrivilegeID, "" },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            JObject contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["m"] == 1)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = (string)contentJO["e"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        break;
                        #endregion
                }

            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return flag;
        }

        /// <summary>
        /// 取消核销第三方优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="order"></param>
        /// <param name="err"></param>
        /// <param name="anyPara"></param>
        /// <returns></returns>
        public bool CancelThirdParkDedu(long mallID, ParkFeeOrder order, out string err, string anyPara = "")
        {
            err = string.Empty;
            bool flag = false;

            try
            {
                ApiResult<string> calcVipParkFree = null;
                switch (mallID)
                {
                    case 10132:
                    case 10131:
                    case 10233:
                        #region 上海恒隆广场
                        var data = new
                        {
                            PhoneCountryCode = "86",
                            MobileNumber = order.MemberInfo.Mobile,
                            ParkingCode = string.Concat(order.FeeID, DateTime.Now.ToString("HHmmss")),
                            BenefitCode = "B00013"
                        };
                        calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                        {
                            Method = "VoidParkingRedemption",
                            Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(data) },
                            MallID = mallID
                        });
                        if (calcVipParkFree.Code == 1)
                        {
                            var contentJO = JObject.Parse(calcVipParkFree.Data);
                            if ((int)contentJO["ReturnCode"] == 0 && (int)contentJO["BenifitRedempResult"]["RedempResultFlag"] == 0)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = (string)contentJO["ReturnMessage"];
                            }
                        }
                        else
                        {
                            err = calcVipParkFree.Message;
                        }
                        break;
                    #endregion
                    default:
                        #region 标准版

                        break;
                        #endregion
                }

            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return flag;
        }
    }

    /// <summary>
    /// 三方车场优惠实体
    /// </summary>
    public class ParkDeduThirdEntity
    {
        /// <summary>
        /// 优惠ID
        /// </summary>
        public string DeduIds { get; set; }

        /// <summary>
        /// 支付数组
        /// </summary>
        public string Payments { get; set; }

        /// <summary>
        /// 优惠金额 （分）
        /// </summary>
        public double DeduAmount { get; set; }

        /// <summary>
        /// 优惠时长（分钟）
        /// </summary>
        public double DeduMinutes { get; set; }

        /// <summary>
        /// 优惠信息 限长20个汉字
        /// </summary>
        public string DeduInfo { get; set; }

        /// <summary>
        /// 提示信息
        /// </summary>
        public string Message { get; set; }
    }
}
