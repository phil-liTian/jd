using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service;
using Mc.Park.ThirdParty.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 北京国贸 积分
    /// 参数，使用到车场接口配置内的测试配置内容
    /// MerchantId:  MallID
    /// ParkFeeEncryptKey: 密钥
    /// Token: UserName
    /// </summary>
    [ParameterCheck(true)]
    public class BJHJBonusDiscountService : BJHJServiceBase, IDiscountService
    {
        public BJHJBonusDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public int typeValue = 2;

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 1;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            bool uppLimit = false;
            try
            {
                bool hasUppser = false;
                int uppderAmount = 0;
                // 获取上限配置信息
                var model = await GetModel(request.MallID, request.ParkID);
                if (model != null && model.GuoMaoUpperSetO != null && model.GuoMaoUpperSetO.BonusUpper > 0)
                {
                    hasUppser = true;
                    uppderAmount = model.GuoMaoUpperSetO.BonusUpper;
                    // 查当日已使用的记录
                    var list = await GetRecordList(request.MallID, request.ParkID, request.UID, typeValue);
                    if (list?.Count > 0)
                    {
                        uppderAmount = Math.Max(0, (uppderAmount - list.Sum(x => x.Amount)));
                    }
                }
                var useHasBonus = 0;
                string crmmethodname = "GM_GetVipInfo";
                var config = await interfaceConfigRepo.GetConfig(request.MallID, pid: request.ParkID);
                var mallIDMC = KcMallID;
                var MCConfig = ConfigUtil.EnvironmentType == 2 ? config.PreConfig : config.ProConfig;
                if (!string.IsNullOrWhiteSpace(MCConfig.MerchantId))
                {
                    mallIDMC = MCConfig.MerchantId;
                }
                var jsondata = new
                {
                    MallId = mallIDMC,
                    Mobile = request.Mobile
                }.ToJson();
                var resData = CreatePublicData(jsondata, crmmethodname, MCConfig.ParkFeeEncryptKey, MCConfig.Token);
                var response = await HttpRequestUtil.SendRequest(request.MallID, "GetBonus", resData, 2, ConfigUtil.EnvironmentType == 2, pid: request.ParkID, config: config);

                if (response.Code == 1)
                {
                    var contentJO = JObject.Parse(response.Data.Response);

                    var contentJOHeader = contentJO["Header"];
                    if ((string)contentJOHeader["errcode"] == "0")
                    {
                        // 成功
                        var contentJOData = contentJO["Data"];
                        int bonusSale = (int)contentJOData["SaleBonus"];
                        if (bonusSale > 0)
                        {
                            useHasBonus = bonusSale;
                        }
                        // 现在是100积分抵扣1元，每次最低抵扣10元，等于1小时停车费，每次1小时1小时的加
                        // 10块钱一小时的车费, 1000积分
                        var unit = 10.0;
                        var bonusUnit = 1000;
                        var maxBonus = Math.Ceiling(request.NeedPayAmount.ConvertUnit('/') / unit * bonusUnit);
                        var resBonus = Math.Min(maxBonus, useHasBonus);
                        // 向上取整，进行积分修正
                        var upperBonus = resBonus == useHasBonus ? Math.Floor(resBonus / bonusUnit) * bonusUnit : Math.Ceiling(resBonus / bonusUnit) * bonusUnit;
                        for (int i = 1; i * bonusUnit <= upperBonus; i++)
                        {
                            var bonusKey = (i * 1000).ToString("0.##");
                            RightsModel m = new RightsModel();
                            m.OrderRecord = request.OrderRecord;
                            m.RightsID = bonusKey;
                            m.Amount = (int)(i * unit).ConvertUnit('*');
                            m.Minutes = 0;
                            m.RightsType = 0;
                            if (m.RightsType == 0)
                            {
                                m.RightsName = string.Format("{0}积分抵扣{1}元", bonusKey, (m.Amount / (double)100.0).ToString("0.##"));
                            }
                            else if (m.RightsType == 1)
                            {
                                m.RightsName = string.Format("{0}积分抵扣{1}", bonusKey, Revert(m.Minutes));
                            }

                            if (hasUppser && m.Amount > uppderAmount)
                            {
                                uppLimit = true;
                                continue;
                            }

                            result.Data.RightsList.Insert(0, m);
                        }
                        if (result.Data.RightsList.Count > 0)
                        {
                            result.Data.ListTips = $"请选择，{result.Data.RightsList[0].RightsID}积分可用";
                        }
                    }
                    else
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJOHeader["errmsg"];
                        return result;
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
                    result.Code = response.Code;
                    result.Message = $"核销失败_{response.Message}";
                    return result;
                }
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            if (result.Data.RightsList.Count > 0)
            {
                result.Data.Status = true;
            }
            else
            {
                result.Data.Status = false;
                result.Data.ListTips = uppLimit ? "积分抵扣已达上限" : "您的积分不足";
            }
            result.Data.IsShow = true;
            //支持0元限制
            result.Data.IsZeroLimit = false;
            // 不要智选
            result.Data.IsIntellegent = false;
            // 积分已排序，所以这里设置1，选择第一个
            result.Data.IntellegentType = 2;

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
                    // 获取上限配置信息
                    var model = await GetModel(request.MallID, request.ParkID);
                    if (model != null && model.GuoMaoUpperSetO != null && model.GuoMaoUpperSetO.BonusUpper > 0)
                    {
                        var uppderAmount = model.GuoMaoUpperSetO.BonusUpper;
                        // 查当日已使用的记录
                        var list = await GetRecordList(request.MallID, request.ParkID, request.UID, typeValue);
                        if (list?.Count > 0)
                        {
                            uppderAmount = Math.Max(0, (uppderAmount - list.Sum(x => x.Amount)));
                        }
                        if (uppderAmount == 0)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = $"已超单日上限{model.GuoMaoUpperSetO.BonusUpper / 100.0}元";
                            return result;
                        }
                    }

                    // 检查积分规则
                    // 现在是100积分抵扣1元，每次最低抵扣10元，等于1小时停车费，每次1小时1小时的加
                    // 10块钱一小时的车费, 1000积分
                    var unit = 10.0;
                    var bonusUnit = 1000;
                    if (double.Parse(rightID) != amount.ConvertUnit('/') / unit * bonusUnit)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = $"订单优惠项{rightID}，{amount}";
                        return result;
                    }
                    try
                    {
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
                                    BonusWorth_Amount = amount.ConvertUnit('/'),
                                    Ticket_Amount = 0,
                                    Ticket_SerialIdList = new List<string>(),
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
                                    BonusWorth_Amount = amount.ConvertUnit('/'),
                                    Ticket_Amount = 0,
                                    Ticket_SerialIdList = new List<string>(),
                                    CardNumber = order.PlateNo ?? order.Barcode,
                                }
                            }.ToJson();
                            resData = CreatePublicData(jsondata, crmmethodname);
                        }
                        
                        var response = await HttpRequestUtil.SendRequest(request.MallID, "UseBonus", resData, 2, ConfigUtil.EnvironmentType == 2, pid: request.ParkID, config: config);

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
                            Bonus = rightModel.RightsID,
                            Ticket_SerialIdList = new List<string>(),
                            CRC = order.OrderTradeNo + "_b"
                        }.ToJson();
                        var resData = CreatePublicData(jsondata, crmmethodname, MCConfig.ParkFeeEncryptKey, MCConfig.Token);
                        var response = await HttpRequestUtil.SendRequest(request.MallID, "ReturnBonus", resData, 2, ConfigUtil.EnvironmentType == 2, pid: request.ParkID, config: config);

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
