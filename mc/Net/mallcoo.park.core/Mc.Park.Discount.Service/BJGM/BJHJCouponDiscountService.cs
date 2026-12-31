using MongoDB.Bson;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using NPOI.OpenXmlFormats.Spreadsheet;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 北京国贸 券
    /// 使用到车场接口配置内的测试配置内容
    /// </summary>
    [ParameterCheck(true)]
    public class BJHJCouponDiscountService : BJHJServiceBase, IDiscountService
    {
        public BJHJCouponDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public int typeValue = 1;
        
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;
            StringBuilder ListTips = new StringBuilder();
            result.Data.IsShow = false;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                bool hasUppser = false;
                int uppderAmount = 0;
                // 获取上限配置信息
                var model = await GetModel(request.MallID, request.ParkID);
                if (model != null && model.GuoMaoUpperSetO != null && model.GuoMaoUpperSetO.CouponUpper > 0)
                {
                    hasUppser = true;
                    uppderAmount = model.GuoMaoUpperSetO.CouponUpper;
                    // 查当日已使用的记录
                    var list = await GetRecordList(request.MallID, request.ParkID, request.UID, typeValue);
                    if (list?.Count > 0)
                    {
                        uppderAmount = Math.Max(0, (uppderAmount - list.Sum(x => x.Amount)));
                    }
                }
                string crmmethodname = "GM_GetTicketList";
                var config = await interfaceConfigRepo.GetConfig(request.MallID, pid: request.ParkID);
                var mallIDMC = KcMallID;
                var MCConfig = ConfigUtil.EnvironmentType == 2 ? config.PreConfig : config.ProConfig;
                if (!string.IsNullOrWhiteSpace(MCConfig.MerchantId))
                {
                    mallIDMC = MCConfig.MerchantId;
                }
                var jsondata = new
                {
                    Mobile = request.Mobile,
                    TicketState = 1,
                    TicketType = 6,
                    PageIndex = 1,
                    PageSize = 200
                }.ToJson();
                var resData = CreatePublicData(jsondata, crmmethodname, MCConfig.ParkFeeEncryptKey, MCConfig.Token);
                var response = await HttpRequestUtil.SendRequest(request.MallID, "GetCouponList", resData, 2, ConfigUtil.EnvironmentType == 2, pid: request.ParkID, config: config);

                if (response.Code == 1)
                {
                    var contentJO = JObject.Parse(response.Data.Response);

                    var contentJOHeader = contentJO["Header"];
                    if ((string)contentJOHeader["errcode"] == "0")
                    {
                        var contentJOData = contentJO["Data"];
                        JArray contentJA = (JArray)contentJOData["TicketList"];
                        int isUpperLimit = 0;
                       
                        if (contentJA?.Count > 0)
                        {
                            foreach (var item in contentJA)
                            {
                                if ((string)item["TicketState"] != "1" || (string)item["TicketType"] != "6") //有效
                                    continue;

                                if (hasUppser && (int)item["Amount"] * 100 > uppderAmount)
                                {
                                    isUpperLimit++;
                                    continue;
                                }

                                RightsModel m = new RightsModel();
                                m.OrderRecord = request.OrderRecord;
                                m.RightsID = (string)item["SerialId"]; //兑换码,核销使用
                                m.RightsType = 0;
                                m.Amount = (int)item["Amount"] * 100;//免费停车金额 元
                                m.Minutes = 0;
                                m.RightsName = (string)item["Desci"];//权益名称
                                result.Data.RightsList.Add(m);
                            }
                            if (!(result.Data.RightsList?.Count > 0))
                            {
                                // 达到上限
                                if (isUpperLimit == contentJA?.Count)
                                {
                                    ListTips.Append("已达今日使用上限");
                                }
                                else
                                {
                                    result.Code = CodeEnum.Fail.GetValue();
                                    result.Message = "未查询到相关有效信息【MK】";
                                    return result;
                                }
                            }
                        }
                        else
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "未查询到相关信息【MK】";
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJOHeader["errmsg"];
                    }
                }
                else if (response.Code == Code.CodeEnum.ThirdPartyEx.GetValue())
                {
                    //"ErrorCode":1103,"Message":"线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员"
                    result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                    result.Message = "远程调用超时";
                    return result;
                }
                else
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = CodeEnum.Error.GetDesc();
                    return result;
                }
            }
            catch (Exception e)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
                return result;
            }

            result.Data.IsShow = true;//展示
            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : (ListTips.Length > 0 ? ListTips.ToString() : "无停车券可用");

            return result;
        }

        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    try
                    {
                        // 获取上限配置信息
                        var model = await GetModel(request.MallID, request.ParkID);
                        if (model != null && model.GuoMaoUpperSetO != null && model.GuoMaoUpperSetO.CouponUpper > 0)
                        {
                            var uppderAmount = model.GuoMaoUpperSetO.CouponUpper;
                            // 查当日已使用的记录
                            var list = await GetRecordList(request.MallID, request.ParkID, request.UID, typeValue);
                            if (list?.Count > 0)
                            {
                                uppderAmount = Math.Max(0, (uppderAmount - list.Sum(x => x.Amount)));
                            }
                            if (uppderAmount == 0)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = $"已超单日上限{model.GuoMaoUpperSetO.CouponUpper / 100.0}元";
                                return result;
                            }
                        }

                        string ParkArea = string.Empty;
                        string ParkStartDateTime = string.Empty;
                        int? TotalTime = null;
                        double? TotalAmount = null;

                        if (!string.IsNullOrWhiteSpace(order.FeeAttachID))
                        {
                            try
                            {
                                JObject contentJO = JObject.Parse(order.FeeAttachID);
                                if (contentJO != null)
                                {
                                    ParkArea = (string)contentJO["ParkArea"];
                                    ParkStartDateTime = (string)contentJO["ParkStartDateTime"];
                                    TotalTime = (int)contentJO["TotalTime"];
                                    TotalAmount = Math.Round((double)contentJO["TotalAmount"], 2);
                                }
                            }
                            catch { }
                        }

                        List<string> resData = new List<string>();
                        string crmmethodname = "GM_PayParkingFee";
                        var config = await interfaceConfigRepo.GetConfig(request.MallID, pid: request.ParkID);
                        var mallIDMC = KcMallID;
                        var MCConfig = ConfigUtil.EnvironmentType == 2 ? config.PreConfig : config.ProConfig;
                        if (!string.IsNullOrWhiteSpace(MCConfig.MerchantId))
                        {
                            mallIDMC = MCConfig.MerchantId;
                        }
                        if (TotalAmount.HasValue && TotalTime.HasValue)
                        {
                            var jsondata = new
                            {
                                PayParkingFeeData = new
                                {
                                    Mobile = order.MemberInfo.Mobile ?? order.MemberInfo.UserMobile,
                                    MallId = mallIDMC,
                                    TxDateTime = DateTime.Now.ToString("yyyyMMddHHmmss"),
                                    BonusWorth_Amount = 0,
                                    Ticket_Amount = amount.ConvertUnit('/'),
                                    Ticket_SerialIdList = rightID.Split(',').ToList(),
                                    CardNumber = order.PlateNo ?? order.Barcode,
                                    ParkArea = ParkArea,
                                    ParkStartDateTime = ParkStartDateTime,
                                    TotalAmount = TotalAmount.Value.ToString("0.##"),
                                    TotalTime = TotalTime.Value
                                }
                            }.ToJson();
                            resData = CreatePublicData(jsondata, crmmethodname, MCConfig.ParkFeeEncryptKey, MCConfig.Token);
                        }
                        else
                        {
                            var jsondata = new
                            {
                                PayParkingFeeData = new
                                {
                                    Mobile = order.MemberInfo.Mobile ?? order.MemberInfo.UserMobile,
                                    MallId = mallIDMC,
                                    TxDateTime = DateTime.Now.ToString("yyyyMMddHHmmss"),
                                    BonusWorth_Amount = 0,
                                    Ticket_Amount = amount.ConvertUnit('/'),
                                    Ticket_SerialIdList = rightID.Split(',').ToList(),
                                    CardNumber = order.PlateNo ?? order.Barcode,
                                }
                            }.ToJson();
                            resData = CreatePublicData(jsondata, crmmethodname);
                        }
                        

                        var response = await HttpRequestUtil.SendRequest(request.MallID, "UseCoupons", resData, 2, ConfigUtil.EnvironmentType == 2, pid: request.ParkID, config: config);

                        if (response.Code == 1)
                        {
                            var contentJO = JObject.Parse(response.Data.Response);

                            var contentJOHeader = contentJO["Header"];
                            if ((string)contentJOHeader["errcode"] == "0" && (bool)contentJO["Data"])
                            {
                                // 成功， 记录一条使用日志，供当日限制使用
                                await InsertDiscountUseInfo(order, rightID, typeValue, request.OrderRecord, amount);
                            }
                            else
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = (string)contentJOHeader["errmsg"];
                            }
                        }
                        else if (response.Code == Code.CodeEnum.ThirdPartyEx.GetValue())
                        {
                            //"ErrorCode":1103,"Message":"线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员"
                            result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                            result.Message = "远程调用超时";
                            return result;
                        }
                        else
                        {
                            result.Code = CodeEnum.Error.GetValue();
                            result.Message = CodeEnum.Error.GetDesc();
                        }
                    }
                    catch (Exception e)
                    {
                        result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                        result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
                        return result;
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID))
                {
                    try
                    {
                        string crmmethodname = "GM_PayParkingFeeReturn";
                        var config = await interfaceConfigRepo.GetConfig(request.MallID, pid: request.ParkID);
                        var mallIDMC = KcMallID;
                        var MCConfig = ConfigUtil.EnvironmentType == 2 ? config.PreConfig : config.ProConfig;
                        if (!string.IsNullOrWhiteSpace(MCConfig.MerchantId))
                        {
                            mallIDMC = MCConfig.MerchantId;
                        }
                        var jsondata = new
                        {
                            Mobile = order.MemberInfo.Mobile ?? order.MemberInfo.UserMobile,
                            MallId = mallIDMC,
                            Bonus = 0,
                            Ticket_SerialIdList = rightModel.RightsID.Split(',').ToList()
                        }.ToJson();
                        var resData = CreatePublicData(jsondata, crmmethodname, MCConfig.ParkFeeEncryptKey, MCConfig.Token);
                        var response = await HttpRequestUtil.SendRequest(request.MallID, "ReturnCoupons", resData, 2, ConfigUtil.EnvironmentType == 2, pid: request.ParkID, config: config);

                        if (response.Code == 1)
                        {
                            var contentJO = JObject.Parse(response.Data.Response);

                            var contentJOHeader = contentJO["Header"];
                            if ((string)contentJOHeader["errcode"] == "0" && (bool)contentJO["Data"])
                            {
                                // 成功
                                await DeleteDiscountUseInfo(order, typeValue);
                            }
                            else
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = (string)contentJOHeader["errmsg"];
                            }
                        }
                        else if (response.Code == Code.CodeEnum.ThirdPartyEx.GetValue())
                        {
                            //"ErrorCode":1103,"Message":"线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员"
                            result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                            result.Message = "远程调用超时";
                            return result;
                        }
                        else
                        {
                            result.Code = CodeEnum.Error.GetValue();
                            result.Message = CodeEnum.Error.GetDesc();
                        }
                    }
                    catch (Exception e)
                    {
                        result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                        result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
                        return result;
                    }
                }

            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {

            }
            return result;
        }


    }
}
