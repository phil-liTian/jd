using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.CRM.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Mc.ClientUser.Business.MallCardUpDeCenter
{
    public abstract class MallCardUpSuper
    {

        #region 仓储
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="CurrentMemberCardConfigID">当前等级</param>
        /// <param name="PositionMemberCardConfigID">目标等级</param>
        /// <param name="upGradeTimeCondition">升级时间条件</param>
        /// <param name="upGradeCondition">升级条件</param>
        /// <param name="ConditionValue">升级数值</param>
        /// <param name="isTriggerUp">是否触发升级</param>
        /// <param name="mallCard">退货退积分消费单创建之前的会员卡信息</param>
        /// <param name="isRecalculate">是否重算升级</param>
        /// <param name="islast">是否是最后一笔消费</param>
        /// <param name="consumeCreateTime">这笔消费的创建时间</param>
        /// <returns></returns>
        public abstract Task<MallCardUpDeModel> Handling(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, UpGradeTimeCondition upGradeTimeCondition, GradeYearCondition gradeYearCondition, UpGradeCondition upGradeCondition, double ConditionValue, bool isTriggerUp, Mc.ClientUser.Entity.MallCard mallCard, DateTime orderTime, DateTime calculateTime, bool isRecalculate = false, bool islast = false, bool islastRule = false, DateTime? consumeCreateTime = null, long? consumeBonusID = null, List<GradeRecord> gradeRecoreList = null);

        /// <summary>
        /// 修改会员卡信息并添加升级记录
        /// </summary>
        /// <param name="mallcard"></param>
        /// <param name="memberCardConfig"></param>
        /// <param name="isRecalculate">是否属于退货退积分</param>
        /// <param name="consumeCreateTime">消费积分创建时间</param>
        /// <returns></returns>
        public static async Task<GradeRecord> AddUpGradeRecord(long gradeChangeRuleID,string remark, MallCard mallcard, MemberCardConfig memberCardConfig, bool isRecalculate, DateTime? consumeCreateTime = null, long? consumeBonusID = null)
        {
            var graderecord = new GradeRecord();
            if (isRecalculate == true)
            {
                //if (consumeBonusID.HasValue)
                //{
                //    await gradeRecordRepo.FindOneAndUpdateAsync(t => t.MallID == mallcard.MallID && t.UserID == mallcard.UID && t.ConsumeBonusID == consumeBonusID.Value && t.IsInvalid == false, GradeRecordRepo.Update.Set(t => t.IsInvalid, true));
                //}

                //生成升级记录
                graderecord = new GradeRecord()
                {
                    CardNo = mallcard.CardNo,
                    CardTypeBeforeID = mallcard.CardTypeID.Value,
                    CardTypeAfterID = memberCardConfig.ID,
                    MallCardID = mallcard.ID,
                    MallID = mallcard.MallID,
                    Mobile = mallcard.Mobile,
                    UserID = mallcard.UID,
                    ConsumeBonusID = consumeBonusID.Value,
                    TitleAfter = memberCardConfig.Title,
                    TitleBefore = mallcard.CardTitle,
                    GradeType = GradeType.Upgrade,
                    Bonus = mallcard.TotalBonus,
                    IsRecalculateCreate = true,
                    IsInvalid = false,
                    CreateTime = consumeCreateTime.Value,
                    Remark = remark,
                    GradeChangeRuleID = gradeChangeRuleID,
                    GradeChangeType = GradeChangeType.AutoGrade
                };
                //升级
                await gradeRecordRepo.InsertAsync(graderecord);
            }
            else
            {
                //生成升级记录
                graderecord = new GradeRecord()
                {
                    CardNo = mallcard.CardNo,
                    CardTypeBeforeID = mallcard.CardTypeID.Value,
                    CardTypeAfterID = memberCardConfig.ID,
                    MallCardID = mallcard.ID,
                    MallID = mallcard.MallID,
                    Mobile = mallcard.Mobile,
                    UserID = mallcard.UID,
                    TitleAfter = memberCardConfig.Title,
                    TitleBefore = mallcard.CardTitle,
                    GradeType = GradeType.Upgrade,
                    Bonus = mallcard.TotalBonus,
                    IsRecalculateCreate = false,
                    IsInvalid = false,
                    CreateTime = DateTime.Now.AddSeconds(1),
                    Remark = remark,
                    GradeChangeRuleID = gradeChangeRuleID,
                    GradeChangeType = GradeChangeType.AutoGrade
                };
                //升级
                mallcard.CardTypeID = memberCardConfig.ID;
                mallcard.CardTitle = memberCardConfig.Title;
                mallcard.UpdateTime = DateTime.Now;
                //mallcard.CardLevel = memberCardConfig.CardLevel;

                //集团商场关联升级
                //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallcard.MallID));

                var mallobj = await mallRepo.GetAsync(g => g.ID == mallcard.MallID && g.Status == Status.Normal);
                if (mallobj != null)
                {
                    var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == mallcard.CardTypeID);
                    var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);

                    //会员池
                    List<long> listMallIdList = new List<long>();
                    var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                    if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                    {
                        listMallIdList = userBusinessBonusPool.IDList;
                    }

                    //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new {p.ID});

                    //if (projectconfig != null && projectconfig.IsGroupMember)
                    if (listMallIdList!=null && listMallIdList.Count>1)
                    {
                        //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        //foreach (var mid in projectconfig.IDList)
                        foreach (var mid in listMallIdList)
                        {
                            var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mid && t.CardLevel == mallCardCardLevel && t.Status == Status.Normal);
                            if (membercardconfig != null)
                            {
                                UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                                update = MallCardRepo.Update.Set(x => x.Address, mallcard.Address)
                                    .Set("CardTypeID", membercardconfig.ID)
                                    .Set("CardTitle", membercardconfig.Title)
                                    //.Set(s=>s.CardLevel, membercardconfig.CardLevel)
                                    .Set("UpdateTime", DateTime.Now);
                                await mallCardRepo.UpdateOneAsync(t => t.MallID == mid && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                            }
                        }
                    }
                    else
                    {
                        await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);
                    }
                }


                await gradeRecordRepo.InsertAsync(graderecord);


                //等级变更事件埋点
                try
                {
                    ClientUser.MQ.Model.MQGradeChange mqGrade = new ClientUser.MQ.Model.MQGradeChange()
                    {
                        EventID= graderecord.ID,
                        MallID = mallcard.MallID,
                        TriggerMallID = mallcard.MallID,
                        UserID = mallcard.UID,
                        CardNo = mallcard.CardNo,
                        GradeType = GradeType.Upgrade,
                        CardTypeBeforeID = graderecord.CardTypeBeforeID,
                        TitleBefore = graderecord.TitleBefore,
                        CardTypeAfterID = memberCardConfig.ID,
                        TitleAfter = memberCardConfig.Title,
                        CreateTime = DateTime.Now,
                        Desc = remark,
                        GradeChangeRuleID = gradeChangeRuleID,
                        GradeChangeType = GradeChangeType.AutoGrade
                    };
                    GradeChangePub.Pub(mqGrade);
                    //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqGrade), "user.gradechange", "user");
                }
                catch (Exception ex)
                {

                }

                try
                {
                    //消息中心推送
                    await MallCardUpDeCenter.MallCardUpDeManager.SendGeaderChangeMessage(mallcard, graderecord);
                }
                catch { }
            }
            return graderecord;
        }

        /// <summary>
        /// 升降级-升级动作
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="mallCard">会员卡信息</param>
        /// <param name="total">BonusTotal||AmountTotal</param>
        /// <param name="ConditionValue">升级规则条件值</param>
        /// <param name="PositionMemberCardConfigID">升级目标等级ID</param>
        /// <param name="isRecalculate">是否重算升级</param>
        /// <param name="islast">是否是最后一笔消费</param>
        /// <param name="consumeCreateTime">这笔消费的创建时间</param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> AddMallCardUpDe(long gradeChangeRuleID, string remark, long mallID, long userID, MallCard mallCard, double total, double ConditionValue, long PositionMemberCardConfigID, bool isRecalculate, bool islast, bool islastRule, DateTime? consumeCreateTime, long? consumeBonusID = null,List<GradeRecord> gradeRecordList=null)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            GradeRecord graderecord = null;
            //用户积分或者消费金额满足升级条件
            if (total >= ConditionValue)
            {
                //商场/商家会员卡配置
                var memberCardConfig = await memberCardConfigRepo.GetAsync(PositionMemberCardConfigID);
                if (memberCardConfig == null)
                    return model;

                //属于重算升级
                if (isRecalculate == true)
                {
                    //是最后一条消费记录
                    if (islast == true)
                    {
                        //获取用户当前实际会员卡信息
                        var mc = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (mc == null)
                            return model;

                        //商场/商家会员卡配置
                        var mcConfig = await memberCardConfigRepo.GetAsync(mc.CardTypeID.Value);
                        if (mcConfig == null)
                            return model;

                        //用户当前会员卡等级大于升级规则目标等级发生降级操作
                        if ((int)mcConfig.CardLevel > (int)memberCardConfig.CardLevel)
                        {
                            //生成降级记录
                            graderecord = await MallCardDeSuper.AddDeGradeRecord(gradeChangeRuleID, remark, mc, memberCardConfig);
                        }
                        //用户当前会员卡等级小于升级规则目标等级发生升级操作
                        else if ((int)mcConfig.CardLevel < (int)memberCardConfig.CardLevel)
                        {
                            //生成升级记录
                            graderecord = await AddUpGradeRecord(gradeChangeRuleID, remark, mc, memberCardConfig, false);
                        }
                        else
                        {
                            graderecord = new GradeRecord()
                            {
                                TitleBefore = memberCardConfig.Title,
                                TitleAfter = memberCardConfig.Title
                            };
                        }

                        //删除退货退积分重算登记变更记录
                        //await gradeRecordRepo.FindOneAndDeleteAsync(t => t.MallID == mc.MallID && t.UserID == mc.UID && t.IsRecalculateCreate == true);
                    }
                    else
                    {
                        //生成临时升级记录
                        //graderecord = await AddUpGradeRecord(gradeChangeRuleID, remark, mallCard, memberCardConfig, true, consumeCreateTime, consumeBonusID);
                        //生成临时升级记录
                        //生成升级记录
                        graderecord = new GradeRecord()
                        {
                            CardNo = mallCard.CardNo,
                            CardTypeBeforeID = mallCard.CardTypeID.Value,
                            CardTypeAfterID = memberCardConfig.ID,
                            MallCardID = mallCard.ID,
                            MallID = mallCard.MallID,
                            Mobile = mallCard.Mobile,
                            UserID = mallCard.UID,
                            ConsumeBonusID = consumeBonusID.Value,
                            TitleAfter = memberCardConfig.Title,
                            TitleBefore = mallCard.CardTitle,
                            GradeType = GradeType.Upgrade,
                            Bonus = mallCard.TotalBonus,
                            IsRecalculateCreate = true,
                            IsInvalid = false,
                            CreateTime = consumeCreateTime.Value,
                            Remark = remark,
                            GradeChangeRuleID = gradeChangeRuleID,
                            GradeChangeType = GradeChangeType.AutoGrade
                        };

                        gradeRecordList.Add(graderecord);
                    }
                }
                else// 正常升级处理方式（不属于退货退积分重算升级）
                {
                    //生成升级记录
                    graderecord = await AddUpGradeRecord(gradeChangeRuleID, remark, mallCard, memberCardConfig, false);
                }
            }
            else//用户积分或者消费金额不满足升级条件
            {
                //不属于重算升级
                if (isRecalculate == false)
                    return model;

                //不是最后一条消费记录
                if (islast == false)
                    return model;

                if (islastRule == false)
                    return model;

                //获取本次消费记录时间之前最新的等级变更信息
                //var gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, null, consumeCreateTime);
                //获取本次消费记录时间之前最新的等级变更信息(最后一条临时等级变更记录)
                var gradeRecord = gradeRecordList.LastOrDefault();
                if (gradeRecord == null)
                    return model;

                var memberCardConfig = await memberCardConfigRepo.GetAsync(gradeRecord.CardTypeAfterID);
                if (memberCardConfig == null)
                    return model;

                //获取用户当前实际会员卡信息
                var mc = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mc == null)
                    return model;

                //商场/商家会员卡配置
                var mcConfig = await memberCardConfigRepo.GetAsync(mc.CardTypeID.Value);
                if (mcConfig == null)
                    return model;

                //用户当前会员卡等级大于升级规则目标等级发生降级操作
                if ((int)mcConfig.CardLevel > (int)memberCardConfig.CardLevel)
                {
                    //生成降级记录
                    graderecord = await MallCardDeSuper.AddDeGradeRecord(gradeChangeRuleID, remark, mc, memberCardConfig);
                }
                //用户当前会员卡等级小于升级规则目标等级发生升级操作
                else if ((int)mcConfig.CardLevel < (int)memberCardConfig.CardLevel)
                {
                    //生成升级记录
                    graderecord = await AddUpGradeRecord(gradeChangeRuleID, remark, mc, memberCardConfig, false);
                }

                //删除退货退积分重算登记变更记录
                //await gradeRecordRepo.FindOneAndDeleteAsync(t => t.MallID == mc.MallID && t.UserID == mc.UID && t.IsRecalculateCreate == true);
            }

            if (graderecord != null)
            {
                model.IsUp = true;
                model.CardTypeBefore = graderecord.TitleBefore;
                model.CardTypeAfter = graderecord.TitleAfter;
            }

            return model;
        }

        /// <summary>
        /// 会员卡条件升级运算（消费）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="CurrentMemberCardConfigID">当前等级ID</param>
        /// <param name="PositionMemberCardConfigID">目标等级ID</param>
        /// <param name="gradeChangeRuleID">升降级规则ID</param>
        /// <param name="upGradeTimeCondition">升级时间条件</param>
        /// <param name="gradeYearCondition">升级时间年条件</param>
        /// <param name="upGradeCondition">升级类型（消费|积分）</param>
        /// <param name="ConditionValue">条件值</param>
        /// <param name="isTriggerUp">是否执行升级操作</param>
        /// <param name="mallCard">会员信息</param>
        /// <param name="orderTime">订单时间（消费|积分创建时间）</param>
        /// <param name="calculateTime">计算时间</param>
        /// <param name="isRecalculate">是否是重算</param>
        /// <param name="islast">是否是最后一条消费或积分</param>
        /// <param name="islastRule">是否是最后一条规则</param>
        /// <param name="consumeCreateTime">消费或积分创建时间</param>
        /// <param name="consumeBonusID">消费积分ID</param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> MallCardUpByConsume(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, UpGradeTimeCondition upGradeTimeCondition, GradeYearCondition gradeYearCondition, UpGradeCondition upGradeCondition, double ConditionValue, bool isTriggerUp, MallCard mallCard, DateTime orderTime, DateTime calculateTime, bool isRecalculate = false, bool islast = false, bool islastRule = false, DateTime? consumeCreateTime = null, long? consumeBonusID = null, List<GradeRecord> gradeRecoreList = null)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            if (mallCard == null)
            {
                //获取会员卡
                mallCard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            }

            if (mallCard != null)
            {
                var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
                if (mallCardSetting != null)
                {
                    StringBuilder remark = new StringBuilder();
                    DateTime startTime = orderTime;
                    DateTime createEndTime = orderTime;
                    DateTime endTime = orderTime;
                    GradeRecord gradeRecord = null;
                    if (isRecalculate)
                    {
                        gradeRecord = gradeRecoreList.LastOrDefault();
                    }
                    else
                    {
                        gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value, orderTime);
                    }
                    //GradeRecord gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value, orderTime);
                    //gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallCard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);                    
                    var cons = await consBonusHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.TradeTime > calculateTime, sortExp: t => t.TradeTime, sortType: SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

                    switch (upGradeTimeCondition)
                    {
                        case UpGradeTimeCondition.AllTime:
                            remark.Append("无时间条件范围");
                            startTime = mallCard.CreateTime;
                            var minCons = await consBonusHistoryRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID, sortExp: t => t.TradeTime, sortType: SortType.Ascending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            if (minCons != null && minCons.TradeTime < mallCard.CreateTime)
                                startTime = minCons.TradeTime.Value;
                            endTime = orderTime;
                            break;
                        case UpGradeTimeCondition.CurrentDay:
                            remark.Append("当天");
                            startTime = calculateTime.Date;
                            endTime = startTime.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.CurrentMonth:
                            remark.Append("当月");
                            startTime = calculateTime.Date.AddDays(1 - calculateTime.Date.Day);
                            endTime = startTime.AddMonths(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.CurrentTotalYear:
                            remark.Append("变为当前等级之日起");
                            remark.Append(gradeYearCondition.GetDesc() + "内");
                            startTime = mallCard.CreateTime;
                            if (gradeRecord != null)
                            {
                                startTime = gradeRecord.CreateTime;
                            }
                            //if (gradeYearCondition == GradeYearCondition.ThreeMonth)
                            //{
                            //    endTime = startTime.AddMonths(3);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.SixMonth)
                            //{
                            //    endTime = startTime.AddMonths(6);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.NineMonth)
                            //{
                            //    endTime = startTime.AddMonths(9);
                            //}
                            //else
                            //{
                            //    endTime = startTime.AddYears((int)gradeYearCondition);
                            //}
                            //调用周期
                            var cycleCalculateTime = CurrentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                            startTime = cycleCalculateTime.Item1;
                            endTime = cycleCalculateTime.Item2.AddMilliseconds(-1);
                            if (cycleCalculateTime.Item3)
                            {
                                if (gradeRecord == null || (gradeRecord != null && gradeRecord.CardTypeBeforeID == 0))
                                {
                                    startTime = startTime.AddDays(-30);
                                }
                            }
                            
                            break;
                        case UpGradeTimeCondition.FiscalYear:
                            remark.Append("本财年");
                            //月初（1号）
                            DateTime currentTime = calculateTime.Date.AddDays(1 - calculateTime.Day);
                            startTime = currentTime.AddMonths(mallCardSetting.FiscalStartMonth - currentTime.Month);
                            if (startTime > calculateTime)
                                startTime = startTime.AddYears(-1);
                            endTime = startTime.AddYears(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.ForThreeMonth:
                            remark.Append("连续三个月");
                            if (cons != null)
                                calculateTime = cons.TradeTime.Value;
                            startTime = calculateTime.Date.AddDays(1 - calculateTime.Day);
                            startTime = startTime.AddMonths(-2);
                            endTime = startTime.AddMonths(3).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOne180Days:
                            remark.Append("最近180天");
                            if (cons != null)
                                calculateTime = cons.TradeTime.Value;
                            startTime = calculateTime.Date.AddDays(-179);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOneNinetyDays:
                            remark.Append("最近90天");
                            if (cons != null)
                                calculateTime = cons.TradeTime.Value;
                            startTime = calculateTime.Date.AddDays(-89);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOneThirtyDays:
                            remark.Append("最近30天");
                            if (cons != null)
                                calculateTime = cons.TradeTime.Value;
                            startTime = calculateTime.Date.AddDays(-29);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOneYear:
                            remark.Append("最近一年");
                            if (cons != null)
                                calculateTime = cons.TradeTime.Value;
                            startTime = calculateTime.Date.AddYears(-1);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.TotalYear:
                            remark.Append("办卡之日起");
                            remark.Append(gradeYearCondition.GetDesc() + "内");
                            startTime = mallCard.CreateTime;
                            //if (gradeYearCondition == GradeYearCondition.ThreeMonth)
                            //{
                            //    endTime = startTime.AddMonths(3);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.SixMonth)
                            //{
                            //    endTime = startTime.AddMonths(6);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.NineMonth)
                            //{
                            //    endTime = startTime.AddMonths(9);
                            //}
                            //else
                            //{
                            //    endTime = startTime.AddYears((int)gradeYearCondition);
                            //}
                            //调用周期
                            var cycleCalculateTime2 = CurrentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                            startTime = cycleCalculateTime2.Item1;
                            endTime = cycleCalculateTime2.Item2.AddMilliseconds(-1);
                            if (cycleCalculateTime2.Item3)
                            {
                                if (gradeRecord == null || (gradeRecord != null && gradeRecord.CardTypeBeforeID == 0))
                                {
                                    startTime = startTime.AddDays(-30);
                                }
                            }
                            
                            break;
                        default:
                            break;
                    }

                    var consBonusHistoryList = new List<ConsBonusHistory>();
                    //当前有明确等级时&&变更为当前等级的时间大于正常的统计开始时间
                    if (CurrentMemberCardConfigID != -1 && gradeRecord != null && gradeRecord.CreateTime > startTime)
                    {
                        if ((upGradeTimeCondition == UpGradeTimeCondition.CurrentTotalYear || upGradeTimeCondition == UpGradeTimeCondition.TotalYear) && gradeRecord.CardTypeBeforeID == 0)
                        {
                            //获取会员消费积分历史
                            consBonusHistoryList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= createEndTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount, t.TradeTime });
                        }
                        else
                        {
                            if (upGradeTimeCondition == UpGradeTimeCondition.FiscalYear)
                            {
                                consBonusHistoryList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= createEndTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount, t.TradeTime });
                            }
                            else
                            {
                                //startTime = gradeRecord.CreateTime;

                                //获取会员消费积分历史
                                consBonusHistoryList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime > gradeRecord.CreateTime && t.CreateTime <= createEndTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount, t.TradeTime });
                            }
                        }
                    }
                    else
                    {
                        //获取会员消费积分历史
                        consBonusHistoryList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= createEndTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount, t.TradeTime });
                    }
                    remark.Append("消费金额大于等于");
                    remark.Append(ConditionValue);
                    //根据消费时间二次筛选数据
                    if (consBonusHistoryList != null && consBonusHistoryList.Count > 0)
                        consBonusHistoryList = consBonusHistoryList.Where(t => t.TradeTime >= startTime && t.TradeTime <= endTime).ToList();

                    var amountTotal =Convert.ToDouble(consBonusHistoryList != null && consBonusHistoryList.Count() > 0 ? consBonusHistoryList.Sum(t => (decimal)t.RealAmount) : 0);

                    model.TotalNumber = amountTotal;
                    if (!isTriggerUp)
                        return model;

                    var res = await AddMallCardUpDe(gradeChangeRuleID,remark.ToString(),mallID, userID, mallCard, amountTotal, ConditionValue, PositionMemberCardConfigID, isRecalculate, islast, islastRule, consumeCreateTime, consumeBonusID,gradeRecoreList);
                    if (res != null)
                    {
                        model.IsUp = res.IsUp;
                        model.CardTypeBefore = res.CardTypeBefore;
                        model.CardTypeAfter = res.CardTypeAfter;
                    }
                }
            }

            return model;
        }

        /// <summary>
        /// 会员卡条件升级运算（积分）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="CurrentMemberCardConfigID">当前等级ID或不限</param>
        /// <param name="PositionMemberCardConfigID">目标等级ID</param>
        /// <param name="gradeChangeRuleID">升降级规则ID</param>
        /// <param name="upGradeTimeCondition">升级时间条件</param>
        /// <param name="gradeYearCondition">升级时间年条件</param>
        /// <param name="upGradeCondition">升级类型（消费|积分）</param>
        /// <param name="ConditionValue">条件值</param>
        /// <param name="isTriggerUp">是否执行升级操作</param>
        /// <param name="mallCard">会员信息</param>
        /// <param name="orderTime">订单时间（消费|积分创建时间）</param>
        /// <param name="calculateTime">计算时间</param>
        /// <param name="isRecalculate">是否是重算</param>
        /// <param name="islast">是否是最后一条消费或积分</param>
        /// <param name="islastRule">是否是最后一条规则</param>
        /// <param name="consumeCreateTime">消费或积分创建时间</param>
        /// <param name="consumeBonusID">消费积分ID</param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> MallCardUpByBonus(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, UpGradeTimeCondition upGradeTimeCondition, GradeYearCondition gradeYearCondition, UpGradeCondition upGradeCondition, double ConditionValue, bool isTriggerUp, MallCard mallCard, DateTime orderTime, DateTime calculateTime, bool isRecalculate = false, bool islast = false, bool islastRule = false, DateTime? consumeCreateTime = null, long? consumeBonusID = null, List<GradeRecord> gradeRecoreList = null)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            if (mallCard == null)
            {
                //获取会员卡
                mallCard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            }

            if (mallCard != null)
            {
                var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
                if (mallCardSetting != null)
                {
                    StringBuilder remark = new StringBuilder();
                    DateTime startTime = orderTime;
                    DateTime createEndTime = orderTime;
                    DateTime endTime = orderTime;
                    GradeRecord gradeRecord = null;
                    if (isRecalculate)
                    {
                        gradeRecord = gradeRecoreList.LastOrDefault();
                    }
                    else 
                    {
                        gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value, orderTime);
                    }
                    //GradeRecord gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value, orderTime);
                    //gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallCard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    var bonus = await bonusHistoryUserRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CalculateTime > calculateTime && t.RealBonus >= 0, sortExp: t => t.CalculateTime, sortType: SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    switch (upGradeTimeCondition)
                    {
                        case UpGradeTimeCondition.AllTime:
                            remark.Append("无时间条件范围");
                            startTime = mallCard.CreateTime;
                            var minBonus = await bonusHistoryUserRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID, sortExp: t => t.CalculateTime, sortType: SortType.Ascending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            if (minBonus != null && minBonus.CalculateTime < mallCard.CreateTime)
                                startTime = minBonus.CalculateTime;
                            endTime = orderTime;
                            break;
                        case UpGradeTimeCondition.CurrentDay:
                            remark.Append("当天");
                            startTime = calculateTime.Date;
                            endTime = startTime.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.CurrentMonth:
                            remark.Append("当月");
                            startTime = calculateTime.Date.AddDays(1 - calculateTime.Date.Day);
                            endTime = startTime.AddMonths(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.CurrentTotalYear:
                            remark.Append("变为当前等级之日起");
                            remark.Append(gradeYearCondition.GetDesc() + "内");
                            startTime = mallCard.CreateTime;
                            if (gradeRecord != null)
                            {
                                startTime = gradeRecord.CreateTime;
                            }
                            //if (gradeYearCondition == GradeYearCondition.ThreeMonth)
                            //{
                            //    endTime = startTime.AddMonths(3);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.SixMonth)
                            //{
                            //    endTime = startTime.AddMonths(6);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.NineMonth)
                            //{
                            //    endTime = startTime.AddMonths(9);
                            //}
                            //else
                            //{
                            //    endTime = startTime.AddYears((int)gradeYearCondition);
                            //}

                            //调用周期
                            var cycleCalculateTime = CurrentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                            startTime = cycleCalculateTime.Item1;
                            endTime = cycleCalculateTime.Item2.AddMilliseconds(-1);
                            if (cycleCalculateTime.Item3)
                            {
                                if (gradeRecord == null || (gradeRecord != null && gradeRecord.CardTypeBeforeID == 0))
                                {
                                    startTime = startTime.AddDays(-30);
                                }
                            }                            
                            break;
                        case UpGradeTimeCondition.FiscalYear:
                            remark.Append("本财年");
                            //月初（1号）
                            DateTime currentTime = calculateTime.Date.AddDays(1 - calculateTime.Day);
                            startTime = currentTime.AddMonths(mallCardSetting.FiscalStartMonth - currentTime.Month);
                            if (startTime > calculateTime)
                                startTime = startTime.AddYears(-1);
                            endTime = startTime.AddYears(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.ForThreeMonth:
                            remark.Append("连续三个月");
                            if (bonus != null)
                                calculateTime = bonus.CalculateTime;
                            startTime = calculateTime.Date.AddDays(1 - calculateTime.Day);
                            startTime = startTime.AddMonths(-2);
                            endTime = startTime.AddMonths(3).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOne180Days:
                            remark.Append("最近180天");
                            if (bonus != null)
                                calculateTime = bonus.CalculateTime;
                            startTime = calculateTime.Date.AddDays(-179);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOneNinetyDays:
                            remark.Append("最近90天");
                            if (bonus != null)
                                calculateTime = bonus.CalculateTime;
                            startTime = calculateTime.Date.AddDays(-89);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOneThirtyDays:
                            remark.Append("最近30天");
                            if (bonus != null)
                                calculateTime = bonus.CalculateTime;
                            startTime = calculateTime.Date.AddDays(-29);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.RecentlyOneYear:
                            remark.Append("最近一年");
                            if (bonus != null)
                                calculateTime = bonus.CalculateTime;
                            startTime = calculateTime.Date.AddYears(-1);
                            endTime = calculateTime.Date.AddDays(1).AddMilliseconds(-1);
                            break;
                        case UpGradeTimeCondition.TotalYear:
                            remark.Append("办卡之日起");
                            remark.Append(gradeYearCondition.GetDesc() + "内");
                            startTime = mallCard.CreateTime;
                            //if (gradeYearCondition == GradeYearCondition.ThreeMonth)
                            //{
                            //    endTime = startTime.AddMonths(3);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.SixMonth)
                            //{
                            //    endTime = startTime.AddMonths(6);
                            //}
                            //else if (gradeYearCondition == GradeYearCondition.NineMonth)
                            //{
                            //    endTime = startTime.AddMonths(9);
                            //}
                            //else
                            //{
                            //    endTime = startTime.AddYears((int)gradeYearCondition);
                            //}
                            //调用周期
                            var cycleCalculateTime2 = CurrentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                            startTime = cycleCalculateTime2.Item1;
                            endTime = cycleCalculateTime2.Item2.AddMilliseconds(-1);
                            if (cycleCalculateTime2.Item3)
                            {
                                if (gradeRecord == null || (gradeRecord != null && gradeRecord.CardTypeBeforeID == 0))
                                {
                                    startTime = startTime.AddDays(-30);
                                }
                            }
                            
                            break;
                        default:
                            break;
                    }
                    remark.Append("获得积分值大于等于");
                    remark.Append(ConditionValue);

                    var bonusHistoryList = new List<BonusHistoryUser>();
                    //当前有明确等级时&&变更为当前等级的时间大于正常的统计开始时间
                    if (CurrentMemberCardConfigID != -1 && gradeRecord != null && gradeRecord.CreateTime > startTime)
                    {
                        if ((upGradeTimeCondition == UpGradeTimeCondition.CurrentTotalYear || upGradeTimeCondition == UpGradeTimeCondition.TotalYear) && gradeRecord.CardTypeBeforeID == 0)
                        {
                            bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= createEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus, t.CalculateTime });
                        }
                        else
                        {
                            if (upGradeTimeCondition == UpGradeTimeCondition.FiscalYear)
                            {
                                bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= createEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus, t.CalculateTime });
                            }
                            else
                            {
                                //startTime = gradeRecord.CreateTime;
                                //获取会员积分变更历史
                                bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime > gradeRecord.CreateTime && t.CreateTime <= createEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus, t.CalculateTime });
                            }
                        }
                    }
                    else
                    {
                        //获取会员积分变更历史
                        bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= createEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus, t.CalculateTime });
                    }

                    //根据计算时间二次筛选数据
                    if (bonusHistoryList != null && bonusHistoryList.Count > 0)
                        bonusHistoryList = bonusHistoryList.Where(t => t.CalculateTime >= startTime && t.CalculateTime <= endTime).ToList();

                    var bonusTotal =Convert.ToDouble(bonusHistoryList != null && bonusHistoryList.Count() > 0 ? bonusHistoryList.Sum(t =>(decimal) t.RealBonus) : 0);

                    model.TotalNumber = bonusTotal;
                    if (!isTriggerUp)
                        return model;

                    var res = await AddMallCardUpDe(gradeChangeRuleID,remark.ToString(),mallID, userID, mallCard, bonusTotal, ConditionValue, PositionMemberCardConfigID, isRecalculate, islast, islastRule, consumeCreateTime, consumeBonusID,gradeRecoreList);
                    if (res != null)
                    {
                        model.IsUp = res.IsUp;
                        model.CardTypeBefore = res.CardTypeBefore;
                        model.CardTypeAfter = res.CardTypeAfter;
                    }
                }
            }

            return model;
        }

        #region 计算周期-变更为当前之日起....

        /// <summary>
        /// 计算周期-变更为当前之日起....
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="gradeYearCondition"></param>
        /// <param name="calculateTime"></param>
        /// <returns></returns>
        private static Tuple<DateTime, DateTime, bool> CurrentTotalCycleCalculate(DateTime startTime, GradeYearCondition gradeYearCondition, DateTime calculateTime)
        {
            DateTime benginTime = startTime;
            DateTime endTime;

            int addMonth = ToGradeYearConditionAddMonth(gradeYearCondition);
            endTime = benginTime.AddMonths(addMonth);
            bool isPutItBach = true;
            //当开始时间（升降级时间）大于 计算时间的时候
            if (benginTime > calculateTime)
            {
                return Tuple.Create<DateTime, DateTime, bool>(benginTime, endTime, isPutItBach);
            }
            else
            {
                while (true)
                {
                    if (calculateTime >= benginTime && calculateTime < endTime)
                    {
                        break;
                    }
                    benginTime = benginTime.AddMonths(addMonth);
                    endTime = benginTime.AddMonths(addMonth);
                    isPutItBach = false;
                }

                return Tuple.Create<DateTime, DateTime, bool>(benginTime, endTime, isPutItBach);
            }
        }

        #endregion

        #region 根据升级时间条件返回月数

        /// <summary>
        /// 根据升级时间条件返回月数
        /// </summary>
        /// <param name="gradeYearCondition"></param>
        /// <returns></returns>
        private static int ToGradeYearConditionAddMonth(GradeYearCondition gradeYearCondition)
        {
            if (gradeYearCondition == GradeYearCondition.ThreeMonth)
            {
                return 3;
            }
            else if (gradeYearCondition == GradeYearCondition.SixMonth)
            {
                return 6;
            }
            else if (gradeYearCondition == GradeYearCondition.NineMonth)
            {
                return 9;
            }
            else
            {
                return (int)gradeYearCondition * 12;
            }
        }

        #endregion
    }
}
