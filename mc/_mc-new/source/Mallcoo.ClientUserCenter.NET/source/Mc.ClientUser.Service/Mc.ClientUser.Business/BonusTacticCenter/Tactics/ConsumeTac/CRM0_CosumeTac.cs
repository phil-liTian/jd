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
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.MQ;
using Mc.MVip.Contract.Param;
using Newtonsoft.Json;
using Mc.ClientUser.Business.Model;
using Mc.MVip.Contract.Param.Entity;
using Mc.MVip.Contract.Model;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Util;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// 第三方crm消费积分策略
    /// </summary>
    public class CRM0_CosumeTac : BonusTacticSuper
    {
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static ConsumeSkuRepo consumeSkuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeSkuRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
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
            , List<ExchangeRateItem> exchangeRateItems = null)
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

            //Entity.Consumes.Consume consume = null;
            List<MVip.Contract.Param.BonusSku> bonusSkuList = null;
            List<MVip.Contract.Param.ConsumePromotionCModel> consumePromotionCModels = null;
            List<MVip.Contract.Param.ConsumePayCModel> consumePayCModels = null;
            if (consumeSkuList?.Count > 0)
            {
                bonusSkuList = new List<MVip.Contract.Param.BonusSku>();
                consumeSkuList.ForEach(t =>
                {
                    bonusSkuList.Add(new MVip.Contract.Param.BonusSku()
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
                consumePromotionCModels = new List<MVip.Contract.Param.ConsumePromotionCModel>();
                consumePromotionList.ForEach(t =>
                {
                    consumePromotionCModels.Add(new MVip.Contract.Param.ConsumePromotionCModel()
                    {
                        //PromotionType = (MVip.Contract.Param.PromotionType)t.PromotionType,
                        PromotionType = (MVip.Code.Enum.PromotionType)t.PromotionType,
                        RuleNo = t.RuleNo,
                        Amount = t.Amount,
                        Desc = t.Desc,
                        No = t.No
                    });
                });
            }
            if (consumePayList?.Count > 0)
            {
                consumePayCModels = new List<MVip.Contract.Param.ConsumePayCModel>();
                consumePayList.ForEach(t =>
                {
                    consumePayCModels.Add(new MVip.Contract.Param.ConsumePayCModel()
                    {
                        PayType = (MVip.Code.Enum.PayType)t.PayType,
                        Amount = t.Amount,
                        PayNo = t.PayNo
                    });
                });
            }

            if (!string.IsNullOrEmpty(refid))
            {
                //判断操作是否重复提交
                var boushistory = await bonushistoryuserrep.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.RefID == refid);
                if (boushistory != null)
                {
                    res.Data.GetBonus = boushistory.Bonus;
                    res.Data.Bonus = boushistory.UsableBonus;
                    res.Data.TotalBonus = boushistory.UsableBonus;
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM0消费积分处理：发现重复提交，RefID={refid}, Bonus={boushistory.Bonus}", mallcard.Mobile);
                    }
                    catch
                    {
                    }
                    return res;
                }

            }

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID);
            //是否判断积分超上限
            //1.不是客服台积分
            //2.是客服台积分并且开启了"是否开启客服台积分超上限（客服台积分参与超上限管理）"配置
            if (channelID != 3
                || (channelID == 3 && (mallConfig == null || mallConfig.IsOpenCsTicketBonusAboveLimit))
                )
            {
                //判断积分上限
                var historylimit = await BasicTac.ThirdConsumeBonusHistoryLimitCheck(mallID, userID, bac, 0, BonusTime.Value, shopID);
                if (!historylimit)
                {
                    res.Code = Mc.ClientUser.Code.BonusCodeEnum.AboveLimit.GetValue();
                    res.Message = Mc.ClientUser.Code.BonusCodeEnum.AboveLimit.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM0消费积分处理：积分超上限限制，Amount={cost.Value}, RefID={refid}", mallcard.Mobile);
                    }
                    catch
                    {
                    }
                    return res;
                }
            }
            #region new 商户验证(参数验证在策略调用层验证)
            Mc.Mall.Entity.Shop shop = null;
            var shopName = "";
            if (shopID != 0)
            {
                shop = await shopRepo.GetAsync(x => x.ID == shopID);
                if (shop != null && shop.Status == Mall.Enum.Status.Normal)
                {
                    shopName = shop.Name;
                    if (string.IsNullOrWhiteSpace(shopCode) && !string.IsNullOrWhiteSpace(shop.ShopCode))
                    {
                        shopCode = shop.ShopCode;
                    }
                }
            }
            else if (channelID == ConsBonusOrigin.AliPay.GetValue() || channelID == ConsBonusOrigin.PaPay.GetValue())
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM0消费积分处理：参数错误，AliPay或PaPay渠道必须有ShopID，channelID={channelID}, RefID={refid}", mallcard.Mobile);
                }
                catch
                {
                }
                return res;
            }

            if (shop == null && !string.IsNullOrWhiteSpace(shopCode))
            {
                shop = await shopRepo.GetAsync(x => x.MallID == mallID && x.ShopCode == shopCode);
                if (shop != null && shop.Status == Mall.Enum.Status.Normal)
                {
                    shopID = shop.ID;
                    shopName = shop.Name;
                }
            }
            #endregion

            #region 积分渠道转换
            MVip.Code.Enum.QrBonusType qrBonusType = MVip.Code.Enum.QrBonusType.Scan;
            if (channelID == 1)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.PosBox;
            }
            else if (channelID == 2)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.Scan;
            }
            else if (channelID == 3)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.Service;
            }
            else if (channelID == 4)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.Photo;
            }
            else if (channelID == 5)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.Pos;
            }
            else if (channelID == 6)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.CRM;
            }
            else if (channelID == 7)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.AliPay;
            }
            else if (channelID == 8)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.PaPay;
            }
            else if (channelID == 9)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.MeiTuan;
            }
            else if (channelID == 10)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.TMallCloudMall;
            }
            else if (channelID == 11)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.WeiXinMall;
            }
            else if (channelID == 12)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.BonusMall;
            }
            else if (channelID == 13)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.PayBill;
            }
            else if (channelID == 14)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.Yunshanfu;
            }
            else if (channelID == 15)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.AIPhotoBonus;
            }
            else if (channelID == 16)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.MeiTuanByMT;
            }
            else if (channelID == 17)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.MeiTuanByDP;
            }
            else if (channelID == 18)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.MTSHOP;
            }
            else if (channelID == 19)
            {
                qrBonusType = MVip.Code.Enum.QrBonusType.DPSHOP;
            }

            MVip.Code.Enum.PayType paytype3rd = MVip.Code.Enum.PayType.Other;
            if (paytype != 0)
            {
                paytype3rd = (MVip.Code.Enum.PayType)paytype;
            }
            #endregion

            DateTime start = DateTime.Now;

            MVip.Contract.Model.ApiResult<MVip.Contract.Model.QrCodeBonusModel> re = new MVip.Contract.Model.ApiResult<MVip.Contract.Model.QrCodeBonusModel>();
            try
            {
                var externalTags = new List<string>();
                externalTags = await GetExternalTags(mallID, shopID, userID, mallcard, cost, BonusTime, shopCode, other, channelID, refid, BusinessSourceID, BusinessSourceData);
                if (isOnlyCheck)
                {
                    re = MallCardHelper.MallCardOutSideHelper.QrCodeBonusCheck(new MVip.Contract.Param.QrCodeBonusParam()
                    {
                        MallID = mallID,
                        QueryType = MVip.Code.Enum.QueryType.CardNo,
                        Query = mallcard.RefID,
                        Amount = cost.Value,
                        PosNo = deviceID,
                        SerialNo = tradeSerialNo,
                        ShopCode = shopCode,
                        ShopID = shopID,
                        ShopName = shopName,
                        TranslateTime = BonusTime.Value,
                        Other = other,
                        Type = qrBonusType,
                        PayType = paytype3rd,
                        QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, Mobile = mallcard.Mobile },
                        RefID = refid,
                        ConsumeSku = bonusSkuList,
                        TotalAmount = totalAmount,
                        PromotionAmount = promotionAmount,
                        ConsumePromotion = consumePromotionCModels,
                        ConsumePay = consumePayCModels,
                        Remark = r,
                        AppChannelID = appchannelID,
                        AppChannelName = appchannelName,
                        BusinessSourceID = BusinessSourceID,
                        BusinessSourceData = BusinessSourceData,
                        ExternalSystemDetailList = new List<ExternalSystemDetail> { new ExternalSystemDetail { ExternalSystemType = MVip.Code.Enum.ExternalSystemEnum.ExternalIMS, ExternalTag = externalTags } },
                        ConsumePhotoList = consumePhotoList,
                        TradeNO = tradeNo
                    });
                }
                else
                {
                    re = MallCardHelper.MallCardOutSideHelper.QRCodeBonus(new MVip.Contract.Param.QrCodeBonusParam()
                    {
                        MallID = mallID,
                        QueryType = MVip.Code.Enum.QueryType.CardNo,
                        Query = mallcard.RefID,
                        Amount = cost.Value,
                        PosNo = deviceID,
                        SerialNo = tradeSerialNo,
                        ShopCode = shopCode,
                        ShopID = shopID,
                        ShopName = shopName,
                        TranslateTime = BonusTime.Value,
                        Other = other,
                        Type = qrBonusType,
                        PayType = paytype3rd,
                        QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, Mobile = mallcard.Mobile },
                        RefID = refid,
                        ConsumeSku = bonusSkuList,
                        TotalAmount = totalAmount,
                        PromotionAmount = promotionAmount,
                        ConsumePromotion = consumePromotionCModels,
                        ConsumePay = consumePayCModels,
                        Remark = r,
                        BusinessSourceID = BusinessSourceID,
                        BusinessSourceData = BusinessSourceData,
                        AppChannelID = appchannelID,
                        AppChannelName = appchannelName,
                        ExternalSystemDetailList = new List<ExternalSystemDetail> { new ExternalSystemDetail { ExternalSystemType = MVip.Code.Enum.ExternalSystemEnum.ExternalIMS, ExternalTag = externalTags } },
                        ConsumePhotoList = consumePhotoList,
                        TradeNO = tradeNo,
                    });
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM0消费积分完成：QRCodeBonus接口返回 {JsonConvert.SerializeObject(re)}", mallcard.Mobile);
                    }catch{}
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc() + ex.ToString();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(mallID, userID, "消费积分", $"CRM0消费积分异常：调用第三方接口超时，Exception={ex.Message}", mallcard.Mobile);
                }
                catch
                {
                }
                return res;
            }

            DateTime end = DateTime.Now;
            var span = (end - start).TotalMilliseconds;
            long cardTypeID = 0;
            if (re.Code == 1 && re.Data != null)
            {
                res.Data.BasicConsumeBonus = re.Data.BasicConsumeBonus;
                res.Data.GetBonus = re.Data.Bonus;
                res.Data.Bonus = re.Data.CurrentBonus;
                res.Data.TotalBonus = re.Data.HistoryBonus;
                //获取返回的积分前会员等级
                if (!string.IsNullOrEmpty(re.Data.CardTypeID))
                {
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == re.Data.CardTypeID && t.Status == Mall.Enum.Status.Normal);
                    if (memecc != null)
                    {
                        cardTypeID = memecc.ID;
                    }
                }
                res.Data.CardTypeID = cardTypeID;

                if (isOnlyCheck)
                {
                    return res;
                }
                #region 生成积分变更记录

                var desc = r;
                //会员积分历史
                var model = new BonusHistoryUser();
                model.MallID = mallID;
                model.UserID = userID;
                model.RefID = refid;
                model.BonusAction = bac;
                model.ActionName = bac.GetDesc();
                model.Bonus = re.Data.Bonus;
                model.UsableBonus = re.Data.CurrentBonus;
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
                //BusCode返回11"风控中心待审核处理"
                if (re.Data.BusCode == 11)
                {
                    model.AuditStatus = BonusVerifyStatus.WaitVerify;
                    res.Code = 11;
                    res.Message = re.Message;
                }
                await bonushistoryuserrep.InsertAsync(model);
                #endregion

                //积分上限历史
                await BasicTac.ThirdConsumeUpdateBonusHistoryLimit(mallID, userID, bac, 0, BonusTime.Value, shopID);

                //会员信息同步
                //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true);
                if (re.Data.CurrentBonus > 0)
                {
                    await mallCardRepo.UpdateOneAsync(t => t.MallID == mallID && t.UID == userID && t.Status == Status.Normal && t.IsBindUser == true, MallCardRepo.Update.Set("Bonus", re.Data.CurrentBonus));
                }
                if (re.Code == 1 && re.Data.BusCode != 11)
                {
                    //积分变更推送
                    ///当获得积分大于或者小于0时触发积分推送
                    if (re.Data.Bonus != 0)
                    {
                        #region 消息中心推送1.0
                        try
                        {
                            //触发消费积分变更推送
                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("curScore", (re.Data.CurrentBonus).ToString());
                            parameters.Add("changeScore", re.Data.Bonus.ToString());
                            parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                            parameters.Add("money", cost.Value.ToString());
                            parameters.Add("shop", shopName);
                            parameters.Add("changeRemark", desc);
                            parameters.Add("tradeTime", (BonusTime.HasValue ? BonusTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss")));
                            TemplateMessage templateMessage = new TemplateMessage()
                            {
                                BusinessModuleId = "point",
                                BusinessNodeId = "pointchange_consume",
                                MallId = (int)mallID,
                                Parameters = parameters,
                                UserId = userID
                            };
                            //推送消息
                            TemplateMessageService.Instance.SendAsync(templateMessage);
                        }
                        catch (Exception ex)
                        {
                        }
                        #endregion
                        #region 消息中心推送2.0
                        try
                        {
                            //触发积分变更推送
                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("curScore", (re.Data.CurrentBonus).ToString());
                            parameters.Add("changeScore", re.Data.Bonus.ToString());
                            parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                            parameters.Add("money", cost.Value.ToString());
                            //parameters.Add("shop", shopName);
                            parameters.Add("ShopName", shopName);
                            parameters.Add("changeRemark", desc);
                            parameters.Add("tradeTime", (BonusTime.HasValue ? BonusTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss")));
                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                            {
                                Module = "point",
                                Event = "pointchange_consume",
                                MallId = mallID,
                                Parameters = parameters,
                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = userID }
                            };
                            await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                        }
                        catch (Exception ex)
                        {

                        }
                        #endregion
                    }

                    #region 积分变更事件埋点
                    //积分变更事件埋点
                    ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
                    {
                        EventID = string.Format("{0}{1}{2}", mallcard.MallID, bac, refid),
                        MallID = mallcard.MallID,
                        UserID = mallcard.UID,
                        CardNo = mallcard.CardNo,
                        GetBonus = res.Data.GetBonus,
                        AfterBonus = res.Data.Bonus,
                        BonusAction = bac,
                        Desc = r,
                        RefID = refid,
                        CreateTime = DateTime.Now,
                        BusinessSourceID = BusinessSourceID,
                        BusinessSourceData = BusinessSourceData,
                        CardTypeID = cardTypeID
                    };
                    BonusChangePub.Pub(mqBonusChange);
                    //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "user.bonuschange", "user");
                    #endregion

                    #region 消费积分事件埋点
                    //消费积分事件埋点
                    ClientUser.MQ.Model.MQConsumeBonus mqconsume = new ClientUser.MQ.Model.MQConsumeBonus()
                    {
                        MallID = mallID,
                        //MallName = mallname,
                        ShopID = shopID,
                        ShopName = shopName,
                        ShopCode = shop.ShopCode,
                        UserID = model.UserID,
                        //UserName = model.UserName,
                        CardNo = model.CardNo,
                        Mobile = model.Mobile,
                        CommercialTypeID = shop.CommercialTypeID,
                        CommercialTypeName = shop.CommercialTypeName,
                        Amount = cost.Value,
                        TradeID = refid,
                        TradeNo = tradeNo,
                        TradeSerialNo = tradeSerialNo,
                        DeviceID = deviceID,
                        TradeTime = BonusTime,
                        ConsBonusOrigin = (ConsBonusOrigin)channelID,
                        PayType = paytype,
                        AppChannelID = appchannelID,
                        AppChannelName = appchannelName,
                        BusinessSourceID = model.BusinessSourceID,
                        BusinessSourceData = model.BusinessSourceData,
                        BonusAction = model.BonusAction,
                        Bonus = model.Bonus,
                        BasicConsumeBonus = re.Data.BasicConsumeBonus,
                        CurrentBonus = re.Data.CurrentBonus,
                        Desc = model.Desc,
                        Other = model.Other,
                        CreatorID = model.CreatorID,
                        Creator = model.Creator,
                        UpdatorID = model.UpdatorID,
                        Updator = model.Updator,
                        CreateTime = model.UpdateTime,
                        CardTypeID = model.CardTypeID,
                        ConsumePhotoList = consumePhotoList
                    };
                    if (consumePayList?.Count > 0)
                    {
                        mqconsume.ConsumePayList = ModelConverter.ConvertObject<List<ConsumePay>, List<MQ.Model.ConsumePay>>(consumePayList);
                    }
                    ConsumeBonusPub.Pub(mqconsume);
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
                res.Message = !string.IsNullOrEmpty(re.Message) ? re.Message : "接口异常，Data为null";
            }

            return res;
        }
    }
}
