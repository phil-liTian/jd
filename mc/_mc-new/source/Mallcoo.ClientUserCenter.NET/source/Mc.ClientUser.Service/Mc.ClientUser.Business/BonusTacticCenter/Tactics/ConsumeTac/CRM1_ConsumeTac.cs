
using Mc.ClientUser.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.ClientUser.Enum;
using Mc.ClientUser.Entity;
using Mc.Mall.Code;
using Mc.ClientUser.Code;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Enum;
using MongoDB.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Driver;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.Util;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// CRM1.0消费积分策略
    /// </summary>
    public class CRM1_ConsumeTac : BonusTacticSuper
    {
        #region 仓储
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MBonusRuleRepo mBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MBonusRuleRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static MBonusRuleHistoryRepo mBonusRuleHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MBonusRuleHistoryRepo>();
            }
        }

        private static MBonusActivityRuleHistoryRepo mBonusActivityRuleHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MBonusActivityRuleHistoryRepo>();
            }
        }

        private static MBonusActivityRuleRepo mBonusActivityRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MBonusActivityRuleRepo>();
            }
        }

        private static MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }
        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private GradeRecordRepo gradeRecordRepo
        {
            get { return RepositoryContainer.Resolve<GradeRecordRepo>(); }
        }
        #endregion

        public override async Task<Service.ContractModel.BonusPostResponse> Handling(long mallID, long shopID, long userID, Enum.BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCheck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
             , string remark1 = ""
            , string remark2 = ""
            , string remark3 = ""
            , string remark4 = ""
            , string other = ""
            , string appchannelID = ""
            , string appchannelName = ""
             , Mc.ClientUser.Enum.PayType paytype = 0, int BusinessSourceID = 0,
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

            #region 商户验证(参数验证在策略调用层验证)
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Status.Normal);
            if (mallobj == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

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

            var userhelper = await ThirdPartContext.GetUserHelper(mallID);
            //消费积分规则匹配
            var firstBonus = await GetMBonusBouns(mallID, shopID, cost.Value, userID, BonusTime.Value);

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
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID);
            //是否判断积分超上限
            //1.不是客服台积分
            //2.是客服台积分并且开启了"是否开启客服台积分超上限（客服台积分参与超上限管理）"配置
            if (channelID != 3
                || (channelID == 3 && (mallConfig == null || mallConfig.IsOpenCsTicketBonusAboveLimit))
                )
            {
                //判断积分上限
                var historylimit = await BasicTac.BonusHistoryLimitCheck(mallID, userID, bac, firstBonus.Bonus, BonusTime.Value, shopID);
                if (!historylimit)
                {
                    res.Code = BonusCodeEnum.AboveLimit.GetValue();
                    res.Message = BonusCodeEnum.AboveLimit.GetDesc();
                    return res;
                }
            }

            //积分池
            List<long> listMallIDBonus = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIDBonus = userBusinessBonusPool.IDList;
            }
            Mc.ClientUser.Entity.MallCard mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (mallcard == null || mallcard.Status != Status.Normal)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            //积分活动判断
            var desc = r;//!string.IsNullOrEmpty(r) ? r : bac.GetDesc();
            //基础消费积分赋值
            res.Data.BasicConsumeBonus = firstBonus.Bonus;
            var mBonusActivityRuleSelectedList = await GetMBonusActivityBonus(mallID, shopID, firstBonus.Bonus, userID, BonusTime.Value);// firstBonus.Bonus;
            if (mBonusActivityRuleSelectedList.Count() > 0)
            {
                foreach (var secondBonus in mBonusActivityRuleSelectedList)
                {
                    //判断积分上限
                    var historylimit1 = await BasicTac.BonusHistoryLimitCheck(mallID, userID, bac, secondBonus.Bonus, BonusTime.Value, shopID);
                    if (!historylimit1)
                    {
                        res.Code = BonusCodeEnum.AboveLimit.GetValue();
                        res.Message = BonusCodeEnum.AboveLimit.GetDesc();
                        return res;
                    }
                    if (isOnlyCheck)
                    {
                        res.Data.GetBonus += secondBonus.Bonus;
                        continue;
                    }
                    else
                    {

                        #region 积分修改相关
                        
                        Mc.ClientUser.Entity.MallCard upres = null;
                        //更改积分
                        UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                        //更新本地积分
                        update = MallCardRepo.Update.Inc(x => x.Bonus, secondBonus.Bonus).Inc(x => x.TotalBonus, secondBonus.Bonus).Set("UpdateTime", DateTime.Now);

                        //按积分池更新积分
                        if (listMallIDBonus.Count > 1)
                        {
                            // await mallCardRepo.UpdateManyAsync(t => t.ProjectType == mallcard.ProjectType && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                            await mallCardRepo.UpdateManyAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                            upres = await mallCardRepo.GetAsync(t => t.ID == mallcard.ID, readPreference: ReadPreference.PrimaryPreferred);
                        }
                        else
                        {
                            upres = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID, update, writeConcern: WriteConcern.Acknowledged);
                        }
                        //获取消费时会员卡等级
                        var cardtypeid = await gradeRecordRepo.GetCardTypeIDByTime(mallID, userID, BonusTime.Value,(mallcard.CardTypeID.HasValue?mallcard.CardTypeID.Value:0));

                        #endregion
                        //var result = await userhelper.UpdateBonus(mallID, userID, secondBonus.Bonus, "", bac, desc, refid, cost.Value, other: other, shopName: (shop != null ? shop.Name : ""), isAsynchronous: isAsynchronous, BonusTime: BonusTime, creatorID: creatorID, creator: Creator);
                        if (upres!=null)
                        {
                            res.Data.GetBonus += secondBonus.Bonus;
                            res.Data.Bonus = upres.Bonus;
                            res.Data.TotalBonus = upres.TotalBonus;
                            res.Data.CardTypeID = cardtypeid;

                            //消费活动积分规则匹配log
                            var mBonusActivityRuleHistory = new MBonusActivityRuleHistory()
                            {
                                MallID = mallID,
                                UserID = userID,
                                RefID = refid,
                                Bonus = secondBonus.Bonus,
                                MBonusActivityRuleID = secondBonus.MBonusActivityRuleID,
                                Multiple = secondBonus.Multiple,
                                RuleName = secondBonus.RuleName
                            };
                            await mBonusActivityRuleHistoryRepo.InsertAsync(mBonusActivityRuleHistory);

                            //会员积分历史
                            var model = new BonusHistoryUser();
                            model.MallID = mallID;
                            model.UserID = userID;
                            model.RefID = refid;
                            model.BonusAction = bac;
                            model.ActionName = bac.GetDesc();
                            model.Bonus = secondBonus.Bonus;
                            model.UsableBonus = upres.Bonus;
                            model.Desc = desc;
                            model.Other = other;
                            model.RealBonus = secondBonus.Bonus;
                            model.DesiredBonus = secondBonus.Bonus;
                            model.MallCardID = upres.ID;
                            model.CardNo = upres.CardNo;
                            model.OpenCardNo = upres.RefID;
                            model.Mobile = upres.Mobile;
                            model.BonusTime = BonusTime.HasValue ? BonusTime.Value : DateTime.Now;
                            model.UpdateTime = DateTime.Now;
                            model.CreatorID = creatorID;
                            model.Creator = Creator;
                            model.UpdatorID = creatorID;
                            model.Updator = Creator;
                            model.BonusChannel = channelID;
                            model.BonusChannelName = channelName;
                            model.CalculateTime = BonusTime.HasValue ? BonusTime.Value : model.UpdateTime;
                            model.AppchannelID = appchannelID;
                            model.AppchannelName = appchannelName;

                            model.BusinessSourceID = BusinessSourceID;
                            model.BusinessSourceData = BusinessSourceData;
                            model.Remark1 = remark1;
                            model.Remark2 = remark2;
                            model.Remark3 = remark3;
                            model.Remark4 = remark4;
                            model.CardTypeID = cardtypeid;
                            await bonushistoryuserrep.InsertAsync(model);

                            //积分上限历史
                            await BasicTac.UpdateBonusHistoryLimit(mallID, userID, bac, secondBonus.Bonus, BonusTime.Value, shopID);

                            //消费积分规则匹配log
                            var mBonusRuleHistory = new MBonusRuleHistory()
                            {
                                Bonus = firstBonus.Bonus,
                                MallID = mallID,
                                RefID = refid + "_" + mBonusActivityRuleHistory.ID,
                                UserID = userID,
                                MBonusRuleID = firstBonus.MBonusRuleID,
                                RuleName = firstBonus.RuleName

                            };
                            await mBonusRuleHistoryRepo.InsertAsync(mBonusRuleHistory);

                            ///当获得积分大于或者小于0时触发积分推送
                            if (secondBonus.Bonus != 0)
                            {
                                #region 消息中心推送1.0
                                try
                                {
                                    //触发消费积分变更推送
                                    //消息推送参数
                                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                                    parameters.Add("curScore", (upres.Bonus).ToString());
                                    parameters.Add("changeScore", secondBonus.Bonus.ToString());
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
                                    parameters.Add("curScore", (upres.Bonus).ToString());
                                    parameters.Add("changeScore", secondBonus.Bonus.ToString());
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

                            try
                            {
                                //积分变更事件埋点
                                ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
                                {
                                    EventID = string.Format("{0}{1}{2}", mallcard.MallID, bac, refid),
                                    MallID = mallcard.MallID,
                                    UserID = mallcard.UID,
                                    CardNo = mallcard.CardNo,
                                    GetBonus = secondBonus.Bonus,
                                    AfterBonus = upres.Bonus,
                                    BonusAction = bac,
                                    Desc = desc,
                                    RefID = refid,
                                    CreateTime = DateTime.Now,
                                    BusinessSourceID = BusinessSourceID,
                                    BusinessSourceData = BusinessSourceData,
                                    CardTypeID = cardtypeid
                                };
                                MQPublish.BonusChangePub.Pub(mqBonusChange);
                                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "user.bonuschange", "user");

                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion

                            #region 消费积分事件埋点
                            //消费积分事件埋点
                            ClientUser.MQ.Model.MQConsumeBonus mqconsume = new ClientUser.MQ.Model.MQConsumeBonus()
                            {
                                MallID = mallID,
                                //MallName = mallname,
                                ShopID = shopID,
                                ShopName = shop.Name,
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
                                BasicConsumeBonus = res.Data.BasicConsumeBonus,
                                CurrentBonus = res.Data.Bonus,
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
                            MQPublish.ConsumeBonusPub.Pub(mqconsume);
                            #endregion
                        }
                    }
                    //else
                    //{
                    //    res.Code = result.DStatus;
                    //    res.Message = result.Message;
                    //}
                }
            }
            else
            {
                res.Data.GetBonus = firstBonus.Bonus;

                if (isOnlyCheck)
                {
                    return res;
                }
                //更改积分

                #region 积分修改相关

                Mc.ClientUser.Entity.MallCard upres = null;
                //更改积分
                UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                //更新本地积分
                update = MallCardRepo.Update.Inc(x => x.Bonus, firstBonus.Bonus).Inc(x => x.TotalBonus, firstBonus.Bonus).Set("UpdateTime", DateTime.Now);

                //按积分池更新积分
                if (listMallIDBonus.Count > 1)
                {
                    // await mallCardRepo.UpdateManyAsync(t => t.ProjectType == mallcard.ProjectType && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                    await mallCardRepo.UpdateManyAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                    upres = await mallCardRepo.GetAsync(t => t.ID == mallcard.ID, readPreference: ReadPreference.PrimaryPreferred);
                }
                else
                {
                    upres = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID, update, writeConcern: WriteConcern.Acknowledged);
                }
                //获取消费时会员卡等级
                var cardTypeID = await gradeRecordRepo.GetCardTypeIDByTime(mallID, userID, BonusTime.Value, (mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0));

                #endregion

                // var userhelper = ThirdPartContext.GetUserHelper(mallID);
                //var result = await userhelper.UpdateBonus(mallID, userID, firstBonus.Bonus, "", bac, desc, cost: cost.Value, shopName: (shop != null ? shop.Name : ""), isAsynchronous: isAsynchronous, BonusTime: BonusTime);

                if (upres!=null)
                {
                    res.Data.Bonus = upres.Bonus;
                    res.Data.TotalBonus = upres.TotalBonus;
                    res.Data.CardTypeID = cardTypeID;

                    //会员积分历史
                    var model = new BonusHistoryUser();
                    model.MallID = mallID;
                    model.UserID = userID;
                    model.RefID = refid;
                    model.BonusAction = bac;
                    model.ActionName = bac.GetDesc();
                    model.Bonus = firstBonus.Bonus;
                    model.UsableBonus = upres.Bonus;
                    model.Desc = desc;
                    model.DesiredBonus = firstBonus.Bonus;
                    model.RealBonus = firstBonus.Bonus;
                    model.MallCardID = upres.ID;
                    model.CardNo = upres.CardNo;
                    model.OpenCardNo = upres.RefID;
                    model.Mobile = upres.Mobile;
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
                    model.Remark1 = remark1;
                    model.Remark2 = remark2;
                    model.Remark3 = remark3;
                    model.Remark4 = remark4;
                    model.CardTypeID = cardTypeID;

                    await bonushistoryuserrep.InsertAsync(model);
                    //积分上限历史
                    await BasicTac.UpdateBonusHistoryLimit(mallID, userID, bac, firstBonus.Bonus, BonusTime.Value, shopID);

                    //消费积分规则匹配log
                    var mBonusRuleHistory = new MBonusRuleHistory()
                    {
                        Bonus = firstBonus.Bonus,
                        MallID = mallID,
                        RefID = refid,
                        UserID = userID,
                        MBonusRuleID = firstBonus.MBonusRuleID,
                        RuleName = firstBonus.RuleName

                    };
                    await mBonusRuleHistoryRepo.InsertAsync(mBonusRuleHistory);

                    ///当获得积分大于或者小于0时触发积分推送
                    if (firstBonus.Bonus != 0)
                    {
                        #region 消息中心推送1.0
                        try
                        {
                            //触发消费积分变更推送
                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("curScore", (upres.Bonus).ToString());
                            parameters.Add("changeScore", firstBonus.Bonus.ToString());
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
                            parameters.Add("curScore", (upres.Bonus).ToString());
                            parameters.Add("changeScore", firstBonus.Bonus.ToString());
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

                    try
                    {
                        //积分变更事件埋点
                        ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
                        {
                            EventID = string.Format("{0}{1}{2}", mallcard.MallID, bac, refid),
                            MallID = mallcard.MallID,
                            UserID = mallcard.UID,
                            CardNo = mallcard.CardNo,
                            GetBonus = firstBonus.Bonus,
                            AfterBonus = upres.Bonus,
                            BonusAction = bac,
                            Desc = desc,
                            RefID = refid,
                            CreateTime = DateTime.Now,
                            BusinessSourceID = BusinessSourceID,
                            BusinessSourceData = BusinessSourceData,
                            CardTypeID = cardTypeID
                        };
                        MQPublish.BonusChangePub.Pub(mqBonusChange);
                        //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "user.bonuschange", "user");

                    }
                    catch (Exception ex)
                    {

                    }
                    #endregion

                    #region 消费积分事件埋点
                    //消费积分事件埋点
                    ClientUser.MQ.Model.MQConsumeBonus mqconsume = new ClientUser.MQ.Model.MQConsumeBonus()
                    {
                        MallID = mallID,
                        //MallName = mallname,
                        ShopID = shopID,
                        ShopName = shop.Name,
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
                        BasicConsumeBonus = res.Data.BasicConsumeBonus,
                        CurrentBonus = res.Data.Bonus,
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
                    MQPublish.ConsumeBonusPub.Pub(mqconsume);
                    #endregion
                }
                else
                {
                    res.Code =-1;
                    res.Message ="修改积分失败";
                }
            }
            return res;
        }

        /// <summary>
        ///消费积分值
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="total">消费总额</param>
        /// <returns></returns>
        private static async Task<MBonusRuleSelected> GetMBonusBouns(long mallID, long shopID, double total, long userID, DateTime tradetime)
        {
            MBonusRuleSelected mBonusRuleSelected = new CRM1_ConsumeTac.MBonusRuleSelected();
            //按积分规则匹配规则，计算积分，匹配不到返回0
            var mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true);
            if (mallCard == null || mallCard.CardTypeID == null)//找不到用户的会员卡
            {
                mBonusRuleSelected.Bonus = 0;
                return mBonusRuleSelected;
            }

            var mBonusRuleList = await mBonusRuleRepo.GetListAsync(x => x.MallID == mallID && x.Status == Status.Normal && tradetime > x.EffectiveTime);
            var rulesShopList = mBonusRuleList.Where(x => x.RuleLevel == MBonusRuleLevel.Shop);
            var rulesCommercialList = mBonusRuleList.Where(x => x.RuleLevel == MBonusRuleLevel.Commercial);
            var rulesMallList = mBonusRuleList.Where(x => x.RuleLevel == MBonusRuleLevel.Mall);

            if (rulesShopList.Count() > 0)//商户层，优先
            {
                foreach (var item in rulesShopList)
                {
                    var memberCardMBonusRule = item.MemberCardMBonusRuleList.Where(t => t.MemberCardConfigID == mallCard.CardTypeID.Value).FirstOrDefault();

                    if (item.ShopIDList.Contains(shopID) && memberCardMBonusRule != null)
                    {

                        //计算公式
                        //mBonusRuleSelected.Bonus = BounsCompute(total, item.ComputingMode, item.RuleItemList) * memberCardMBonusRule.Multiple;
                        mBonusRuleSelected.Bonus = BounsCompute(total, item.ComputingMode, item.RuleItemList, memberCardMBonusRule.Multiple);
                        mBonusRuleSelected.MBonusRuleID = item.ID;
                        mBonusRuleSelected.RuleName = item.RuleName;
                        return mBonusRuleSelected;
                    }
                    else
                        continue;
                }
            }
            if (rulesCommercialList.Count() > 0)//业态层
            {
                var mall = await mallRepo.GetAsync(x => x.ID == mallID);
                if (mall == null)
                {
                    mBonusRuleSelected.Bonus = 0;
                    return mBonusRuleSelected;
                }

                long commercialTypeID = 0;//业态ID
                var shop = await shopRepo.GetAsync(x => x.MallID == mallID && x.ID == shopID);
                if (shop == null)
                {
                    mBonusRuleSelected.Bonus = 0;
                    return mBonusRuleSelected;
                }


                //shop 上的业态存储的业态表上的Code
                //积分规则上的业态存储的业态的主键，这里要做下关联查询

                var mallcate = await mallCategoryRepo.GetAsync(t => t.MallID == mallID && t.Code == shop.CommercialTypeID && t.Status == Status.Normal);
                if (mallcate != null)
                {
                    commercialTypeID = mallcate.ID;
                }

                foreach (var item in rulesCommercialList)
                {
                    var memberCardMBonusRule = item.MemberCardMBonusRuleList.Where(t => t.MemberCardConfigID == mallCard.CardTypeID.Value).FirstOrDefault();
                    if (memberCardMBonusRule != null && item.MallCategoryIDList.Contains(commercialTypeID))
                    {
                        //计算公式
                        //mBonusRuleSelected.Bonus = BounsCompute(total, item.ComputingMode, item.RuleItemList) * memberCardMBonusRule.Multiple;
                        mBonusRuleSelected.Bonus = BounsCompute(total, item.ComputingMode, item.RuleItemList, memberCardMBonusRule.Multiple);
                        mBonusRuleSelected.MBonusRuleID = item.ID;
                        mBonusRuleSelected.RuleName = item.RuleName;
                        return mBonusRuleSelected;
                    }
                    else
                        continue;
                }
            }
            if (rulesMallList.Count() > 0)//全局层
            {
                foreach (var item in rulesMallList)
                {
                    var memberCardMBonusRule = item.MemberCardMBonusRuleList.Where(t => t.MemberCardConfigID == mallCard.CardTypeID.Value).FirstOrDefault();
                    if (memberCardMBonusRule != null)
                    {
                        //计算公式
                        //mBonusRuleSelected.Bonus = BounsCompute(total, item.ComputingMode, item.RuleItemList) * memberCardMBonusRule.Multiple;
                        mBonusRuleSelected.Bonus = BounsCompute(total, item.ComputingMode, item.RuleItemList, memberCardMBonusRule.Multiple);
                        mBonusRuleSelected.MBonusRuleID = item.ID;
                        mBonusRuleSelected.RuleName = item.RuleName;
                        return mBonusRuleSelected;
                    }
                    else
                        continue;
                }
            }
            else
            {
                mBonusRuleSelected.Bonus = 0;
                return mBonusRuleSelected;
            }
            mBonusRuleSelected.Bonus = 0;
            return mBonusRuleSelected;
        }

        /// <summary>
        /// 积分计算公式
        /// </summary>
        /// <param name="total"></param>
        /// <param name="ComputingMode"></param>
        /// <param name="RuleItemList"></param>
        /// <returns></returns>
        private static double BounsCompute(double total, MBonusComputingMode ComputingMode, List<MBonusRuleItem> RuleItemList, double multiple)
        {
            foreach (var item in RuleItemList)
            {
                if (item.BeginTotalAmount != null && item.EndTotalAmount != null && total > item.BeginTotalAmount && total <= item.EndTotalAmount)
                {
                    //decimal temp = (Convert.ToDecimal(total) / Convert.ToDecimal(item.Unit)) * Convert.ToDecimal(item.Bonus) * Convert.ToDecimal(multiple);
                    decimal temp = (Convert.ToDecimal(total)) * Convert.ToDecimal(item.Bonus) * Convert.ToDecimal(multiple) / Convert.ToDecimal(item.Unit);
                    //decimal temp = Convert.ToDecimal(total) / Convert.ToDecimal(item.Unit);
                    decimal result = 0;
                    switch (ComputingMode)
                    {
                        case MBonusComputingMode.Rounding:
                            result = Math.Round(temp, 0, MidpointRounding.AwayFromZero);
                            break;
                        case MBonusComputingMode.CarryOn:
                            result = Math.Floor(temp);
                            if (temp - result >= 0.1M)
                                result = result + 1;
                            else
                                result = Math.Round(temp, 0, MidpointRounding.AwayFromZero);
                            break;
                        case MBonusComputingMode.LostSmallNum:
                            result = Math.Floor(temp);
                            break;
                        case MBonusComputingMode.KeepSmallNum:
                            result = Math.Round(temp, 3, MidpointRounding.AwayFromZero);
                            break;
                        default:
                            break;
                    }

                    //result = result * Convert.ToDecimal(item.Bonus);
                    return Convert.ToDouble(result);
                }
                else
                    continue;
            }
            return 0;
        }
        /// <summary>
        /// 消费活动积分值
        /// </summary>
        /// <returns></returns>
        private static async Task<List<MBonusActivityRuleSelected>> GetMBonusActivityBonus(long mallID, long shopID, double bonus, long userID, DateTime tradetime)
        {
            List<MBonusActivityRuleSelected> mBonusActivityRuleSelectedlist = new List<MBonusActivityRuleSelected>();


            //按积分规则匹配规则，计算积分，匹配不到返回0
            var userContext = await ThirdPartContext.GetUserHelper(mallID);
            var mallCard = await userContext.GetMallCard(mallID, userID: userID);
            //var mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true);
            if (mallCard == null || mallCard.CardTypeID == null)//找不到用户的会员卡
            {
                return mBonusActivityRuleSelectedlist;
            }
            var userinfo = await userInfoRepo.GetAsync(t => t.UID == userID);
            //DateTime now = DateTime.Now;
            var mBonusActivityRuleList = await mBonusActivityRuleRepo.GetListAsync(x => x.MallID == mallID && x.Status == Status.Normal && x.StartTime <= tradetime && x.EndTime >= tradetime);
            var rulesShopList = mBonusActivityRuleList.Where(x => x.RuleLevel == MBonusRuleLevel.Shop).OrderBy(t => t.Multiple);
            var rulesCommercialList = mBonusActivityRuleList.Where(x => x.RuleLevel == MBonusRuleLevel.Commercial).OrderBy(t => t.Multiple);
            var rulesMallList = mBonusActivityRuleList.Where(x => x.RuleLevel == MBonusRuleLevel.Mall).OrderBy(t => t.Multiple);

            Action<MBonusActivityRule> mBonusActivityRuleSelectedAction = (item) =>
            {
                if (item.ISBirthDay)
                {
                    if (userinfo == null)
                    {
                        return;
                    }
                    if (!userinfo.Birthday.HasValue)
                    {
                        return;
                    }
                    //生日当天
                    if (item.BirthDayType == BirthDayType.BirthDayIntraday)
                    {
                        if (userinfo.Birthday.Value.Month != tradetime.Month || userinfo.Birthday.Value.Day != tradetime.Day)
                        {
                            return;
                        }
                    }
                    //生日当月
                    else if (item.BirthDayType == BirthDayType.BirthDayTheMonth)
                    {
                        if (userinfo.Birthday.Value.Month != tradetime.Month)
                        {
                            return;
                        }
                    }
                }

                if (item.EnjoyAlone)
                {
                    var hasmBonusActivity = mBonusActivityRuleSelectedlist.FirstOrDefault(t => t.EnjoyAlone == true);
                    if (hasmBonusActivity == null)
                    {
                        MBonusActivityRuleSelected mBonusActivityRuleSelected = new MBonusActivityRuleSelected();
                        //计算公式
                        mBonusActivityRuleSelected.Bonus = bonus * item.Multiple;
                        mBonusActivityRuleSelected.MBonusActivityRuleID = item.ID;
                        mBonusActivityRuleSelected.RuleName = item.RuleName;
                        mBonusActivityRuleSelected.EnjoyAlone = item.EnjoyAlone;
                        mBonusActivityRuleSelected.Multiple = item.Multiple;
                        mBonusActivityRuleSelectedlist.Add(mBonusActivityRuleSelected);
                    }
                    else if (hasmBonusActivity.Weight <= item.Weight)
                    {
                        mBonusActivityRuleSelectedlist.RemoveAll(t => t.MBonusActivityRuleID == hasmBonusActivity.MBonusActivityRuleID);

                        MBonusActivityRuleSelected mBonusActivityRuleSelected = new MBonusActivityRuleSelected();
                        //计算公式
                        mBonusActivityRuleSelected.Bonus = bonus * item.Multiple;
                        mBonusActivityRuleSelected.MBonusActivityRuleID = item.ID;
                        mBonusActivityRuleSelected.RuleName = item.RuleName;
                        mBonusActivityRuleSelected.EnjoyAlone = item.EnjoyAlone;
                        mBonusActivityRuleSelected.Multiple = item.Multiple;
                        mBonusActivityRuleSelectedlist.Add(mBonusActivityRuleSelected);
                    }

                }
                else if (item.EnjoyAlone == false)
                {
                    MBonusActivityRuleSelected mBonusActivityRuleSelected = new MBonusActivityRuleSelected();
                    //计算公式
                    mBonusActivityRuleSelected.Bonus = bonus * item.Multiple;
                    mBonusActivityRuleSelected.MBonusActivityRuleID = item.ID;
                    mBonusActivityRuleSelected.RuleName = item.RuleName;
                    mBonusActivityRuleSelected.EnjoyAlone = item.EnjoyAlone;
                    mBonusActivityRuleSelected.Multiple = item.Multiple;
                    mBonusActivityRuleSelectedlist.Add(mBonusActivityRuleSelected);
                }
            };

            if (rulesShopList.Count() > 0)//商户层，优先
            {
                foreach (var item in rulesShopList)
                {
                    if (item.MemberCardConfigIDList.Contains(mallCard.CardTypeID.Value) && item.ShopIDList.Contains(shopID))
                    {
                        mBonusActivityRuleSelectedAction(item);
                    }
                    else
                        continue;
                }
                if (mBonusActivityRuleSelectedlist.Count() > 0)
                {
                    return mBonusActivityRuleSelectedlist;
                }
            }
            if (rulesCommercialList.Count() > 0)//业态层
            {
                var mall = await mallRepo.GetAsync(x => x.ID == mallID);
                if (mall == null)
                {
                    return mBonusActivityRuleSelectedlist;
                }

                long commercialTypeID = 0;//业态ID
                var shop = await shopRepo.GetAsync(x => x.MallID == mallID && x.ID == shopID);
                if (shop == null)
                {
                    return mBonusActivityRuleSelectedlist;
                }
                //shop 上的业态存储的业态表上的Code
                //积分规则上的业态存储的业态的主键，这里要做下关联查询

                var mallcate = await mallCategoryRepo.GetAsync(t => t.MallID == mallID && t.Code == shop.CommercialTypeID && t.Status == Status.Normal);
                if (mallcate != null)
                {
                    commercialTypeID = mallcate.ID;
                }

                foreach (var item in rulesCommercialList)
                {
                    if (item.MemberCardConfigIDList.Contains(mallCard.CardTypeID.Value) && item.MallCategoryIDList.Contains(commercialTypeID))
                    {

                        mBonusActivityRuleSelectedAction(item);
                    }
                    else
                        continue;
                }
                if (mBonusActivityRuleSelectedlist.Count() > 0)
                {
                    return mBonusActivityRuleSelectedlist;
                }
            }
            if (rulesMallList.Count() > 0)//全局层
            {
                foreach (var item in rulesMallList)
                {
                    if (item.MemberCardConfigIDList.Contains(mallCard.CardTypeID.Value))
                    {
                        mBonusActivityRuleSelectedAction(item);
                    }
                    else
                        continue;
                }

                if (mBonusActivityRuleSelectedlist.Count() > 0)
                {
                    return mBonusActivityRuleSelectedlist;
                }
            }
            return mBonusActivityRuleSelectedlist;
        }

        public class MBonusRuleSelected
        {
            /// <summary>
            /// 规则ID
            /// </summary>
            public long MBonusRuleID;
            /// <summary>
            /// 规则名称
            /// </summary>
            public string RuleName;
            /// <summary>
            /// 获取积分
            /// </summary>
            public double Bonus;
        }

        public class MBonusActivityRuleSelected
        {
            public double Bonus;
            public long MBonusActivityRuleID;
            public double Multiple;
            public string RuleName;
            /// <summary>
            /// 权重
            /// </summary>
            public long Weight { get; set; }
            /// <summary>
            /// 是否独享
            /// </summary>
            public bool EnjoyAlone;
        }

    }
}
