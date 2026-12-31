using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Entity;
using Mc.Mall.Code;
using MongoDB.Repository;
using Mc.Mall.Enum;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.MQ;
using Mc.CRM.Service.ContractModel;
using Newtonsoft.Json;
using Mc.ClientUser.Business.Model;
using Mc.ClientUser.Business.MQPublish;
using Mc.CRM3OpenApi.Impl.CRM3;
using OpenApiModel = Mc.CRM3OpenApi.Model.CRM3;
using Mc.CRM3OpenApi.Common;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// CRM3.0消费积分策略
    /// </summary>
    public class CRM3_CosumeTac : BonusTacticSuper
    {
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get { return RepositoryContainer.Resolve<BonusHistoryUserRepo>(); }
        }

        private static MallCardRepo mallCardRepo
        {
            get { return RepositoryContainer.Resolve<MallCardRepo>(); }
        }

        private static ShopRepo shopRepo
        {
            get { return RepositoryContainer.Resolve<ShopRepo>(); }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static string ims_Service = System.Configuration.ConfigurationManager.AppSettings["ims_Service"];


        public override async Task<List<string>> GetExternalTags(long mallID, long shopID, long userID, MallCard mallcard, double? cost, DateTime? bonusTime, string shopCode, string other, int channelID, string refid, int businessSourceID, string BusinessSourceData)
        {
            #region 外部积分规则

            var planIds = new List<long>();
            var tempIds = new List<string>();
            var externalTags = new List<string>();


            var _BonusOtherConditionRequest = new OpenApiModel.DTO.GetConsumeActivityBonusOtherConditionRequest
            {
                shopId = shopID,
                projectId = mallID,
                userRefId = mallcard.RefID,
                amount = cost.Value,
                tradeTime = bonusTime.Value,
                shopCode = shopCode,
            };
            var resBonusOtherCondition = new OpenApiModel.CRM3OpenApiBaseResponse<List<OpenApiModel.DTO.GetConsumeActivityBonusOtherConditionResponse>>();
            try
            {
                resBonusOtherCondition = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GetConsumeActivityBonusOtherConditionResponse>>(_BonusOtherConditionRequest, CRM3OpenApiUrlConfig.CRM3_GetConsumeActivityBonusOtherCondition);
            }
            catch (Exception ex)
            {
                return externalTags;
            }

            if (resBonusOtherCondition.Code == 1)
            {
                var plans = resBonusOtherCondition.Data.Where(x => x.externalSystemType == CRM.Enum.ExternalSystemType.MallICooMS.GetValue()).Select(s => s.externalTag).ToList();
                plans.ForEach(x => tempIds.AddRange(x));
                foreach (var id in tempIds)
                {
                    long tempid;
                    if (long.TryParse(id, out tempid))
                        planIds.Add(tempid);
                }
                if (planIds.Any())
                {
                    //ims获取积分规则
                    var imsReq = new ConsumeBonusPreverityRequest
                    {
                        MallID = mallID,
                        UserID = userID,
                        TradeTime = bonusTime.Value,
                        ShopID = shopID,
                        ShopCode = shopCode,
                        ConsBonusOrigin = channelID,
                        Amount = cost.Value,
                        TradeID = refid,
                        Plans = planIds.ToArray(),
                        BusinessSourceID = businessSourceID,
                        BusinessSourceData = BusinessSourceData
                    };
                    var imsResult = new MarketingPreverifyResult();
                    try
                    {
                        Raven.Rpc.HttpProtocol.RpcHttpClient rpcclient = new Raven.Rpc.HttpProtocol.RpcHttpClient(baseUrl: ims_Service, timeout: 2000);
                        imsResult = await rpcclient.PostAsync<ConsumeBonusPreverityRequest, MarketingPreverifyResult>(url: "api/IMSQuery/ConsumeBonusPreverity", data: imsReq, timeout: 2000);
                        if (imsResult.Code == 1 && imsResult.Results != null)
                        {
                            externalTags = imsResult.Results.Where(x => x.IsSuccess).Select(s => s.PlanID.ToString()).ToList();
                        }

                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return externalTags;
            #endregion
        }

        public override async Task<BonusPostResponse> Handling(long mallID, long shopID, long userID, Enum.BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCheck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
            , string remark1 = ""
            , string remark2 = ""
            , string remark3 = ""
            , string remark4 = ""
            , string other = ""
            , string appchannelID = ""
            , string appchannelName = "", Mc.ClientUser.Enum.PayType paytype = 0, int BusinessSourceID = 0,
            string BusinessSourceData = ""
            , double totalAmount = 0
            , double promotionAmount = 0
            , List<ConsumePromotion> consumePromotionList = null
            , List<ConsumePay> consumePayList = null
            , List<ConsumeSku> consumeSkuList = null
            , bool isBatch = false
            , bool isAsynchronous = false
            , string rollBackRefID = ""
            , List<string> consumePhotoList = null
            , string tradeNo = ""
            , DateTime? bonusClearTime = null
            , DateTime? submitTime = null
            , string kfDesc = ""
            , Currency? currency = null
            , double currencyAmount = 0
            , decimal exchangeRate = 1
            , List<ExchangeRateItem> exchangeRateItems = null,
            double? multiplier=null,
            int? notBonus = null)
        {
            Service.ContractModel.BonusPostResponse res = new Service.ContractModel.BonusPostResponse();

            var userContext = await ThirdPartContext.GetUserHelper(mallID);
            var mallcard = await userContext.GetMallCard(mallID, userID: userID);
            //var mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            if (!string.IsNullOrEmpty(refid))
            {
                //判断操作是否重复提交
                var boushistory = await bonushistoryuserrep.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.RefID == refid);
                if (boushistory != null)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM3消费积分处理：发现重复提交，RefID={refid}", mallcard.Mobile);
                    }catch{}
                    return res;
                }
            }
            #region new 商户验证(参数验证在策略调用层验证)
            Mc.Mall.Entity.Shop shop = null;
            var shopName = "";
            if (shopID != 0)
            {
                shop = await shopRepo.GetAsync(x => x.ID == shopID);
                if (shop == null || shop.Status != Mall.Enum.Status.Normal)
                {
                    res.Code = CodeEnum.ShopNotNormal.GetValue();
                    res.Message = CodeEnum.ShopNotNormal.GetDesc();
                    return res;
                }
                shopName = shop.Name;
            }
            else if (channelID == ConsBonusOrigin.AliPay.GetValue() || channelID == ConsBonusOrigin.PaPay.GetValue())
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM3消费积分处理：参数错误，AliPay或PaPay渠道必须有ShopID，channelID={channelID}, RefID={refid}", mallcard.Mobile);
                }
                catch
                {
                }
                return res;
            }

            if (shop == null && !string.IsNullOrWhiteSpace(shopCode))
            {
                shop = await shopRepo.GetAsync(x => x.MallID == mallID && x.ShopCode == shopCode);
                if (shop == null || shop.Status != Mall.Enum.Status.Normal)
                {
                    res.Code = CodeEnum.ShopNotNormal.GetValue();
                    res.Message = CodeEnum.ShopNotNormal.GetDesc();
                    return res;
                }
                shopID = shop.ID;
                shopName = shop.Name;
            }
            #endregion

            List<OpenApiModel.DTO.ConsumeSkuCModel> consumeSkus = null;
            List<OpenApiModel.DTO.ConsumePromotionCModel> consumePromotionCModels = null;
            List<OpenApiModel.DTO.ConsumePayCModel> consumePayCModels = null;
            List<OpenApiModel.DTO.ExchangeRateItemCModel> exchangeRateItemCModels = null;
            if (consumeSkuList?.Count > 0)
            {
                consumeSkus = new List<OpenApiModel.DTO.ConsumeSkuCModel>();
                consumeSkuList.ForEach(t =>
                {
                    consumeSkus.Add(new OpenApiModel.DTO.ConsumeSkuCModel()
                    {
                        goodsName = t.ShopName,
                        skuNumber = t.SkuNumber,
                        goodsType = t.ShopType,
                        goodsNumber = t.ShopNumber,
                        goodsTotalPrice = t.ShopTotalPrice,
                        goodsUnitCost = t.ShopUnitCost,
                        dealWithAmount = t.DealWithAmount,
                        discountsAmount = t.DiscountsAmount,
                        remark = t.Remark
                    });
                });
            }
            if (consumePromotionList?.Count > 0)
            {
                consumePromotionCModels = new List<OpenApiModel.DTO.ConsumePromotionCModel>();
                consumePromotionList.ForEach(t =>
                {
                    consumePromotionCModels.Add(new OpenApiModel.DTO.ConsumePromotionCModel()
                    {
                        promotionType = t.PromotionType.GetValue(),
                        ruleNo = t.RuleNo,
                        amount = t.Amount,
                        desc = t.Desc,
                        no = t.No
                    });
                });
            }
            if (consumePayList?.Count > 0)
            {
                consumePayCModels = new List<OpenApiModel.DTO.ConsumePayCModel>();
                consumePayList.ForEach(t =>
                {
                    consumePayCModels.Add(new OpenApiModel.DTO.ConsumePayCModel()
                    {
                        PayType = t.PayType.GetValue(),
                        Amount = t.Amount,
                        PayNo = t.PayNo
                    });
                });
            }
            if (exchangeRateItems?.Count > 0)
            {
                exchangeRateItemCModels = new List<OpenApiModel.DTO.ExchangeRateItemCModel>();
                exchangeRateItems.ForEach(t =>
                {
                    exchangeRateItemCModels.Add(new OpenApiModel.DTO.ExchangeRateItemCModel()
                    {
                        sourceCurrency = t.SourceCurrency.GetValue(),
                        targetCurrency = t.TargetCurrency.GetValue(),
                        exchangeRate = t.ExchangeRate,
                        revExchangeRate = t.RevExchangeRate
                    });
                });
            }

            if (paytype != 0)
            {
                if ((consumePayList==null || consumePayList.Count <= 0) || (consumePayList?.Count > 0 && consumePayList.Where(t => t.PayType == paytype).FirstOrDefault() == null))
                {
                    if (consumePayCModels == null)
                    {
                        consumePayCModels = new List<OpenApiModel.DTO.ConsumePayCModel>();
                    }

                    consumePayCModels.Add(new OpenApiModel.DTO.ConsumePayCModel()
                    {
                        PayType = paytype.GetValue(),
                        Amount = cost.Value,
                    });
                }
            }

            //isOnlyCheck
            DateTime start = DateTime.Now;
            OpenApiModel.CRM3OpenApiBaseResponse<OpenApiModel.DTO.ConsumeResponse> re = new OpenApiModel.CRM3OpenApiBaseResponse<OpenApiModel.DTO.ConsumeResponse>();

            try
            {
                //long myUserID;
                //if (!long.TryParse(mallcard.RefID, out myUserID))
                //{
                //    myUserID = 0;
                //}
                #region 外部积分规则
                var externalTags = new List<string>();
                externalTags = await GetExternalTags(mallID, shopID, userID, mallcard, cost, BonusTime, shopCode, other, channelID, refid, BusinessSourceID, BusinessSourceData);

                #endregion

                var _ConsumeRequest = new OpenApiModel.DTO.ConsumeRequest
                {
                    projectId = mallID,
                    amount = cost.Value,
                    tradeSerialNo = tradeSerialNo,
                    other = other,
                    refID = refid,
                    shopID = shopID,
                    tradeTime = BonusTime.Value,
                    submitTime = submitTime == null?BonusTime.Value:submitTime.Value,
                    consBonusOrigin = channelID,
                    userRefId = mallcard.RefID,
                    deviceID = deviceID,
                    expand = "",
                    tradeNO = tradeNo,
                    appChannelID = appchannelID,
                    appChannelName = appchannelName,
                    businessSourceID = BusinessSourceID.ToString(),
                    businessSourceData = BusinessSourceData,
                    externalSystemDetailList = new List<OpenApiModel.DTO.ExternalSystemDetail> { new OpenApiModel.DTO.ExternalSystemDetail { externalsystemtype = CRM.Enum.ExternalSystemType.MallICooMS.GetValue(), externalTag = externalTags } },
                    consumeSku = consumeSkus,
                    totalAmount = totalAmount,
                    consumePay = consumePayCModels,
                    consumePromotion = consumePromotionCModels,
                    consumePhotoList = consumePhotoList,
                    desc = r,
                    opreateUserID = creatorID,
                    opreateUserName = Creator,

                    currency=currency==null?1: currency.GetValue(),
                    currencyAmount=currencyAmount,
                    exchangeRate=exchangeRate,
                    exchangeRateItems=exchangeRateItemCModels,
                    multiplier= multiplier,
                    notBonus= notBonus,
                };
                if (isOnlyCheck)
                {
                    re = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.ConsumeResponse>(_ConsumeRequest, CRM3OpenApiUrlConfig.CRM3_ConsumeBonusCheck);
                    //re = await Mc.CRM.Service.Client.APIClient.GetInstance.ConsumeBonusCheckAsync(_ConsumeRequest);
                    res.Code = re.Code;
                    res.Message = re.Message;
                    res.Data.GetBonus = re.Data.bonus;
                    res.Data.Bonus = re.Data.curBonus;
                    res.Data.TotalBonus = re.Data.totalBonus;
                    res.Data.BasicConsumeBonus = re.Data.basicConsumeBonus;
                    return res;
                }
                else
                {
                    re = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.ConsumeResponse>(_ConsumeRequest, CRM3OpenApiUrlConfig.CRM3_consume);
                    //await Mc.CRM.Service.Client.APIClient.GetInstance.ConsumeAsync(_ConsumeRequest);
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", JsonConvert.SerializeObject(re), mallcard.Mobile);
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc() + ex.ToString();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM3消费积分异常：调用第三方接口超时，Exception={ex.Message}", mallcard?.Mobile ?? "", "", new { mallID, userID, cost, refid, tradeSerialNo, shopID, channelID });
                }
                catch
                {
                }
                return res;
            }

            DateTime end = DateTime.Now;
            var span = (end - start).TotalMilliseconds;
            long cardTypeID = 0;
            //接口返回成功或者返回11（风控中心待审核）
            if (re.Code == 1 || re.Code == 3002 || re.Code == 5001)
            {
                res.Data.BasicConsumeBonus = re.Data.basicConsumeBonus;
                res.Data.GetBonus = re.Data.bonus;
                res.Data.Bonus = re.Data.curBonus;
                res.Data.TotalBonus = re.Data.totalBonus;

                //获取返回的积分前会员等级
                if (re.Data.cardTypeId > 0)
                {
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == re.Data.cardTypeId.ToString() && t.Status == Mall.Enum.Status.Normal);
                    if (memecc != null)
                    {
                        cardTypeID = memecc.ID;
                    }
                }
                res.Data.CardTypeID = cardTypeID;
                var desc = r; // !string.IsNullOrEmpty(r) ? r : bac.GetDesc();
                //会员积分历史
                var model = new BonusHistoryUser();
                model.MallID = mallID;
                model.ShopID = shopID;
                model.UserID = userID;
                model.RefID = refid;
                model.BonusAction = bac;
                model.ActionName = bac.GetDesc();
                model.Bonus = re.Data.bonus;
                model.UsableBonus = re.Data.curBonus;
                model.RealBonus = re.Data.bonus;
                model.DesiredBonus = re.Data.bonus;
                model.Desc = desc;
                model.Other = other;
                model.MallCardID = mallcard.ID;
                model.CardNo = mallcard.CardNo;
                model.OpenCardNo = mallcard.RefID;
                model.Mobile = mallcard.Mobile;
                model.BonusTime = DateTime.Now;
                model.UpdateTime = DateTime.Now;
                model.BonusChannel = channelID;
                model.BonusChannelName = channelName;
                model.CalculateTime = BonusTime.HasValue ? BonusTime.Value : model.UpdateTime;
                model.AppchannelID = appchannelID;
                model.AppchannelName = appchannelName;
                model.CreatorID = creatorID;
                model.Creator = Creator;
                model.UpdatorID = creatorID;
                model.Updator = Creator;

                model.BusinessSourceID = BusinessSourceID;
                model.BusinessSourceData = BusinessSourceData;
                model.Remark1 = remark1;
                model.Remark2 = remark2;
                model.Remark3 = remark3;
                model.Remark4 = remark4;
                model.Other = other;
                model.CardTypeID = cardTypeID;
                //Code返回11"风控中心待审核处理"
                if (re.Code == 3002)
                {
                    model.AuditStatus = BonusVerifyStatus.WaitVerify;
                    res.Code = 11;
                    res.Message = re.Message;
                }
                if (re.Code == 5001)
                {
                    model.BonusAsyncStatus = BonusAsyncStatus.Wait;
                    res.Code = 12;
                    res.Message = re.Message;
                }
                await bonushistoryuserrep.InsertAsync(model);
                //会员信息同步

                if (re.Code == 1)
                {
                    //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true);
                    if (re.Data.curBonus > 0)
                    {
                        await mallCardRepo.UpdateOneAsync(t => t.MallID == mallID && t.UID == userID && t.Status == Status.Normal && t.IsBindUser == true, MallCardRepo.Update.Set("Bonus", re.Data.curBonus));
                    }

                    #region 消息及事件推送-crm3.0 Saas 走crm事件订阅
                    #endregion
                }
                res.Message = span.ToString();

                //res.Code = re.Code == 3002 ? 11 : re.Code == 5001? 12 : re.Code;//转化3002 成11 和crm2.0 一致
            }
            else if (re.Code == -1)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = re.Message;
            }
            else
            {
                res.Code = re.Code;
                res.Message = re.Message;
            }


            return res;
        }
    }
}