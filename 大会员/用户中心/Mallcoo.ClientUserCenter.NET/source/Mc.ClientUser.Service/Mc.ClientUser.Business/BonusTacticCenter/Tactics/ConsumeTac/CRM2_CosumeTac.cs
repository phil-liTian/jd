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

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// CRM2.0消费积分策略
    /// </summary>
    public class CRM2_CosumeTac : BonusTacticSuper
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
            long myUserID;
            if (!long.TryParse(mallcard.RefID, out myUserID))
            {
                myUserID = 0;
            }

            var planIds = new List<long>();
            var tempIds = new List<string>();
            var externalTags = new List<string>();


            var _BonusOtherConditionRequest = new ComsmeActivityBonusOtherConditionRequest
            {
                ShopID = shopID,
                MallID = mallID,
                UserID = myUserID,
                Amount = cost.Value,
                TradeTime = bonusTime.Value,
                ShopCode = shopCode,
            };
            var resBonusOtherCondition = new GetComsmeActivityBonusOtherConditionResponse();
            try
            {
                resBonusOtherCondition = await Mc.CRM.Service.Client.APIClient.GetInstance.GetComsmeActivityBonusOtherConditionAsync(_BonusOtherConditionRequest);
            }
            catch (Exception ex)
            {
                return externalTags;
            }
           
            if (resBonusOtherCondition.Code == 1)
            {
                var plans = resBonusOtherCondition.Data.Where(x => x.ExternalSystemType == CRM.Enum.ExternalSystemType.MallICooMS).Select(s => s.ExternalTag).ToList();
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
            double? multiplier = null,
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
                    return res;
                }
            }

            #region old 商户验证 取值
            //var shopName = "";
            //if (shopID != 0)
            //{
            //    var shop = await shopRepo.GetAsync(t => t.ID == shopID);
            //    if (shop != null)
            //    {
            //        shopName = shop.Name;
            //        if (!string.IsNullOrEmpty(shop.ShopCode))
            //        {
            //            shopCode = shop.ShopCode;
            //        }
            //        else if (string.IsNullOrEmpty(shopCode) && await userContext.CRMType(mallID) == 3)
            //        {
            //            shopCode = shop.ID.ToString();
            //        }
            //        else if (string.IsNullOrEmpty(shopCode))
            //        {
            //            res.Data.IsOnlyMark = true;
            //            return res;
            //        }
            //    }
            //}else if (channelID == ConsBonusOrigin.AliPay.GetValue() || channelID == ConsBonusOrigin.PaPay.GetValue())
            //{
            //    res.Code = CodeEnum.ParamsError.GetValue();
            //    res.Message = CodeEnum.ParamsError.GetDesc();
            //    return res;
            //}

            #endregion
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

            List<Mc.CRM.Service.ContractModel.ConsumeSkuCModel> consumeSkus = null;
            List<Mc.CRM.Service.ContractModel.ConsumePromotionCModel> consumePromotionCModels = null;
            List<Mc.CRM.Service.ContractModel.ConsumePayCModel> consumePayCModels = null;
            if (consumeSkuList?.Count > 0)
            {
                consumeSkus = new List<Mc.CRM.Service.ContractModel.ConsumeSkuCModel>();
                consumeSkuList.ForEach(t =>
                {
                    consumeSkus.Add(new Mc.CRM.Service.ContractModel.ConsumeSkuCModel()
                    {
                        ShopName = t.ShopName,
                        SkuNumber = t.SkuNumber,
                        ShopType = t.ShopType,
                        ShopNumber = t.ShopNumber,
                        ShopTotalPrice = t.ShopTotalPrice,
                        ShopUnitCost = t.ShopUnitCost,
                        DealWithAmount = t.DealWithAmount,
                        DiscountsAmount = t.DiscountsAmount,
                        Remark = t.Remark
                    });
                });
            }
            if (consumePromotionList?.Count > 0)
            {
                consumePromotionCModels = new List<Mc.CRM.Service.ContractModel.ConsumePromotionCModel>();
                consumePromotionList.ForEach(t =>
                {
                    consumePromotionCModels.Add(new Mc.CRM.Service.ContractModel.ConsumePromotionCModel()
                    {
                        PromotionType = (Mc.CRM.Enum.PromotionType)t.PromotionType,
                        RuleNo = t.RuleNo,
                        Amount = t.Amount,
                        Desc = t.Desc,
                        No = t.No
                    });
                });
            }
            if (consumePayList?.Count > 0)
            {
                consumePayCModels = new List<Mc.CRM.Service.ContractModel.ConsumePayCModel>();
                consumePayList.ForEach(t =>
                {
                    consumePayCModels.Add(new Mc.CRM.Service.ContractModel.ConsumePayCModel()
                    {
                        PayType = (Mc.CRM.Enum.PayType)t.PayType,
                        Amount = t.Amount,
                        PayNo = t.PayNo
                    });
                });
            }

            //isOnlyCheck
            DateTime start = DateTime.Now;
            Mc.CRM.Service.ContractModel.ConsumeResponse re = new Mc.CRM.Service.ContractModel.ConsumeResponse();
            try
            {
                long myUserID;
                if (!long.TryParse(mallcard.RefID, out myUserID))
                {
                    myUserID = 0;
                }
                #region 外部积分规则
                var externalTags = new List<string>();
                externalTags = await GetExternalTags(mallID, shopID, userID, mallcard, cost, BonusTime, shopCode, other, channelID, refid, BusinessSourceID, BusinessSourceData);
                #endregion

                var _ConsumeRequest = new Mc.CRM.Service.ContractModel.ConsumeRequest
                {
                    MallID = mallID,
                    Amount = cost.Value,
                    TradeSerialNo = tradeSerialNo,
                    Other = other,
                    RefID = refid,
                    ShopID = shopID,
                    TradeTime = BonusTime.Value,
                    ConsBonusOrigin = (Mc.CRM.Enum.ConsBonusOrigin)channelID,
                    ShopCode = shopCode,
                    UserID = myUserID,
                    DeviceID = deviceID,
                    Expand = "",
                    TradeNO = tradeNo,
                    AppChannelID = appchannelID,
                    AppChannelName = appchannelName,
                    BusinessSourceID = BusinessSourceID,
                    BusinessSourceData = BusinessSourceData,
                    ExternalSystemDetailList = new List<ExternalSystemDetail> { new ExternalSystemDetail { ExternalSystemType = CRM.Enum.ExternalSystemType.MallICooMS, ExternalTag = externalTags } },
                    ConsumeSku = consumeSkus,
                    ConsumePay = consumePayCModels,
                    ConsumePromotion = consumePromotionCModels,
                    ConsumePhotoList = consumePhotoList,
                    Desc = r,
                    OpreateUserID = creatorID,
                    OpreateUserName = Creator,
                    TotalAmount=totalAmount
                };
                if (isOnlyCheck)
                {
                    re = await Mc.CRM.Service.Client.APIClient.GetInstance.ConsumeBonusCheckAsync(_ConsumeRequest);
                    res.Code = re.Code;
                    res.Message = re.Message;
                    res.Data.GetBonus = re.Data.Bonus;
                    res.Data.Bonus = re.Data.CurBonus;
                    res.Data.TotalBonus = re.Data.TotalBonus;
                    res.Data.BasicConsumeBonus = re.Data.BasicConsumeBonus;
                    return res;
                }
                else
                {
                    re = await Mc.CRM.Service.Client.APIClient.GetInstance.ConsumeAsync(_ConsumeRequest);
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc() + ex.ToString();
                return res;
            }

            DateTime end = DateTime.Now;
            var span = (end - start).TotalMilliseconds;
            long cardTypeID = 0;
            //接口返回成功或者返回11（风控中心待审核）
            if (re.Code == 1 || re.Code == 11)
            {
                res.Data.BasicConsumeBonus = re.Data.BasicConsumeBonus;
                res.Data.GetBonus = re.Data.Bonus;
                res.Data.Bonus = re.Data.CurBonus;
                res.Data.TotalBonus = re.Data.TotalBonus;

                //获取返回的积分前会员等级
                if (re.Data.CardTypeID > 0)
                {
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == re.Data.CardTypeID.ToString() && t.Status == Mall.Enum.Status.Normal);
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

                model.UserID = userID;
                model.RefID = refid;
                model.BonusAction = bac;
                model.ActionName = bac.GetDesc();
                model.Bonus = re.Data.Bonus;
                model.UsableBonus = re.Data.CurBonus;
                model.RealBonus = re.Data.Bonus;
                model.DesiredBonus = re.Data.Bonus;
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
                if (re.Code == 11)
                {
                    model.AuditStatus = BonusVerifyStatus.WaitVerify;
                    res.Code = re.Code;
                    res.Message = re.Message;
                }
                await bonushistoryuserrep.InsertAsync(model);
                //会员信息同步
                if (re.Code == 1)
                {
                    //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true);
                    if (re.Data.CurBonus > 0)
                    {
                        await mallCardRepo.UpdateOneAsync(t => t.MallID == mallID && t.UID == userID && t.Status == Status.Normal && t.IsBindUser == true, MallCardRepo.Update.Set("Bonus", re.Data.CurBonus));
                    }

                    //积分变更推送
                    #region 消息及事件推送-crm2.0 Saas 走crm事件订阅
                    //TODO
                    #endregion
                }
                res.Message = span.ToString();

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