

using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.ClientUser.Code;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// 基础策略
    /// </summary>
    public class BasicTac : BonusTacticSuper
    {
        #region 仓储
        private static AutoIncrementedRepo autoincrep
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static UserBonusActionHistoryRepo userBonusActionHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusActionHistoryRepo>();
            }
        }

        private static MallBonusActionHistoryRepo mallBonusActionHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallBonusActionHistoryRepo>();
            }
        }

        private static BonusLimitRepo bonusLimitRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusLimitRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static UserBonusActionMonthHistoryRepo userBonusActionMonthHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusActionMonthHistoryRepo>();
            }
        }

        private static BonusLimitShopRepo bonusLimitShopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusLimitShopRepo>();
            }
        }
        private static MallShopBonusActionHistoryRepo mallShopBonusActionHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallShopBonusActionHistoryRepo>();
            }
        }

        private static UserShopBonusActionMonthHistoryRepo userShopBonusActionMonthHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserShopBonusActionMonthHistoryRepo>();
            }
        }
        private static UserShopBonusActionHistoryRepo userShopBonusActionHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserShopBonusActionHistoryRepo>();
            }
        }



        #endregion

        public override async Task<BonusPostResponse> Handling(long mallID, long shopID, long userID, BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCkeck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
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
            , List<ExchangeRateItem> exchangeRateItems = null,
            double? multiplier = null,
            int? notBonus = null)
        {
            BonusPostResponse res = new BonusPostResponse();
            if (!bonus.HasValue)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(mallID);
            var mallcard = await userContext.GetMallCard(mallID, userID: userID);
            //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null || mallcard.Status != Status.Normal)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            //if (bonus.Value == 0)
            //{
            //    return res;
            //}
            //判断操作是否重复提交
            var boushistory = await bonushistoryuserrep.GetAsync(t => t.BonusAction == bac && t.MallID == mallID && t.RefID == refid);
            if (boushistory != null)
            {
                res.Code = CodeEnum.RepeatSubmit.GetValue();
                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                return res;
            }
            //判断积分上限
            var historylimit = await BasicTac.BonusHistoryLimitCheck(mallID, userID, bac, bonus.Value, BonusTime.Value, shopID);
            if (!historylimit)
            {
                res.Code = BonusCodeEnum.AboveLimit.GetValue();
                res.Message = BonusCodeEnum.AboveLimit.GetDesc();
                return res;
            }

            var desc = !string.IsNullOrEmpty(r) ? r : bac.GetDesc();
            //更改积分
            var userhelper = await ThirdPartContext.GetUserHelper(mallID);
            BonusUpdateDModel result = new BonusUpdateDModel();

            var model = new BonusHistoryUser();
            model.MallID = mallID;
            model.ShopID = shopID;
            model.UserID = userID;
            model.RefID = refid;
            model.BonusAction = bac;
            model.ActionName = bac.GetDesc();
            model.Bonus = bonus.Value;
            model.DesiredBonus = bonus.Value;
            model.BonusTime = BonusTime.HasValue ? BonusTime.Value : DateTime.Now;
            model.UpdateTime = DateTime.Now;
            model.CreatorID = creatorID;
            model.Creator = Creator;
            model.UpdatorID = creatorID;
            model.Updator = Creator;
            model.CalculateTime = BonusTime.HasValue ? BonusTime.Value : model.UpdateTime;
            model.AppchannelID = appchannelID;
            model.AppchannelName = appchannelName;
            model.RealBonus = bonus.Value;
            model.Desc = desc;
            model.KfDesc = kfDesc;
            model.Remark1 = remark1;
            model.Remark2 = remark2;
            model.Remark3 = remark3;
            model.Remark4 = remark4;
            model.Other = other;
            model.BusinessSourceID = BusinessSourceID;
            model.BusinessSourceData = BusinessSourceData;
            model.BusBonusClearTime = bonusClearTime;

            //if (bonus.Value >= 0 && userhelper.IsThirdCRM())
            if (await base.IsBonusAsync(mallID, bonus.Value, userhelper))
            {
                await EventBounsTaskManager.AddEventBusTask(model, isBatch);
                res.Data.IsEventBusTask = true;
                // result = await userhelper.UpdateBonus(model)
            }
            else
            {
                result = await userhelper.UpdateBonus(mallID, userID, bonus.Value, "", bac, desc, refid, other: other, businessSourceID: BusinessSourceID, businessSourceData: BusinessSourceData, isAsynchronous: isAsynchronous, BonusTime: model.BonusTime, creatorID: creatorID, creator: Creator, bonusClearTime: bonusClearTime);
                //接口返回成功或者返回11（风控中心待审核）12（异步积分处理中）
                if (result.DStatus == 1 || result.DStatus == 11 || result.DStatus == 12)
                {
                    //会员积分历史
                    model.UsableBonus = result.MallCard.Bonus;
                    model.MallCardID = result.MallCard.ID;
                    model.CardNo = result.MallCard.CardNo;
                    model.OpenCardNo = result.MallCard.RefID;
                    model.Mobile = result.MallCard.Mobile;
                    model.CardTypeID = result.CardTypeID;
                    //接口返回11（风控中心待审核）
                    if (result.DStatus == 11)
                    {
                        model.AuditStatus = BonusVerifyStatus.WaitVerify;
                        result.DStatus = 1;
                        result.Message = "";
                    }
                    //接口返回12（异步积分处理中）
                    if (result.DStatus == 12)
                    {
                        model.BonusAsyncStatus = BonusAsyncStatus.Wait;
                        result.DStatus = 1;
                        result.Message = "";
                    }
                    await bonushistoryuserrep.InsertAsync(model);

                    res.Data.Bonus = result.MallCard.Bonus;
                    res.Data.TotalBonus = result.MallCard.TotalBonus;
                    res.Data.CardTypeID = result.CardTypeID;
                    //积分上限历史
                    await BasicTac.UpdateBonusHistoryLimit(mallID, userID, bac, bonus.Value, BonusTime.Value, shopID);
                }
            }

            res.Data.GetBonus = bonus.HasValue ? bonus.Value : 0;
            res.Code = result.DStatus;
            res.Message = result.Message;


            return res;
        }

        /// <summary>
        ///积分上限设置判断
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="bac"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        public static async Task<bool> BonusHistoryLimitCheck(long mallID, long userID, BonusAction bac, double bonus, DateTime time, long shopID)
        {
            time = time.Date;
            var bonuslimitSum = await bonusLimitRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == BonusAction.BonusSum && t.Status == Mall.Enum.Status.Normal);
            List<MallBonusActionHistory> mallbah = new List<MallBonusActionHistory>();

            #region 商场每天全部数量上限(分)
            if (bonuslimitSum != null && bonuslimitSum.TotalDay.HasValue && bonuslimitSum.TotalDay.Value > 0)
            {
                mallbah = await mallBonusActionHistoryRepo.GetListAsync(t => t.MallID == mallID && t.Data == time && t.Status == Mall.Enum.Status.Normal);
                if (mallbah != null && mallbah.Count > 0)
                {
                    var bonusTotal = mallbah.Sum(x => x.Bonus);
                    bonusTotal += bonus;
                    if (bonusTotal > bonuslimitSum.TotalDay.Value)
                    {
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , BonusAction.BonusSum
                            , bac
                            , bonus.ToString()
                            , bonuslimitSum.TotalDay.Value.ToString()
                            , $"商场每天全部数量上限:{bonuslimitSum.TotalDay.Value}分"
                            , null
                            , 1, 1, 1, 1);
                        #endregion
                        return false;
                    }
                }
                else if (bonus > bonuslimitSum.TotalDay.Value)
                {
                    #region 积分超上线事件发布订阅
                    Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                        , userID
                        , BonusAction.BonusSum
                        , bac
                        , bonus.ToString()
                        , bonuslimitSum.TotalDay.Value.ToString()
                        , $"商场每天全部数量上限:{bonuslimitSum.TotalDay.Value}分"
                        , null
                        , 1, 1, 1, 1);
                    #endregion
                    return false;
                }
            }
            #endregion

            #region 商场每天全部数量上限(次)

            if (bonus > 0)
            {
                if (bonuslimitSum != null && bonuslimitSum.TotalDayLimit.HasValue && bonuslimitSum.TotalDayLimit.Value > 0)
                {
                    if (mallbah == null || mallbah.Count == 0)
                    {
                        mallbah = await mallBonusActionHistoryRepo.GetListAsync(t => t.MallID == mallID && t.Data == time && t.Status == Status.Normal);
                    }
                    if (mallbah != null && mallbah.Count > 0)
                    {
                        var limitCount = mallbah.Sum(x => x.LimitCount);
                        limitCount += 1;
                        if (limitCount > bonuslimitSum.TotalDayLimit.Value)
                        {
                            //sbMessage?.Append($"商场每天全部数量上限:{bonuslimitSum.TotalDayLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , BonusAction.BonusSum
                            , bac
                            , limitCount.Value.ToString()
                            , bonuslimitSum.TotalDayLimit.Value.ToString()
                            , $"商场每天全部数量上限:{bonuslimitSum.TotalDayLimit.Value}次"
                            , null
                            , 1, 1, 2, 1);
                            #endregion
                            return false;
                        }
                    }
                }
            }

            #endregion


            var bonuslimit = await bonusLimitRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Status == Mall.Enum.Status.Normal);
            //if (bonuslimit == null || bonus <= 0)
            //{
            //    return true;
            //}
            DateTime myDataMoth = Convert.ToDateTime($"{time.Year}-{time.Month}-01");

            if (bonuslimit != null && bonus > 0)
            {
                MallBonusActionHistory mallbah2 = null;

                #region 商场每天（分）
                if (bonuslimit.TotalDay.HasValue)
                {
                    mallbah2 = await mallBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Data == time && t.Status == Mall.Enum.Status.Normal);
                    if (mallbah2 != null)
                    {
                        mallbah2.Bonus += bonus;
                        if (mallbah2.Bonus > bonuslimit.TotalDay.Value)
                        {
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , bonus.ToString()
                                , bonuslimit.TotalDay.Value.ToString()
                                , $"商场每天{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalDay.Value}分"
                                , null, 1, 1, 1, 1);
                            #endregion
                            return false;
                        }
                    }
                    else if (bonus > bonuslimit.TotalDay.Value)
                    {
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , bonus.ToString()
                            , bonuslimit.TotalDay.Value.ToString()
                            , $"商场每天{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalDay.Value}分"
                            , null, 1, 1, 1, 1);
                        #endregion
                        return false;
                    }
                }
                #endregion

                #region 商场每天（次）

                if (bonuslimit.TotalDayLimit.HasValue)
                {
                    if (mallbah2 == null)
                    {
                        mallbah2 = await mallBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Data == time && t.Status == Status.Normal);
                    }

                    if (mallbah2 != null)
                    {
                        mallbah2.LimitCount += 1;
                        if (mallbah2.LimitCount > bonuslimit.TotalDayLimit.Value)
                        {
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , mallbah2.LimitCount.Value.ToString()
                                , bonuslimit.TotalDayLimit.Value.ToString()
                                , $"商场每天{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalDayLimit.Value}次"
                                , null, 1, 1, 2, 1);
                            #endregion
                            return false;
                        }
                    }
                    else if (1 > bonuslimit.TotalDayLimit.Value)
                    {
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , "1"
                            , bonuslimit.TotalDayLimit.Value.ToString()
                            , $"商场每天{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalDayLimit.Value}次"
                            , null, 1, 1, 2, 1);
                        #endregion
                        return false;
                    }
                }

                #endregion

                UserBonusActionHistory userbah2 = null;

                #region 商场每天每个人(分)

                if (bonuslimit.TotalPerDay.HasValue)
                {
                    userbah2 = await userBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == time);
                    if (userbah2 != null)
                    {
                        userbah2.Bonus += bonus;
                        if (userbah2.Bonus > bonuslimit.TotalPerDay.Value)
                        {
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , bonus.ToString()
                                , bonuslimit.TotalPerDay.Value.ToString()
                                , $"商场每天每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerDay.Value}分"
                                , null, 1, 2, 1, 1);
                            #endregion
                            return false;
                        }
                    }
                    else if (bonus > bonuslimit.TotalPerDay.Value)
                    {
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , bonus.ToString()
                            , bonuslimit.TotalPerDay.Value.ToString()
                            , $"商场每天每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerDay.Value}分"
                            , null, 1, 2, 1, 1);
                        #endregion
                        return false;
                    }
                }

                #endregion

                #region 商场每天每个人(次)

                if (bonuslimit.TotalPerDayLimit.HasValue)
                {
                    if (userbah2 == null)
                    {
                        userbah2 = await userBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == time);
                    }
                    if (userbah2 != null)
                    {
                        userbah2.LimitCount += 1;
                        if (userbah2.LimitCount > bonuslimit.TotalPerDayLimit.Value)
                        {
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , userbah2.LimitCount.Value.ToString()
                                , bonuslimit.TotalPerDayLimit.Value.ToString()
                                , $"商场每天每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerDayLimit.Value}次"
                                , null, 1, 2, 2, 1);
                            #endregion
                            return false;
                        }
                    }
                    else if (1 > bonuslimit.TotalPerDayLimit.Value)
                    {
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , "1"
                            , bonuslimit.TotalPerDayLimit.Value.ToString()
                            , $"商场每天每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerDayLimit.Value}次"
                            , null, 1, 2, 2, 1);
                        #endregion
                        return false;
                    }
                }
                #endregion

                UserBonusActionMonthHistory userbahMonth2 = null;

                #region 商场每月每个人(分)

                if (bonuslimit.TotalPerMonth.HasValue)
                {
                    userbahMonth2 = await userBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == myDataMoth);

                    if (userbahMonth2 != null)
                    {
                        userbahMonth2.Bonus += bonus;
                        if (userbahMonth2.Bonus > bonuslimit.TotalPerMonth.Value)
                        {
                            //sbMessage?.Append($"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonth.Value}积分");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , bonus.ToString()
                                , bonuslimit.TotalPerMonth.Value.ToString()
                                , $"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonth.Value}积分"
                                , null, 1, 2, 1, 2);
                            #endregion
                            return false;
                        }
                    }
                    else if (bonus > bonuslimit.TotalPerMonth.Value)
                    {
                        //sbMessage?.Append($"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonth.Value}积分");
                        #region 积分超上线事件发布订阅
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , bonus.ToString()
                            , bonuslimit.TotalPerMonth.Value.ToString()
                            , $"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonth.Value}积分"
                            , null, 1, 2, 1, 2);
                        #endregion
                        #endregion
                        return false;
                    }
                }

                #endregion

                #region 商场每月每个人(次)
                if (bonuslimit.TotalPerMonthLimit.HasValue)
                {
                    if (userbahMonth2 == null)
                    {
                        userbahMonth2 = await userBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == myDataMoth);
                    }

                    if (userbahMonth2 != null)
                    {
                        userbahMonth2.LimitCount += 1;
                        if (userbahMonth2.LimitCount > bonuslimit.TotalPerMonthLimit.Value)
                        {
                            //sbMessage?.Append($"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonthLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , userbahMonth2.LimitCount.Value.ToString()
                                , bonuslimit.TotalPerMonthLimit.Value.ToString()
                                , $"商场每月每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerMonthLimit.Value}次"
                                , null, 1, 2, 2, 2);
                            #endregion
                            return false;
                        }
                    }
                    else if (1 > bonuslimit.TotalPerMonthLimit.Value)
                    {
                        //sbMessage?.Append($"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonthLimit.Value}次");
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , "1"
                            , bonuslimit.TotalPerMonthLimit.Value.ToString()
                            , $"商场每月每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerMonthLimit.Value}次"
                            , null, 1, 2, 2, 2);
                        #endregion
                        return false;
                    }
                }
                #endregion
            }

            if (bac == BonusAction.Cost && shopID != 0)
            {
                var bonuslimitShop = await bonusLimitShopRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (bonuslimitShop != null && bonus > 0)
                {
                    MallShopBonusActionHistory mallbahShop2 = null;

                    #region 商场商户每天（分）

                    if (bonuslimitShop.TotalDay.HasValue)
                    {
                        mallbahShop2 = await mallShopBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.ShopID == shopID && t.Data == time && t.Status == Status.Normal);
                        if (mallbahShop2 != null)
                        {
                            mallbahShop2.Bonus += bonus;
                            if (mallbahShop2.Bonus > bonuslimitShop.TotalDay.Value)
                            {
                                //sbMessage?.Append($"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDay.Value}分");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , bonus.ToString()
                                    , bonuslimitShop.TotalDay.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDay.Value}分"
                                    , shopID, 2, 1, 1, 1);
                                #endregion
                                return false;
                            }
                        }
                        else if (bonus > bonuslimitShop.TotalDay.Value)
                        {
                            //sbMessage?.Append($"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDay.Value}分");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , bonus.ToString()
                                , bonuslimitShop.TotalDay.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDay.Value}分"
                                , shopID, 2, 1, 1, 1);
                            #endregion
                            return false;
                        }
                    }
                    #endregion

                    #region 商场商户每天（次）

                    if (bonuslimitShop.TotalDayLimit.HasValue)
                    {
                        if (mallbahShop2 == null)
                        {
                            mallbahShop2 = await mallShopBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.ShopID == shopID && t.Data == time && t.Status == Status.Normal);
                        }

                        if (mallbahShop2 != null)
                        {
                            mallbahShop2.LimitCount += 1;
                            if (mallbahShop2.LimitCount > bonuslimitShop.TotalDayLimit.Value)
                            {
                                //sbMessage?.Append($"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , mallbahShop2.LimitCount.Value.ToString()
                                    , bonuslimitShop.TotalDayLimit.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次"
                                    , shopID, 2, 1, 2, 1);
                                #endregion
                                return false;
                            }
                        }
                        else if (1 > bonuslimitShop.TotalDayLimit.Value)
                        {
                            //sbMessage?.Append($"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , "1"
                                , bonuslimitShop.TotalDayLimit.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次"
                                , shopID, 2, 1, 2, 1);
                            #endregion
                            return false;
                        }
                    }

                    #endregion

                    #region 商场商户每月每个人（积分）

                    UserShopBonusActionMonthHistory mallbahShop3 = null;

                    if (bonuslimitShop.TotalPerMonth.HasValue)
                    {
                        mallbahShop3 = await userShopBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == myDataMoth && t.Status == Status.Normal);

                        if (mallbahShop3 != null)
                        {
                            mallbahShop3.Bonus += bonus;
                            if (mallbahShop3.Bonus > bonuslimitShop.TotalPerMonth.Value)
                            {
                                //sbMessage?.Append($"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonth.Value}积分");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , bonus.ToString()
                                    , bonuslimitShop.TotalPerMonth.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonth.Value}积分"
                                    , shopID, 2, 2, 1, 2);
                                #endregion
                                return false;
                            }
                        }
                        else if (bonus > bonuslimitShop.TotalPerMonth.Value)
                        {
                            //sbMessage?.Append($"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonth.Value}积分");
                            #region 积分超上线事件发布订阅
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , bonus.ToString()
                                , bonuslimitShop.TotalPerMonth.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonth.Value}积分"
                                , shopID, 2, 2, 1, 2);
                            #endregion
                            #endregion
                            return false;
                        }
                    }

                    #endregion

                    #region 商场商户每月每个人（次）

                    if (bonuslimitShop.TotalPerMonthLimit.HasValue)
                    {
                        if (mallbahShop3 == null)
                        {
                            mallbahShop3 = await userShopBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == myDataMoth && t.Status == Status.Normal);
                        }

                        if (mallbahShop3 != null)
                        {
                            mallbahShop3.LimitCount += 1;
                            if (mallbahShop3.LimitCount > bonuslimitShop.TotalPerMonthLimit.Value)
                            {
                                //sbMessage?.Append($"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , mallbahShop3.LimitCount.Value.ToString()
                                    , bonuslimitShop.TotalPerMonthLimit.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次"
                                    , shopID, 2, 2, 2, 2);
                                #endregion
                                return false;
                            }
                        }
                        else if (1 > bonuslimitShop.TotalPerMonthLimit.Value)
                        {
                            //sbMessage?.Append($"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , "1"
                                , bonuslimitShop.TotalPerMonthLimit.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次"
                                , shopID, 2, 2, 2, 2);
                            #endregion
                            return false;
                        }
                    }

                    #endregion

                    UserShopBonusActionHistory userbahShop_2 = null;

                    #region 商场商户每天每个人(分)

                    if (bonuslimitShop.TotalPerDay.HasValue)
                    {
                        userbahShop_2 = await userShopBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                        if (userbahShop_2 != null)
                        {
                            userbahShop_2.Bonus += bonus;
                            if (userbahShop_2.Bonus > bonuslimitShop.TotalPerDay.Value)
                            {
                                // sbMessage?.Append($"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDay.Value}分");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , bonus.ToString()
                                    , bonuslimitShop.TotalPerDay.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDay.Value}分"
                                    , shopID, 2, 2, 1, 1);
                                #endregion
                                return false;
                            }
                        }
                        else if (bonus > bonuslimitShop.TotalPerDay.Value)
                        {
                            //sbMessage?.Append($"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDay.Value}分");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , bonus.ToString()
                                , bonuslimitShop.TotalPerDay.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDay.Value}分"
                                , shopID, 2, 2, 1, 1);
                            #endregion
                            return false;
                        }
                    }

                    #endregion

                    #region 商场商户每天每个人(次)

                    if (bonuslimitShop.TotalPerDayLimit.HasValue)
                    {
                        if (userbahShop_2 == null)
                        {
                            userbahShop_2 = await userShopBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                        }
                        if (userbahShop_2 != null)
                        {
                            userbahShop_2.LimitCount += 1;
                            if (userbahShop_2.LimitCount > bonuslimitShop.TotalPerDayLimit.Value)
                            {
                                // sbMessage?.Append($"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , userbahShop_2.LimitCount.Value.ToString()
                                    , bonuslimitShop.TotalPerDayLimit.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次"
                                    , shopID, 2, 2, 2, 1);
                                #endregion
                                return false;
                            }
                        }
                        else if (1 > bonuslimitShop.TotalPerDayLimit.Value)
                        {
                            // sbMessage?.Append($"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , "1"
                                , bonuslimitShop.TotalPerDayLimit.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次"
                                , shopID, 2, 2, 2, 1);
                            #endregion
                            return false;
                        }
                    }
                    #endregion
                }
            }
            return true;
        }

        public static async Task<bool> UpdateBonusHistoryLimit(long mallID, long userID, BonusAction bac, double bonus, DateTime time, long shopID)
        {
            time = time.Date;
            if (bonus <= 0)
            {
                return true;
            }

            #region 商场上限
            //商场上限
            var mallbah = await mallBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            if (mallbah != null)
            {
                mallbah.Bonus += bonus;
                mallbah.LimitCount += 1;

                var update = MallBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                var upres = await mallBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == mallbah.ID, update);
            }
            else
            {
                MallBonusActionHistory mallbonusah = new MallBonusActionHistory()
                {
                    Bonus = bonus,
                    LimitCount = 1,
                    BonusAction = bac,
                    Data = time,
                    MallID = mallID,
                };
                await mallBonusActionHistoryRepo.InsertAsync(mallbonusah);
            }
            #endregion

            DateTime myDataMoth = Convert.ToDateTime($"{time.Year}-{time.Month}-01");

            #region 个人上限
            //个人上限
            var userbah = await userBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            if (userbah != null)
            {
                userbah.Bonus += bonus;
                userbah.LimitCount += 1;
                var update = UserBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                var upres = await userBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbah.ID, update);
            }
            else
            {
                UserBonusActionHistory userbonusah = new UserBonusActionHistory()
                {
                    Bonus = bonus,
                    BonusAction = bac,
                    LimitCount = 1,
                    Data = time,
                    MallID = mallID,
                    UserID = userID,
                };
                await userBonusActionHistoryRepo.InsertAsync(userbonusah);
            }
            #endregion

            #region 个人上限(月)
            //个人上限
            var userbahMonth = await userBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == myDataMoth);
            if (userbahMonth != null)
            {
                userbahMonth.Bonus += bonus;
                userbahMonth.LimitCount += 1;
                var update3 = UserBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                var upres3 = await userBonusActionMonthHistoryRepo.UpdateOneAsync(t => t.ID == userbahMonth.ID, update3);
            }
            else
            {
                UserBonusActionMonthHistory userbonusah3 = new UserBonusActionMonthHistory()
                {
                    Bonus = bonus,
                    BonusAction = bac,
                    LimitCount = 1,
                    Data = myDataMoth,
                    MallID = mallID,
                    UserID = userID,
                };
                await userBonusActionMonthHistoryRepo.InsertAsync(userbonusah3);
            }

            #endregion

            if (bac == BonusAction.Cost && shopID != 0)
            {
                #region 商户上限

                //个人上限
                var userbahShop = await mallShopBonusActionHistoryRepo.GetAsync(t => t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                if (userbahShop != null)
                {
                    userbahShop.Bonus += bonus;
                    userbahShop.LimitCount += 1;
                    var updateShop = MallShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                    var upresShop = await mallShopBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbahShop.ID, updateShop);
                }
                else
                {
                    MallShopBonusActionHistory shopbonusah = new MallShopBonusActionHistory()
                    {
                        Bonus = bonus,
                        LimitCount = 1,
                        Data = time,
                        MallID = mallID,
                        ShopID = shopID,
                    };
                    await mallShopBonusActionHistoryRepo.InsertAsync(shopbonusah);
                }

                #endregion

                #region 商户每个人上限（天）

                //个人上限
                var userbahShopDay = await userShopBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                if (userbahShopDay != null)
                {
                    userbahShopDay.Bonus += bonus;
                    userbahShopDay.LimitCount += 1;
                    var updateShopDay = UserShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                    var upresShopDay2 = await userShopBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbahShopDay.ID, updateShopDay);
                }
                else
                {
                    UserShopBonusActionHistory shopbonusahDay = new UserShopBonusActionHistory()
                    {
                        Bonus = bonus,
                        UserID = userID,
                        LimitCount = 1,
                        Data = time,
                        MallID = mallID,
                        ShopID = shopID,
                    };
                    await userShopBonusActionHistoryRepo.InsertAsync(shopbonusahDay);
                }

                #endregion

                #region 商户每个人上限（月）

                //个人上限
                var userbahShopMonth = await userShopBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == myDataMoth);
                if (userbahShopMonth != null)
                {
                    userbahShopMonth.Bonus += bonus;
                    userbahShopMonth.LimitCount += 1;
                    var updateShopMonth = UserShopBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                    var upresShopMonth = await userShopBonusActionMonthHistoryRepo.UpdateOneAsync(t => t.ID == userbahShopMonth.ID, updateShopMonth);
                }
                else
                {
                    UserShopBonusActionMonthHistory shopbonusah = new UserShopBonusActionMonthHistory()
                    {
                        Bonus = bonus,
                        UserID = userID,
                        LimitCount = 1,
                        Data = myDataMoth,
                        MallID = mallID,
                        ShopID = shopID,
                    };
                    await userShopBonusActionMonthHistoryRepo.InsertAsync(shopbonusah);
                }

                #endregion
            }

            return true;

            #region 注释

            //time = time.Date;
            //if (bonus <= 0)
            //{
            //    return true;
            //}
            ////商场上限
            //var mallbah = await mallBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            //if (mallbah != null)
            //{
            //    mallbah.Bonus += bonus;

            //    var update = MallBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
            //    var upres = await mallBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == mallbah.ID, update);
            //}
            //else
            //{
            //    MallBonusActionHistory mallbonusah = new MallBonusActionHistory()
            //    {
            //        Bonus = bonus,
            //        BonusAction = bac,
            //        Data = time,
            //        MallID = mallID,
            //    };
            //    await mallBonusActionHistoryRepo.InsertAsync(mallbonusah);
            //}
            ////个人上限
            //var userbah = await userBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            //if (userbah != null)
            //{
            //    userbah.Bonus += bonus;
            //    var update = UserBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
            //    var upres = await userBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbah.ID, update);
            //}
            //else
            //{
            //    UserBonusActionHistory userbonusah = new UserBonusActionHistory()
            //    {
            //        Bonus = bonus,
            //        BonusAction = bac,
            //        Data = time,
            //        MallID = mallID,
            //        UserID = userID,
            //    };
            //    await userBonusActionHistoryRepo.InsertAsync(userbonusah);
            //}

            //return true;

            #endregion
        }


        /// <summary>
        /// 退货退积分的时候，对应的上限要扣减
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="bac"></param>
        /// <param name="bonus"></param>
        /// <param name="time"></param>
        /// <param name="shopID"></param>
        /// <param name="isLimitDeduct"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateBonusHistoryLimitReturnBonus(long mallID, long userID, BonusAction bac, double bonus, DateTime time, long shopID, bool isLimitDeduct = false)
        {
            time = time.Date;
            if (bonus >= 0)
            {
                return true;
            }

            #region 商场上限
            //商场上限
            var mallbah = await mallBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            if (mallbah != null)
            {
                var update = MallBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                if (isLimitDeduct)
                {
                    update = MallBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, -1).Set("UpdateTime", DateTime.Now);
                }

                var upres = await mallBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == mallbah.ID, update);
            }
            #endregion

            DateTime myDataMoth = Convert.ToDateTime($"{time.Year}-{time.Month}-01");

            #region 个人上限
            //个人上限
            var userbah = await userBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            if (userbah != null)
            {
                var update = UserBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                if (isLimitDeduct)
                {
                    update = UserBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, -1).Set("UpdateTime", DateTime.Now);
                }

                var upres = await userBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbah.ID, update);
            }

            #endregion

            #region 个人上限(月)
            //个人上限
            var userbahMonth = await userBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == myDataMoth);
            if (userbahMonth != null)
            {
                var update3 = UserBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                if (isLimitDeduct)
                {
                    update3 = UserBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, -1).Set("UpdateTime", DateTime.Now);
                }

                var upres3 = await userBonusActionMonthHistoryRepo.UpdateOneAsync(t => t.ID == userbahMonth.ID, update3);
            }

            #endregion

            if (bac == BonusAction.Cost && shopID != 0)
            {
                #region 商户上限

                //个人上限
                var userbahShop = await mallShopBonusActionHistoryRepo.GetAsync(t => t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                if (userbahShop != null)
                {
                    var updateShop = MallShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                    if (isLimitDeduct)
                    {
                        updateShop = MallShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, -1).Set("UpdateTime", DateTime.Now);
                    }

                    var upresShop = await mallShopBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbahShop.ID, updateShop);
                }


                #endregion

                #region 商户每个人上限（天）

                //个人上限
                var userbahShopDay = await userShopBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                if (userbahShopDay != null)
                {
                    var updateShopDay = UserShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                    if (isLimitDeduct)
                    {
                        updateShopDay = UserShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, -1).Set("UpdateTime", DateTime.Now);
                    }
                    var upresShopDay2 = await userShopBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbahShopDay.ID, updateShopDay);
                }
                #endregion

                #region 商户每个人上限（月）

                //个人上限
                var userbahShopMonth = await userShopBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == myDataMoth);
                if (userbahShopMonth != null)
                {
                    var updateShopMonth = UserShopBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                    if (isLimitDeduct)
                    {
                        updateShopMonth = UserShopBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, -1).Set("UpdateTime", DateTime.Now);
                    }
                    var upresShopMonth = await userShopBonusActionMonthHistoryRepo.UpdateOneAsync(t => t.ID == userbahShopMonth.ID, updateShopMonth);
                }
                #endregion
            }

            return true;
        }

        /// <summary>
        ///第三方消费积分上限设置判断
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="bac"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        public static async Task<bool> ThirdConsumeBonusHistoryLimitCheck(long mallID, long userID, BonusAction bac, double bonus, DateTime time, long shopID)
        {
            time = time.Date;
            var bonuslimitSum = await bonusLimitRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == BonusAction.BonusSum && t.Status == Mall.Enum.Status.Normal);
            List<MallBonusActionHistory> mallbah = new List<MallBonusActionHistory>();

            #region 商场每天全部数量上限(次)
            //if (bonus > 0)
            //{
            if (bonuslimitSum != null && bonuslimitSum.TotalDayLimit.HasValue && bonuslimitSum.TotalDayLimit.Value > 0)
            {
                if (mallbah == null || mallbah.Count == 0)
                {
                    mallbah = await mallBonusActionHistoryRepo.GetListAsync(t => t.MallID == mallID && t.Data == time && t.Status == Status.Normal);
                }
                if (mallbah != null && mallbah.Count > 0)
                {
                    var limitCount = mallbah.Sum(x => x.LimitCount);
                    limitCount += 1;
                    if (limitCount > bonuslimitSum.TotalDayLimit.Value)
                    {
                        //sbMessage?.Append($"商场每天全部数量上限:{bonuslimitSum.TotalDayLimit.Value}次");
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                        , userID
                        , BonusAction.BonusSum
                        , bac
                        , limitCount.Value.ToString()
                        , bonuslimitSum.TotalDayLimit.Value.ToString()
                        , $"商场每天全部数量上限:{bonuslimitSum.TotalDayLimit.Value}次"
                        , null
                        , 1, 1, 2, 1);
                        #endregion
                        return false;
                    }
                }
            }
            //}
            #endregion


            var bonuslimit = await bonusLimitRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Status == Mall.Enum.Status.Normal);
            //if (bonuslimit == null || bonus <= 0)
            //{
            //    return true;
            //}
            DateTime myDataMoth = Convert.ToDateTime($"{time.Year}-{time.Month}-01");

            //if (bonuslimit != null && bonus > 0)
            if (bonuslimit != null)
            {
                MallBonusActionHistory mallbah2 = null;

                #region 商场每天（次）
                if (bonuslimit.TotalDayLimit.HasValue)
                {
                    if (mallbah2 == null)
                    {
                        mallbah2 = await mallBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Data == time && t.Status == Status.Normal);
                    }

                    if (mallbah2 != null)
                    {
                        mallbah2.LimitCount += 1;
                        if (mallbah2.LimitCount > bonuslimit.TotalDayLimit.Value)
                        {
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , mallbah2.LimitCount.Value.ToString()
                                , bonuslimit.TotalDayLimit.Value.ToString()
                                , $"商场每天{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalDayLimit.Value}次"
                                , null, 1, 1, 2, 1);
                            #endregion
                            return false;
                        }
                    }
                    else if (1 > bonuslimit.TotalDayLimit.Value)
                    {
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , "1"
                            , bonuslimit.TotalDayLimit.Value.ToString()
                            , $"商场每天{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalDayLimit.Value}次"
                            , null, 1, 1, 2, 1);
                        #endregion
                        return false;
                    }
                }
                #endregion

                UserBonusActionHistory userbah2 = null;

                #region 商场每天每个人(次)

                if (bonuslimit.TotalPerDayLimit.HasValue)
                {
                    if (userbah2 == null)
                    {
                        userbah2 = await userBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == time);
                    }
                    if (userbah2 != null)
                    {
                        userbah2.LimitCount += 1;
                        if (userbah2.LimitCount > bonuslimit.TotalPerDayLimit.Value)
                        {
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , userbah2.LimitCount.Value.ToString()
                                , bonuslimit.TotalPerDayLimit.Value.ToString()
                                , $"商场每天每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerDayLimit.Value}次"
                                , null, 1, 2, 2, 1);
                            #endregion
                            return false;
                        }
                    }
                    else if (1 > bonuslimit.TotalPerDayLimit.Value)
                    {
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , "1"
                            , bonuslimit.TotalPerDayLimit.Value.ToString()
                            , $"商场每天每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerDayLimit.Value}次"
                            , null, 1, 2, 2, 1);
                        #endregion
                        return false;
                    }
                }
                #endregion

                UserBonusActionMonthHistory userbahMonth2 = null;

                #region 商场每月每个人(次)
                if (bonuslimit.TotalPerMonthLimit.HasValue)
                {
                    if (userbahMonth2 == null)
                    {
                        userbahMonth2 = await userBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == myDataMoth);
                    }

                    if (userbahMonth2 != null)
                    {
                        userbahMonth2.LimitCount += 1;
                        if (userbahMonth2.LimitCount > bonuslimit.TotalPerMonthLimit.Value)
                        {
                            //sbMessage?.Append($"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonthLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , userbahMonth2.LimitCount.Value.ToString()
                                , bonuslimit.TotalPerMonthLimit.Value.ToString()
                                , $"商场每月每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerMonthLimit.Value}次"
                                , null, 1, 2, 2, 2);
                            #endregion
                            return false;
                        }
                    }
                    else if (1 > bonuslimit.TotalPerMonthLimit.Value)
                    {
                        //sbMessage?.Append($"商场每月每个人{bac.GetDesc()}上限:{bonuslimit.TotalPerMonthLimit.Value}次");
                        #region 积分超上线事件发布订阅
                        Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                            , userID
                            , bac
                            , bac
                            , "1"
                            , bonuslimit.TotalPerMonthLimit.Value.ToString()
                            , $"商场每月每个人{(bac == BonusAction.Cost ? bac.GetDesc() + "全部商户" : bac.GetDesc())}上限:{bonuslimit.TotalPerMonthLimit.Value}次"
                            , null, 1, 2, 2, 2);
                        #endregion
                        return false;
                    }
                }
                #endregion
            }

            if (bac == BonusAction.Cost && shopID != 0)
            {
                var bonuslimitShop = await bonusLimitShopRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                //if (bonuslimitShop != null && bonus > 0)
                if (bonuslimitShop != null)
                {
                    MallShopBonusActionHistory mallbahShop2 = null;
                    #region 商场商户每天（次）

                    if (bonuslimitShop.TotalDayLimit.HasValue)
                    {
                        if (mallbahShop2 == null)
                        {
                            mallbahShop2 = await mallShopBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.ShopID == shopID && t.Data == time && t.Status == Status.Normal);
                        }

                        if (mallbahShop2 != null)
                        {
                            mallbahShop2.LimitCount += 1;
                            if (mallbahShop2.LimitCount > bonuslimitShop.TotalDayLimit.Value)
                            {
                                //sbMessage?.Append($"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , mallbahShop2.LimitCount.Value.ToString()
                                    , bonuslimitShop.TotalDayLimit.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次"
                                    , shopID, 2, 1, 2, 1);
                                #endregion
                                return false;
                            }
                        }
                        else if (1 > bonuslimitShop.TotalDayLimit.Value)
                        {
                            //sbMessage?.Append($"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , "1"
                                , bonuslimitShop.TotalDayLimit.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每天{bac.GetDesc()}上限:{bonuslimitShop.TotalDayLimit.Value}次"
                                , shopID, 2, 1, 2, 1);
                            #endregion
                            return false;
                        }
                    }

                    #endregion


                    UserShopBonusActionMonthHistory mallbahShop3 = null;

                    #region 商场商户每月每个人（次）

                    if (bonuslimitShop.TotalPerMonthLimit.HasValue)
                    {
                        if (mallbahShop3 == null)
                        {
                            mallbahShop3 = await userShopBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == myDataMoth && t.Status == Status.Normal);
                        }

                        if (mallbahShop3 != null)
                        {
                            mallbahShop3.LimitCount += 1;
                            if (mallbahShop3.LimitCount > bonuslimitShop.TotalPerMonthLimit.Value)
                            {
                                //sbMessage?.Append($"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , mallbahShop3.LimitCount.Value.ToString()
                                    , bonuslimitShop.TotalPerMonthLimit.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次"
                                    , shopID, 2, 2, 2, 2);
                                #endregion
                                return false;
                            }
                        }
                        else if (1 > bonuslimitShop.TotalPerMonthLimit.Value)
                        {
                            //sbMessage?.Append($"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , "1"
                                , bonuslimitShop.TotalPerMonthLimit.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每月每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerMonthLimit.Value}次"
                                , shopID, 2, 2, 2, 2);
                            #endregion
                            return false;
                        }
                    }

                    #endregion

                    UserShopBonusActionHistory userbahShop_2 = null;

                    #region 商场商户每天每个人(次)

                    if (bonuslimitShop.TotalPerDayLimit.HasValue)
                    {
                        if (userbahShop_2 == null)
                        {
                            userbahShop_2 = await userShopBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                        }
                        if (userbahShop_2 != null)
                        {
                            userbahShop_2.LimitCount += 1;
                            if (userbahShop_2.LimitCount > bonuslimitShop.TotalPerDayLimit.Value)
                            {
                                // sbMessage?.Append($"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次");
                                #region 积分超上线事件发布订阅
                                Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                    , userID
                                    , bac
                                    , bac
                                    , userbahShop_2.LimitCount.Value.ToString()
                                    , bonuslimitShop.TotalPerDayLimit.Value.ToString()
                                    , $"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次"
                                    , shopID, 2, 2, 2, 1);
                                #endregion
                                return false;
                            }
                        }
                        else if (1 > bonuslimitShop.TotalPerDayLimit.Value)
                        {
                            // sbMessage?.Append($"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次");
                            #region 积分超上线事件发布订阅
                            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(mallID
                                , userID
                                , bac
                                , bac
                                , "1"
                                , bonuslimitShop.TotalPerDayLimit.Value.ToString()
                                , $"商场每商户【ID：{shopID}】每天每个人{bac.GetDesc()}上限:{bonuslimitShop.TotalPerDayLimit.Value}次"
                                , shopID, 2, 2, 2, 1);
                            #endregion
                            return false;
                        }
                    }
                    #endregion
                }
            }
            return true;
        }

        /// <summary>
        /// 第三方消费修改积分上限
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="bac"></param>
        /// <param name="bonus"></param>
        /// <param name="time"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public static async Task<bool> ThirdConsumeUpdateBonusHistoryLimit(long mallID, long userID, BonusAction bac, double bonus, DateTime time, long shopID)
        {
            time = time.Date;
            //if (bonus <= 0)
            //{
            //    return true;
            //}

            #region 商场上限
            //商场上限
            var mallbah = await mallBonusActionHistoryRepo.GetAsync(t => t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            if (mallbah != null)
            {
                mallbah.Bonus += bonus;
                mallbah.LimitCount += 1;

                var update = MallBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                var upres = await mallBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == mallbah.ID, update);
            }
            else
            {
                MallBonusActionHistory mallbonusah = new MallBonusActionHistory()
                {
                    Bonus = bonus,
                    LimitCount = 1,
                    BonusAction = bac,
                    Data = time,
                    MallID = mallID,
                };
                await mallBonusActionHistoryRepo.InsertAsync(mallbonusah);
            }
            #endregion

            DateTime myDataMoth = Convert.ToDateTime($"{time.Year}-{time.Month}-01");

            #region 个人上限
            //个人上限
            var userbah = await userBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == time);
            if (userbah != null)
            {
                userbah.Bonus += bonus;
                userbah.LimitCount += 1;
                var update = UserBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                var upres = await userBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbah.ID, update);
            }
            else
            {
                UserBonusActionHistory userbonusah = new UserBonusActionHistory()
                {
                    Bonus = bonus,
                    BonusAction = bac,
                    LimitCount = 1,
                    Data = time,
                    MallID = mallID,
                    UserID = userID,
                };
                await userBonusActionHistoryRepo.InsertAsync(userbonusah);
            }
            #endregion

            #region 个人上限(月)
            //个人上限
            var userbahMonth = await userBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.BonusAction == bac && t.Data == myDataMoth);
            if (userbahMonth != null)
            {
                userbahMonth.Bonus += bonus;
                userbahMonth.LimitCount += 1;
                var update3 = UserBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                var upres3 = await userBonusActionMonthHistoryRepo.UpdateOneAsync(t => t.ID == userbahMonth.ID, update3);
            }
            else
            {
                UserBonusActionMonthHistory userbonusah3 = new UserBonusActionMonthHistory()
                {
                    Bonus = bonus,
                    BonusAction = bac,
                    LimitCount = 1,
                    Data = myDataMoth,
                    MallID = mallID,
                    UserID = userID,
                };
                await userBonusActionMonthHistoryRepo.InsertAsync(userbonusah3);
            }

            #endregion

            if (bac == BonusAction.Cost && shopID != 0)
            {
                #region 商户上限

                //个人上限
                var userbahShop = await mallShopBonusActionHistoryRepo.GetAsync(t => t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                if (userbahShop != null)
                {
                    userbahShop.Bonus += bonus;
                    userbahShop.LimitCount += 1;
                    var updateShop = MallShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                    var upresShop = await mallShopBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbahShop.ID, updateShop);
                }
                else
                {
                    MallShopBonusActionHistory shopbonusah = new MallShopBonusActionHistory()
                    {
                        Bonus = bonus,
                        LimitCount = 1,
                        Data = time,
                        MallID = mallID,
                        ShopID = shopID,
                    };
                    await mallShopBonusActionHistoryRepo.InsertAsync(shopbonusah);
                }

                #endregion

                #region 商户每个人上限（天）

                //个人上限
                var userbahShopDay = await userShopBonusActionHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == time);
                if (userbahShopDay != null)
                {
                    userbahShopDay.Bonus += bonus;
                    userbahShopDay.LimitCount += 1;
                    var updateShopDay = UserShopBonusActionHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                    var upresShopDay2 = await userShopBonusActionHistoryRepo.UpdateOneAsync(t => t.ID == userbahShopDay.ID, updateShopDay);
                }
                else
                {
                    UserShopBonusActionHistory shopbonusahDay = new UserShopBonusActionHistory()
                    {
                        Bonus = bonus,
                        UserID = userID,
                        LimitCount = 1,
                        Data = time,
                        MallID = mallID,
                        ShopID = shopID,
                    };
                    await userShopBonusActionHistoryRepo.InsertAsync(shopbonusahDay);
                }

                #endregion

                #region 商户每个人上限（月）

                //个人上限
                var userbahShopMonth = await userShopBonusActionMonthHistoryRepo.GetAsync(t => t.UserID == userID && t.ShopID == shopID && t.MallID == mallID && t.Data == myDataMoth);
                if (userbahShopMonth != null)
                {
                    userbahShopMonth.Bonus += bonus;
                    userbahShopMonth.LimitCount += 1;
                    var updateShopMonth = UserShopBonusActionMonthHistoryRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.LimitCount, 1).Set("UpdateTime", DateTime.Now);
                    var upresShopMonth = await userShopBonusActionMonthHistoryRepo.UpdateOneAsync(t => t.ID == userbahShopMonth.ID, updateShopMonth);
                }
                else
                {
                    UserShopBonusActionMonthHistory shopbonusah = new UserShopBonusActionMonthHistory()
                    {
                        Bonus = bonus,
                        UserID = userID,
                        LimitCount = 1,
                        Data = myDataMoth,
                        MallID = mallID,
                        ShopID = shopID,
                    };
                    await userShopBonusActionMonthHistoryRepo.InsertAsync(shopbonusah);
                }

                #endregion
            }

            return true;
        }

    }
}
