
using Mc.ClientUser.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Code;
using Mc.ClientUser.Enum;
using MongoDB.Repository;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.Mall.Enum;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// 活跃积分
    /// </summary>
    public class ActiveTac : BonusTacticSuper
    {
        #region 仓储
        private GroupBonusHistoryUserRepo groupbonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<GroupBonusHistoryUserRepo>();
            }
        }
        private BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private ActiveBonusRuleRepo activeBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ActiveBonusRuleRepo>();
            }
        }

        private ActiveBonusRuleHistoryRepo activeBonusRuleHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ActiveBonusRuleHistoryRepo>();
            }
        }

        private MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }


        #endregion

        public override async Task<BonusPostResponse> Handling(long mallID, long shopID, long userID, Enum.BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCkeck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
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
            double getbonus = 0;
            ActiveBonusRule activebonusrule = null;
            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Mall.Enum.Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(mallID);
            var mallCard = await userContext.GetMallCard(mallID, userID: userID);
            //var mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Mall.Enum.Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null || mallCard.CardTypeID == null)//找不到用户的会员卡
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            if (bonus.HasValue == false || bonus.Value <= 0)
            {
                DateTime now = DateTime.Now;

                var activebonusrulelist = await activeBonusRuleRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.BonusAction == bac && t.ExpTimeStart < now && t.ExpTimeEnd > now, sortExp: t => t.Weight, sortType: SortType.Descending);
                if (activebonusrulelist != null && activebonusrulelist.Count > 0)
                {
                    activebonusrule = activebonusrulelist.OrderByDescending(t => t.Weight).ThenByDescending(t => t.CreateTime).FirstOrDefault();
                }

                if (activebonusrule != null)
                {
                    if (bac == BonusAction.NewUser)
                    {
                        getbonus = activebonusrule.Bonus;
                    }
                    else
                    {
                        var memberCardMBonusRule = activebonusrule.MemberCardMBonusRuleList != null ? activebonusrule.MemberCardMBonusRuleList.Where(t => t.MemberCardConfigID == mallCard.CardTypeID.Value).FirstOrDefault() : null;
                        if (memberCardMBonusRule != null)
                        {
                            getbonus = activebonusrule.Bonus * memberCardMBonusRule.Multiple;
                        }
                        else
                        {
                            getbonus = activebonusrule.Bonus;
                        }
                    }

                }
                else
                {
                    res.Code = BonusCodeEnum.NoBobusTactic.GetValue();
                    res.Message = BonusCodeEnum.NoBobusTactic.GetDesc();
                    return res;
                }
            }
            else
            {
                getbonus = bonus.Value;
            }

            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
            #region old 判重验证
            //if (projectconfig != null && projectconfig.IsGroupMember)
            //{
            //    var boushistory1 = await groupbonushistoryuserrep.GetAsync(t => t.ProjectType == projectconfig.ID && t.UserID == userID && t.BonusAction == bac && t.RefID == refid);
            //    if (boushistory1 != null)
            //    {
            //        res.Code = CodeEnum.RepeatSubmit.GetValue();
            //        res.Message = CodeEnum.RepeatSubmit.GetDesc();
            //        return res;
            //    }

            //    if (bac == BonusAction.NewUser|| bac == BonusAction.PersonInfo)
            //    {
            //        boushistory1 = await groupbonushistoryuserrep.GetAsync(t => t.ProjectType == projectconfig.ID && t.Mobile==mallCard.Mobile && t.BonusAction == bac);
            //        if (boushistory1 != null)
            //        {
            //            res.Code = CodeEnum.RepeatSubmit.GetValue();
            //            res.Message = CodeEnum.RepeatSubmit.GetDesc();
            //            return res;
            //        }
            //    }
            //}
            //else
            //{
            //    //判断操作是否重复提交
            //    var boushistory = await bonushistoryuserrep.GetAsync(t => t.MallID == mallID && t.UserID == userID && t.BonusAction == bac && t.RefID == refid);
            //    if (boushistory != null)
            //    {
            //        res.Code = CodeEnum.RepeatSubmit.GetValue();
            //        res.Message = CodeEnum.RepeatSubmit.GetDesc();
            //        return res;
            //    }

            //    if (bac == BonusAction.NewUser || bac == BonusAction.PersonInfo)
            //    {
            //        boushistory = await bonushistoryuserrep.GetAsync(t => t.MallID == mallID && t.Mobile == mallCard.Mobile && t.BonusAction == bac);
            //        if (boushistory != null)
            //        {
            //            res.Code = CodeEnum.RepeatSubmit.GetValue();
            //            res.Message = CodeEnum.RepeatSubmit.GetDesc();
            //            return res;
            //        }
            //    }
            //}

            #endregion
            #region new 判重验证
            //if (mall.GroupID.HasValue && mall.SubGroupID.HasValue)
            //{
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);

            if (mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM2.GetValue() || mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM.GetValue())
            {
                //判断锁
                string crm2Key = string.Format("CRM2{0}{1}{2}{3}{4}", mall.GroupID,mall.SubGroupID,userID,bac,refid);
                var isExisCrm2Key = await UniqueIndexCache.Instance.Exist(8, crm2Key);
                if (isExisCrm2Key)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }

                var groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.UserID == userID && t.BonusAction == bac && t.RefID == refid);
                if (groupBousHistory != null)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }

                if (bac == BonusAction.NewUser || bac == BonusAction.PersonInfo)
                {
                    if (!string.IsNullOrEmpty(mallCard.Mobile))
                    {
                        //判断锁
                        string crm2MobileKey = string.Format("CRM2Mobile{0}{1}{2}{3}", mall.GroupID, mall.SubGroupID, mallCard.Mobile, bac);
                        var isExisCrm2MobileKey = await UniqueIndexCache.Instance.Exist(8, crm2MobileKey);
                        if (isExisCrm2MobileKey)
                        {
                            res.Code = CodeEnum.RepeatSubmit.GetValue();
                            res.Message = CodeEnum.RepeatSubmit.GetDesc();
                            return res;
                        }

                        groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.Mobile == mallCard.Mobile && t.BonusAction == bac);
                        if (groupBousHistory != null)
                        {
                            res.Code = CodeEnum.RepeatSubmit.GetValue();
                            res.Message = CodeEnum.RepeatSubmit.GetDesc();
                            return res;
                        }
                    }
                }
            }
            else if (mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM3.GetValue() || mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM3.GetValue())
            {
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);

                //判断锁
                string crm3Key = string.Format("CRM3{0}{1}{2}{3}{4}", mall.GroupID, userBusinessBonusPool.ID,userID, bac,refid);
                var isExisCrm3Key = await UniqueIndexCache.Instance.Exist(8, crm3Key);
                if (isExisCrm3Key)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }

                var groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.BusinessPoolID == userBusinessBonusPool.ID && t.UserID == userID && t.BonusAction == bac && t.RefID == refid);
                if (groupBousHistory != null)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }

                if (bac == BonusAction.NewUser || bac == BonusAction.PersonInfo)
                {
                    if (!string.IsNullOrEmpty(mallCard.Mobile))
                    {
                        //判断锁
                        string crm3MobileKey = string.Format("CRM3Mobile{0}{1}{2}{3}", mall.GroupID, userBusinessBonusPool.ID, mallCard.Mobile, bac);
                        var isExisCrm3MobileKey = await UniqueIndexCache.Instance.Exist(8, crm3MobileKey);
                        if (isExisCrm3MobileKey)
                        {
                            res.Code = CodeEnum.RepeatSubmit.GetValue();
                            res.Message = CodeEnum.RepeatSubmit.GetDesc();
                            return res;
                        }

                        groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.BusinessPoolID == userBusinessBonusPool.ID && t.Mobile == mallCard.Mobile && t.BonusAction == bac);
                        if (groupBousHistory != null)
                        {
                            res.Code = CodeEnum.RepeatSubmit.GetValue();
                            res.Message = CodeEnum.RepeatSubmit.GetDesc();
                            return res;
                        }
                    }
                }
            }

            //}

            //判断锁
            string key = string.Format("Mall{0}{1}{2}{3}", mallID, userID,bac,refid);
            var isExis = await UniqueIndexCache.Instance.Exist(8, key);
            if (isExis)
            {
                res.Code = CodeEnum.RepeatSubmit.GetValue();
                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                return res;
            }

            //判断操作是否重复提交
            var bousHistory = await bonushistoryuserrep.GetAsync(t => t.MallID == mallID && t.UserID == userID && t.BonusAction == bac && t.RefID == refid);
            if (bousHistory != null)
            {
                res.Code = CodeEnum.RepeatSubmit.GetValue();
                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                return res;
            }

            if (bac == BonusAction.NewUser || bac == BonusAction.PersonInfo)
            {
                if (!string.IsNullOrEmpty(mallCard.Mobile))
                {

                    //判断锁
                    string mobileKey = string.Format("MallMobile{0}{1}{2}", mallID, mallCard.Mobile, bac);
                    var isExisMobileKey = await UniqueIndexCache.Instance.Exist(8, mobileKey);
                    if (isExisMobileKey)
                    {
                        res.Code = CodeEnum.RepeatSubmit.GetValue();
                        res.Message = CodeEnum.RepeatSubmit.GetDesc();
                        return res;
                    }

                    bousHistory = await bonushistoryuserrep.GetAsync(t => t.MallID == mallID && t.Mobile == mallCard.Mobile && t.BonusAction == bac);
                    if (bousHistory != null)
                    {
                        res.Code = CodeEnum.RepeatSubmit.GetValue();
                        res.Message = CodeEnum.RepeatSubmit.GetDesc();
                        return res;
                    }
                }
            }

            #endregion
            //判断积分上限
            var historylimit = await BasicTac.BonusHistoryLimitCheck(mallID, userID, bac, getbonus, BonusTime.Value, shopID);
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
            model.Mobile = mallCard.Mobile;
            model.UserID = userID;
            model.RefID = refid;
            model.BonusAction = bac;
            model.ActionName = bac.GetDesc();
            model.Bonus = getbonus;
            model.DesiredBonus = getbonus;
            model.RealBonus = getbonus;
            model.Desc = desc;
            model.BonusTime = BonusTime.HasValue ? BonusTime.Value : DateTime.Now;
            model.UpdateTime = DateTime.Now;
            model.CreatorID = creatorID;
            model.Creator = Creator;
            model.UpdatorID = creatorID;
            model.Updator = Creator;
            model.CalculateTime = BonusTime.HasValue ? BonusTime.Value : model.UpdateTime;
            model.AppchannelID = appchannelID;
            model.AppchannelName = appchannelName;

            model.Remark1 = remark1;
            model.Remark2 = remark2;
            model.Remark3 = remark3;
            model.Remark4 = remark4;
            model.Other = other;
            model.BusinessSourceID = BusinessSourceID;
            model.BusinessSourceData = BusinessSourceData;

            //if (getbonus > 0 && (userhelper.IsThirdCRM() || await userhelper.CRMType(mallID) == 3))
            if(await base.IsBonusAsync(mallID, getbonus, userhelper))
            {
                await EventBounsTaskManager.AddEventBusTask(model, isBatch);
                res.Data.IsEventBusTask = true;
            }
            else
            {
                result = await userhelper.UpdateBonus(mallID, userID, getbonus, "", bac, desc, refid, other: other, isAsynchronous: isAsynchronous, creatorID: creatorID, creator: Creator);
                //接口返回成功或者返回11（风控中心待审核）或者12（异步积分处理中）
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
                    //记录集团能商场积分记录
                    //if (projectconfig != null)
                    //{
                    var groupbonushistoryuser = new GroupBonusHistoryUser()
                    {
                        ProjectType = projectconfig != null ? projectconfig.ID : 0,
                        BonusAction = model.BonusAction,
                        BonusChannel = model.BonusChannel,
                        BonusChannelName = model.BonusChannelName,
                        BonusTime = model.BonusTime,
                        RefID = model.RefID,
                        UserID = model.UserID,
                        Mobile = model.Mobile,
                        GroupID = mall.GroupID,
                        SubGroupID = mall.SubGroupID,
                    };
                    var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                    if (userBusinessBonusPool != null)
                    {
                        groupbonushistoryuser.BusinessPoolID = userBusinessBonusPool.ID;
                    }

                    await groupbonushistoryuserrep.InsertAsync(groupbonushistoryuser);
                    //}
                    res.Data.GetBonus = getbonus;
                    res.Data.Bonus = result.MallCard.Bonus;
                    res.Data.TotalBonus = result.MallCard.TotalBonus;
                    res.Data.CardTypeID = result.CardTypeID;

                    //积分上限历史
                    await BasicTac.UpdateBonusHistoryLimit(mallID, userID, bac, getbonus, BonusTime.Value, shopID);

                    if (activebonusrule != null)
                    {
                        // 活跃积分规则匹配log
                        ActiveBonusRuleHistory activeBonusRuleHistory = new ActiveBonusRuleHistory()
                        {
                            MallID = mallID,
                            UserID = userID,
                            RefID = refid,
                            Bonus = activebonusrule.Bonus,
                            ActiveBonusRuleID = activebonusrule.ID,
                            RuleName = activebonusrule.RuleName
                        };
                        await activeBonusRuleHistoryRepo.InsertAsync(activeBonusRuleHistory);
                    }
                }
            }


            res.Code = result.DStatus;
            res.Message = result.Message;

            return res;
        }
    }
}
