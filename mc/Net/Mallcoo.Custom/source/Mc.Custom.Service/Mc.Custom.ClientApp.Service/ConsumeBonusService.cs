using Mc.Consume.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.CSIFS;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.Entity;
using MongoDB.Repository;
using Mc.Custom.Entity.ChangShaIFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.FXDC;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 
    /// </summary>
    public class ConsumeBonusService
    {
        #region 复星集团
        /// <summary>
        /// 复星集团
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus_FXGroup(SubMQConsumeBonus request)
        {
            try
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "FxGroup_DataSync_Config" });
                if (config == null || config.Data == null)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "FxGroup_DataSync_Config：参数未配置" };
                }
                var syncParam = config.Data.ConfigValue.ToJsonObject<FxDataSyncParam>();
                if (syncParam == null)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "FxGroup_DataSync_Config：参数未配置" };
                }
                if (!syncParam.IsEnable)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "数据同步未启用" };
                }
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var userInfo = await CommonService.GetInstance.GetUserinfo(new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UserID
                });
                if (userInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }
                var json = new
                {
                    customNo = mallCard.Data.CardNo,
                    industryCode = syncParam.IndustryCode,
                    shopName = request.ShopName,
                    transTime = request.TradeTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    orderNo = request.TradeID,
                    amount = request.Amount,
                    amountReal = request.Amount,
                    remark = request.Desc,
                    items = new List<object>()
                    {
                        new {
                            skuName=request.ShopName,
                            amountReal=request.Amount
                        }
                    }
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "Fx_ExternalTran_Register",
                    Args = new List<string>() { json }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }
        #endregion

        #region 卓越集团
        /// <summary>
        /// 卓越集团
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus_ZhuoYueGroup(SubMQConsumeBonus request)
        {
            try
            {
                var jsonData = new
                {
                    shopId = request.ShopID.Value,
                    shopName = request.ShopName,
                    userId = request.UserID,
                    cardNo = request.CardNo,
                    mobile = request.Mobile,
                    bonusTime = "",
                    refid = request.TradeID,
                    bonusAction = request.BonusAction,
                    amount = request.Amount,
                    tradeTime = request.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    bonus = request.Bonus,
                    desc = request.Desc,
                    mallId = request.MallID,
                    tradeNo = request.TradeNo,
                    tradeSerialNo = request.TradeSerialNo,
                    deviceId = request.DeviceID,
                    scoreType = request.ConsBonusOrigin
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "ConsumePoint",
                    Args = new List<string>() { jsonData }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion
        private static ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();

        #region 外滩壹号汇
        /// <summary>
        /// 外滩壹号汇
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus_OneExchange(SubMQConsumeBonus request)
        {
            try
            {
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCardInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCardInfo.Code,
                        Message = mallCardInfo.Message
                    };
                }
                var ThirdPartyCode = await thirdPartyShopCodeRepo.GetShopIDByshopId(request.MallID, request.ShopID);
                var memberConsumePointsSynch = new
                {
                    amount = request.Amount + "",
                    billno = request.TradeSerialNo,
                    discount = "0",
                    occur_time = request.TradeTime?.ToString("yyyy-MM-dd HH:mm:ss"),
                    pay_amount = request.Amount + "",
                    points_amount = "0",
                    reality_amount = request.Amount + "",
                    shop_code = ThirdPartyCode,
                    trans_type = request.BonusActionStr(),
                    pid = "1015",
                    vip_name = request.UserName,
                    member_points = request.Bonus + "",
                    pos_billno = request.TradeNo,
                    refund_member_points = "",
                    pos_cashier = "",
                    vip_phone = request.Mobile,
                    vip_uid = request.CardNo,
                    grade_code = ((int)mallCardInfo.Data.CardLevel) + ""
                };
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "ConsumeBonusDataSync",
                    Args = new List<string>() { memberConsumePointsSynch.ToJson() }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion

        #region 恒泰集团

        /// <summary>
        /// 恒泰集团消费数据同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus_HengTaiGroup(SubMQConsumeBonus request)
        {
            try
            {
                MQNoResultResponse response = new MQNoResultResponse();
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                string refid = mallCard.Data.CardNo;
                var result = await MallCardHelper.MallCardOutSideHelper.QRCodeBonusAsync(new MVip.Contract.Param.QrCodeBonusParam()
                {
                    MallID = request.MallID,
                    Query = refid,
                    QueryType = MVip.Code.Enum.QueryType.CardNo,
                    QueryMode = new MVip.Contract.Param.QueryMode()
                    {
                        CardNo = refid,
                        Mobile = mallCard.Data.Mobile
                    },
                    Amount = request.Amount,
                    ShopCode = request.ShopCode,
                    SerialNo = SerialNo(request.UserID, request.TradeTime.Value.ToTimestamp()),
                    TranslateTime = request.TradeTime.Value
                });
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        private static string SerialNo(long userId, string timeStamp)
        {
            string serialNo = $"{timeStamp}{userId}";
            if (serialNo.Length <= 20)
            {
                return serialNo;
            }
            else
            {
                return serialNo.Substring(0, 20);
            }
        }

        #endregion

        #region 长沙IFS

        private static IFSShopBonusRuleRepository DBIFSShopBonusRule => MongoDB.Repository.RepositoryContainer.Resolve<IFSShopBonusRuleRepository>();
        private static IFSUserGiveBonusRecordRepository DBIFSUserGiveBonusRecord => MongoDB.Repository.RepositoryContainer.Resolve<IFSUserGiveBonusRecordRepository>();
        private static IFSShopConsumeRecordRepository DBIFSShopConsumeRecord => MongoDB.Repository.RepositoryContainer.Resolve<IFSShopConsumeRecordRepository>();
        /// <summary>
        /// 长沙IFS
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus_CSIFS(SubMQConsumeBonus request)
        {
            try
            {
                MQNoResultResponse response = new MQNoResultResponse();
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                if (!request.ShopID.HasValue)
                {
                    response.Code = 0;
                    response.Message = "未录入消费商户";
                    return response;
                }
                if (!request.TradeTime.HasValue)
                {
                    response.Code = 0;
                    response.Message = "未录入消费时间";
                    return response;
                }
                var bonusRule = await DBIFSShopBonusRule.GetShopBonusRule(request.MallID, request.ShopID.Value);
                if (bonusRule == null)
                {
                    response.Code = 1;
                    response.Message = request.ShopID + "该商户无积分规则配置";
                    return response;
                }
                if ((request.TradeTime.Value > bonusRule.EndTime || request.TradeTime.Value < bonusRule.StartTime) || (DateTime.Now > bonusRule.EndTime || DateTime.Now < bonusRule.StartTime))
                {
                    response.Code = 1;
                    response.Message = "不在活动时间范围";
                    return response;
                }

                var shopIds = bonusRule.Shops.Select(s => s.ShopID).ToList();
                var giveBonusRecords = await DBIFSUserGiveBonusRecord.GetIFSUserGiveBonusRecords(request.MallID, request.UserID, request.TradeTime, bonusRule.ID);
                var consumeRecords = await DBIFSShopConsumeRecord.GetShopConsumes(request.MallID, request.UserID, shopIds, request.TradeTime);
                await DBIFSShopConsumeRecord.InsertShopConsume(new IFSShopConsumeRecord()
                {
                    MallID = request.MallID,
                    MallName = request.MallName,
                    Amount = request.Amount,
                    BasicConsumeBonus = request.BasicConsumeBonus,
                    Mobile = request.Mobile,
                    ShopCode = request.ShopCode,
                    ShopID = request.ShopID.Value,
                    ShopName = request.ShopName,
                    UserID = request.UserID,
                    TradeDateTime = request.TradeTime,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    IsDel = false,
                    RuleID = bonusRule.ID
                });//保存消费记录
                decimal giveBonus = 0, givedBonus = 0, bonus = 0;
                IFSUserGiveBonusRecord bonusRecord = new IFSUserGiveBonusRecord()
                {
                    MallID = request.MallID,
                    MallName = request.MallName,
                    UserID = request.UserID,
                    CardNo = request.CardNo,
                    Mobile = request.Mobile,
                    Amount = request.Amount,
                    Bonus = request.Bonus,
                    ShopID = request.ShopID ?? 0,
                    ShopCode = request.ShopCode,
                    ShopName = request.ShopName,
                    TradeTime = request.TradeTime,
                    IsDel = false,
                    RuleID = bonusRule.ID,
                    RuleTitle = bonusRule.RuleTitle
                };
                double sumAmount = request.Amount;
                if (consumeRecords != null && consumeRecords.Any())
                {
                    sumAmount += consumeRecords.Sum(s => s.Amount);//累计金额
                    bonus = (decimal)consumeRecords.Sum(s => s.BasicConsumeBonus);//累计需赠送积分
                }
                if (giveBonusRecords != null && giveBonusRecords.Any())
                {
                    givedBonus = giveBonusRecords.Sum(s => s.GiveBonus);//累计已赠送积分
                }
                if ((decimal)sumAmount < bonusRule.AmountThreshold)//累计金额未满足
                {
                    bonusRecord.GiveBonus = giveBonus;
                    bonusRecord.GiveTimeOfDay = DateTime.Now;
                    bonusRecord.Result = false;
                    bonusRecord.ErrMsg = "累计消费金额未达到门槛金额";
                    await DBIFSUserGiveBonusRecord.CreateIFSUserGiveBonusRecord(bonusRecord);
                    response.Message = "累计消费金额未达到门槛金额";
                    return response;
                }
                var magnification = bonusRule.BonusMagnification - 1;// 倍率-用户中心已增加积分
                if ((decimal)sumAmount >= bonusRule.AmountThreshold && (decimal)sumAmount < bonusRule.AmountUpperLimit)// 大于门槛金额小于上限金额
                {
                    bonus += (decimal)request.BasicConsumeBonus;
                    giveBonus = bonus * magnification;
                }
                if ((decimal)sumAmount >= bonusRule.AmountUpperLimit)
                {
                    giveBonus = bonusRule.BonusUpperLimit;
                }
                giveBonus -= givedBonus;

                if (givedBonus >= bonusRule.BonusUpperLimit)//累计赠送积分达到上限当日不在赠送
                {
                    bonusRecord.Result = false;
                    bonusRecord.ErrMsg = "当日累计赠送积分已达上限";
                    //bonusRecord.GiveBonus = giveBonus;
                    bonusRecord.GiveTimeOfDay = DateTime.Now;
                    await DBIFSUserGiveBonusRecord.CreateIFSUserGiveBonusRecord(bonusRecord);
                    response.Message = "当日累计赠送积分已达上限";
                    return response;
                }
                else
                {
                    if (giveBonus >= bonusRule.BonusUpperLimit)
                    {
                        giveBonus = bonusRule.BonusUpperLimit;
                    }
                    var timeSpan = request.TradeTime.Value.ToTimestampMs();
                    var bonusPost = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UserID,
                        //业务唯一单号
                        RefID = $"{request.UserID}{request.ShopID}{request.Amount}{timeSpan}",
                        BonusTime = DateTime.Now,
                        BonusAction = ClientUser.Enum.BonusAction.Activity,
                        Bonus = giveBonus.ToDouble(),
                        Reason = "商户活动赠送积分"
                    });
                    bonusRecord.Result = bonusPost.Code == 1;
                    bonusRecord.ErrMsg = bonusPost.Message;
                    bonusRecord.GiveBonus = giveBonus;
                    bonusRecord.GiveTimeOfDay = DateTime.Now;
                    await DBIFSUserGiveBonusRecord.CreateIFSUserGiveBonusRecord(bonusRecord);
                    return response;
                }
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        #endregion

        #region 绿地集团

        private static MLong_CustomRepostory<MallRelationShip> mallRelationShipRepository
                 => RepositoryContainer.Resolve<MLong_CustomRepostory<MallRelationShip>>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus_LDGroup(SubMQConsumeBonus request)
        {
            try
            {
                MQNoResultResponse response = new MQNoResultResponse();
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var mallMapping = await mallRelationShipRepository.GetAsync(e => !e.IsDel && e.MallID == request.MallID);
                if (mallMapping == null)
                {
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = "商场映射不存在"
                    };
                }

                if (request.ShopID.HasValue)
                {
                    var shop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                    {
                        MallID = request.MallID,
                        ShopID = request.ShopID.Value
                    });
                    if (shop.Code == 1)
                    {
                        request.ShopCode = shop.Data.MainID;
                    }
                }


                var syncBonus = new
                {
                    Consumptionid = request.TradeID ?? request.TradeNo,
                    Memberid = mallCard.Data.RefID,
                    Merchantname = request.ShopName,
                    Merchantid = request.ShopCode,
                    Marketid = mallMapping.CrmMallID,
                    Consumptiontime = request.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    Consumptionotal = request.Amount
                };
                var sync_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = mallCard.Data.MallID,
                    Method = "LDSyncMemberConsume",
                    Args = new List<string> { DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), syncBonus.SerializeObject() }
                });
                if (sync_res.Code == -1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = -1,
                        Message = "接口超时"
                    };
                }
                var ret_status = sync_res.Data.Response.GetXmlInnerText().ToLower().GetJsonString("status");
                return new MQNoResultResponse() { Code = ret_status == "1" ? 1 : 0, Message = sync_res.Data.Response.GetXmlInnerText().ToLower().GetJsonString("message") };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        #endregion

    }
}
