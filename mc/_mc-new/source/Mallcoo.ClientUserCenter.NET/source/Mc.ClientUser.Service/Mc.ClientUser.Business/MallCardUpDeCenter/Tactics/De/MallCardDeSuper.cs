using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.ClientUser.MQ;
using Mc.CRM.Code;
using Mc.ClientUser.Business.MQPublish;

namespace Mc.ClientUser.Business.MallCardUpDeCenter
{
    public abstract class MallCardDeSuper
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
        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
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
        /// <param name="gradeChangeRuleID">升降级规则ID</param>
        /// <param name="upGradeTimeCondition">降级时间条件</param>
        /// <param name="upGradeCondition">降级条件</param>
        /// <param name="ConditionValue">降级数值</param>
        /// <returns></returns>
        public abstract Task<MallCardUpDeModel> Handling(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID, long gradeChangeRuleID, DeGradeTimeCondition deGradeTimeCondition, GradeYearCondition gradeYearCondition, DeGradeCondition deGradeCondition, double ConditionValue, Mc.ClientUser.Entity.MallCard mallCard);

        /// <summary>
        /// 修改会员卡信息并添加降级记录
        /// </summary>
        /// <param name="mallcard"></param>
        /// <param name="memberCardConfig"></param>
        /// <returns></returns>
        public static async Task<GradeRecord> AddDeGradeRecord(long gradeChangeRuleID, string remark, Mc.ClientUser.Entity.MallCard mallcard, MemberCardConfig memberCardConfig)
        {
            //生成降级记录
            var graderecord = new GradeRecord()
            {
                CardNo = mallcard.CardNo,
                CardTypeBeforeID = mallcard.CardTypeID.Value,
                CardTypeAfterID = memberCardConfig.ID,
                MallCardID = mallcard.ID,
                MallID = mallcard.MallID,
                TriggerMallID=mallcard.MallID,
                Mobile = mallcard.Mobile,
                UserID = mallcard.UID,
                TitleAfter = memberCardConfig.Title,
                TitleBefore = mallcard.CardTitle,
                GradeType = GradeType.Degrade,
                Bonus = mallcard.TotalBonus,
                GradeChangeRuleID = gradeChangeRuleID,
                Remark = remark,
                GradeChangeType = GradeChangeType.AutoGrade
            };
            //降级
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


                //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });

                //if (projectconfig != null && projectconfig.IsGroupMember)
                if (listMallIdList != null && listMallIdList.Count > 1)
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
                                //.Set("CardLevel", memberCardConfig.CardLevel)
                                .Set("UpdateTime", DateTime.Now);
                            await mallCardRepo.FindOneAndUpdateAsync(t => t.MallID == mid && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                        }
                    }
                }
                else
                {
                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);
                }
            }

            //await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);
            await gradeRecordRepo.InsertAsync(graderecord);

            //等级变更事件埋点
            try
            {
                ClientUser.MQ.Model.MQGradeChange mqGrade = new ClientUser.MQ.Model.MQGradeChange()
                {
                    EventID = graderecord.ID,
                    MallID = mallcard.MallID,
                    UserID = mallcard.UID,
                    CardNo = mallcard.CardNo,
                    GradeType = GradeType.Degrade,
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

            return graderecord;
        }

        /// <summary>
        /// 会员卡条件降级运算（积分）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="CurrentMemberCardConfigID">当前等级ID或不限</param>
        /// <param name="PositionMemberCardConfigID">目标等级ID</param>
        /// <param name="gradeChangeRuleID">降级规则ID</param>
        /// <param name="deGradeTimeCondition">降级时间条件</param>
        /// <param name="gradeYearCondition">降级时间年条件</param>
        /// <param name="deGradeCondition">降级类型（消费|积分）</param>
        /// <param name="ConditionValue">条件值</param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> MallCardDeByBonus(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID, long gradeChangeRuleID, DeGradeTimeCondition deGradeTimeCondition, GradeYearCondition gradeYearCondition, DeGradeCondition deGradeCondition, double ConditionValue)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            //获取会员卡
            Mc.ClientUser.Entity.MallCard mallCard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (mallCard != null)
            {
                var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
                if (mallCardSetting == null)
                    return model;

                StringBuilder remark = new StringBuilder();
                //当前时间
                var current = DateTime.Now;
                DateTime startTime = mallCard.CreateTime;
                DateTime startTime1 = mallCard.CreateTime;
                DateTime endTime = DateTime.Now;
                //获取变更记录
                GradeRecord gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value);
                //var gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallCard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                switch (deGradeTimeCondition)
                {
                    case DeGradeTimeCondition.CurrentTotalYear:
                        remark.Append("变为当前等级之日起");
                        remark.Append(gradeYearCondition.GetDesc() + "内");
                        if (gradeRecord != null)
                        {
                            startTime = gradeRecord.CreateTime;
                            startTime1 = gradeRecord.CreateTime;
                        }

                        if (gradeYearCondition == GradeYearCondition.ThreeMonth || gradeYearCondition == GradeYearCondition.SixMonth || gradeYearCondition == GradeYearCondition.NineMonth)
                        {
                            //结束时间减去配置天数；算30天以前的数据
                            current = current.AddDays(-MallCardUpDeConfig.restrictDays);
                            //得出月份
                            int montyNumber = gradeYearCondition == GradeYearCondition.ThreeMonth ? 3 : (gradeYearCondition == GradeYearCondition.SixMonth ? 6 : 9);

                            //计算三个月，六个月，九个月为多少天
                            int monthDay = (startTime.AddMonths(montyNumber) - startTime).Days;

                            //当前时间减去积分变更记录的时间得到的天数。
                            int dayNumber = (current - startTime).Days;
                            //判断当天是否为计算的周期内，不在周期内返回
                            if (dayNumber < monthDay || dayNumber % monthDay != 0)
                            {
                                return model;
                            }
                            startTime = startTime.AddDays(dayNumber - monthDay);
                            endTime = startTime.AddDays(monthDay);
                        }
                        else
                        {
                            endTime = startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays);
                            if (endTime > current)
                            {
                                return model;
                            }

                            while (true)
                            {
                                if (endTime.AddYears((int)gradeYearCondition) > current)
                                {
                                    break;
                                }

                                endTime = endTime.AddYears((int)gradeYearCondition);
                            }

                            endTime = endTime.AddDays(-MallCardUpDeConfig.restrictDays);
                            startTime = endTime.AddYears(-(int)gradeYearCondition);

                            #region 注释

                            ////当前年减去 (变更时间+配置年)的年数
                            //var year = current.Year - startTime.AddYears((int)gradeYearCondition).Year;
                            ////计算起始时间
                            //if (year >= 0 && year % ((int)gradeYearCondition) == 0)
                            //{
                            //    //计算倍数
                            //    var multiple = (current.Year - startTime.Year) / ((int)gradeYearCondition);
                            //    //起始时间
                            //    startTime = startTime.AddYears((multiple - 1) * (int)gradeYearCondition);
                            //    if (startTime.Month == 12 && startTime.Day >= 2 && startTime.Day <= 31)
                            //    {
                            //        startTime = Convert.ToDateTime($"{current.Year - 2}-{startTime.Month}-{startTime.Day} {startTime.Hour}:{startTime.Minute}:{startTime.Second}.{startTime.Millisecond}");
                            //    }
                            //}
                            //else
                            //{
                            //    return model;
                            //}

                            ////变更时间+配置年<=当前时间
                            ////if (startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                            //if (startTime1.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                            //{
                            //    return model;
                            //}

                            //endTime = startTime.AddYears((int)gradeYearCondition);

                            #endregion

                        }

                        break;
                    case DeGradeTimeCondition.FiscalYear:
                        remark.Append("本财年");
                        //当前月月初（1号）
                        DateTime currentTime = current.Date.AddDays(1 - current.Day);
                        endTime = currentTime.AddMonths(mallCardSetting.FiscalStartMonth - currentTime.Month).AddMilliseconds(-1);
                        startTime = endTime.AddYears(-1).AddMilliseconds(1);

                        //在本财年内发生的等级变更
                        if (gradeRecord == null || gradeRecord.CreateTime >= startTime)
                        {
                            return model;
                        }
                        break;
                    default:
                        break;
                }
                remark.Append("获得积分值小于");
                remark.Append(ConditionValue);
                //获取会员积分变更历史
                var bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CalculateTime >= startTime && t.CalculateTime <= endTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
                var bonusTotal = (bonusHistoryList != null && bonusHistoryList.Count() > 0 ? bonusHistoryList.Sum(t => t.RealBonus) : 0);

                if (bonusTotal < ConditionValue)
                {
                    var memberCardConfig = await memberCardConfigRepo.GetAsync(PositionMemberCardConfigID);
                    if (memberCardConfig != null)
                    {
                        //生成降级记录
                        var graderecord = await AddDeGradeRecord(gradeChangeRuleID, remark.ToString(), mallCard, memberCardConfig);

                        model.IsUp = true;
                        model.CardTypeBefore = graderecord.TitleBefore;
                        model.CardTypeAfter = graderecord.TitleAfter;

                        // await mallCardUpDeQueueRepo.AddAndUpdateUpDeQueue(mallCard.MallID, mallCard.UID, graderecord.CardTypeAfterID);
                    }
                }
            }

            return model;
        }

        /// <summary>
        /// 会员卡条件降级运算（消费）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="CurrentMemberCardConfigID">当前等级ID或不限</param>
        /// <param name="PositionMemberCardConfigID">目标等级ID</param>
        /// <param name="gradeChangeRuleID">降级规则ID</param>
        /// <param name="deGradeTimeCondition">降级时间条件</param>
        /// <param name="gradeYearCondition">降级时间年条件</param>
        /// <param name="deGradeCondition">降级类型（消费|积分）</param>
        /// <param name="ConditionValue">条件值</param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> MallCardDeByConsume(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID, long gradeChangeRuleID, DeGradeTimeCondition deGradeTimeCondition, GradeYearCondition gradeYearCondition, DeGradeCondition deGradeCondition, double ConditionValue)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            //获取会员卡
            MallCard mallCard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (mallCard != null)
            {
                var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
                if (mallCardSetting == null)
                    return model;

                StringBuilder remark = new StringBuilder();
                //当前时间
                var current = DateTime.Now;
                DateTime startTime = mallCard.CreateTime;
                DateTime startTime1 = mallCard.CreateTime;
                DateTime endTime = DateTime.Now;
                //获取变更记录
                GradeRecord gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value);
                //var gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallCard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                switch (deGradeTimeCondition)
                {
                    case DeGradeTimeCondition.CurrentTotalYear:
                        remark.Append("变为当前等级之日起");
                        remark.Append(gradeYearCondition.GetDesc() + "内");
                        if (gradeRecord != null)
                        {
                            startTime = gradeRecord.CreateTime;
                            startTime1 = gradeRecord.CreateTime;
                        }

                        if (gradeYearCondition == GradeYearCondition.ThreeMonth || gradeYearCondition == GradeYearCondition.SixMonth || gradeYearCondition == GradeYearCondition.NineMonth)
                        {
                            //得到限制天数前的日期。
                            current = current.AddDays(-MallCardUpDeConfig.restrictDays);
                            //得出月份
                            int montyNumber = gradeYearCondition == GradeYearCondition.ThreeMonth ? 3 : (gradeYearCondition == GradeYearCondition.SixMonth ? 6 : 9);

                            //计算三个月，六个月，九个月为多少天
                            int monthDay = (startTime.AddMonths(montyNumber) - startTime).Days;

                            //当前时间减去积分变更记录的时间得到的天数。
                            int dayNumber = (current - startTime).Days;
                            //判断当天是否为计算的周期内，不在周期内返回
                            if (dayNumber < monthDay || dayNumber % monthDay != 0)
                            {
                                return model;
                            }
                            startTime = startTime.AddDays(dayNumber - monthDay);
                            endTime = startTime.AddDays(monthDay);
                        }
                        else
                        {
                            endTime = startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays);
                            if (endTime > current)
                            {
                                return model;
                            }

                            while (true)
                            {
                                if (endTime.AddYears((int)gradeYearCondition) > current)
                                {
                                    break;
                                }

                                endTime = endTime.AddYears((int)gradeYearCondition);
                            }

                            endTime = endTime.AddDays(-MallCardUpDeConfig.restrictDays);
                            startTime = endTime.AddYears(-(int)gradeYearCondition);

                            #region 注释

                            ////当前年减去 (变更时间+配置年)的年数
                            //var year = current.Year - startTime.AddYears((int)gradeYearCondition).Year;
                            ////计算起始时间
                            //if (year >= 0 && year % ((int)gradeYearCondition) == 0)
                            //{
                            //    //计算倍数
                            //    var multiple = (current.Year - startTime.Year) / ((int)gradeYearCondition);
                            //    //起始时间
                            //    startTime = startTime.AddYears((multiple - 1) * (int)gradeYearCondition);
                            //    if (startTime.Month == 12 && startTime.Day >= 2 && startTime.Day <= 31)
                            //    {
                            //        startTime = Convert.ToDateTime($"{current.Year - 2}-{startTime.Month}-{startTime.Day} {startTime.Hour}:{startTime.Minute}:{startTime.Second}.{startTime.Millisecond}");
                            //    }
                            //}
                            //else
                            //{
                            //    return model;
                            //}

                            ////变更时间+配置年<=当前时间
                            ////if (startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                            //if (startTime1.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                            //{
                            //    return model;
                            //}

                            //endTime = startTime.AddYears((int)gradeYearCondition);

                            #endregion
                        }

                        break;
                    case DeGradeTimeCondition.FiscalYear:
                        remark.Append("本财年");
                        //当前月月初（1号）
                        DateTime currentTime = current.Date.AddDays(1 - current.Day);
                        endTime = currentTime.AddMonths(mallCardSetting.FiscalStartMonth - currentTime.Month).AddMilliseconds(-1);
                        startTime = endTime.AddYears(-1).AddMilliseconds(1);

                        //在本财年内发生的等级变更
                        if (gradeRecord == null || gradeRecord.CreateTime >= startTime)
                        {
                            return model;
                        }
                        break;
                    default:
                        break;
                }
                remark.Append("消费金额小于");
                remark.Append(ConditionValue);
                //获取会员消费积分历史
                var consBonusHistoryList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.TradeTime >= startTime && t.TradeTime <= endTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount });
                var amountTotal = (consBonusHistoryList != null && consBonusHistoryList.Count() > 0 ? consBonusHistoryList.Sum(t => t.RealAmount) : 0);

                if (amountTotal < ConditionValue)
                {
                    var memberCardConfig = await memberCardConfigRepo.GetAsync(PositionMemberCardConfigID);
                    if (memberCardConfig != null)
                    {
                        //生成降级记录
                        var graderecord = await AddDeGradeRecord(gradeChangeRuleID, remark.ToString(), mallCard, memberCardConfig);

                        model.IsUp = true;
                        model.CardTypeBefore = graderecord.TitleBefore;
                        model.CardTypeAfter = graderecord.TitleAfter;

                        // await mallCardUpDeQueueRepo.AddAndUpdateUpDeQueue(mallCard.MallID, mallCard.UID, graderecord.CardTypeAfterID);
                    }
                }
            }

            return model;
        }

        /// <summary>
        /// 会员卡条件降级运算（消费次数）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="CurrentMemberCardConfigID">当前等级ID或不限</param>
        /// <param name="PositionMemberCardConfigID">目标等级ID</param>
        /// <param name="gradeChangeRuleID">降级规则ID</param>
        /// <param name="deGradeTimeCondition">降级时间条件</param>
        /// <param name="gradeYearCondition">降级时间年条件</param>
        /// <param name="deGradeCondition">降级类型（消费|积分）</param>
        /// <param name="ConditionValue">条件值</param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> MallCardDeByConsumeTime(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID, long gradeChangeRuleID, DeGradeTimeCondition deGradeTimeCondition, GradeYearCondition gradeYearCondition, DeGradeCondition deGradeCondition, double ConditionValue)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            //获取会员卡
            MallCard mallCard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (mallCard != null)
            {
                var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
                if (mallCardSetting == null)
                    return model;

                StringBuilder remark = new StringBuilder();
                //当前时间
                var current = DateTime.Now;
                DateTime startTime = mallCard.CreateTime;
                DateTime startTime1 = mallCard.CreateTime;
                DateTime endTime = DateTime.Now;
                //获取变更记录
                GradeRecord gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value);
                //var gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallCard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                switch (deGradeTimeCondition)
                {
                    case DeGradeTimeCondition.CurrentTotalYear:
                        remark.Append("变为当前等级之日起");
                        remark.Append(gradeYearCondition.GetDesc() + "内");
                        if (gradeRecord != null)
                        {
                            startTime = gradeRecord.CreateTime;
                            startTime1 = gradeRecord.CreateTime;
                        }

                        if (gradeYearCondition == GradeYearCondition.ThreeMonth || gradeYearCondition == GradeYearCondition.SixMonth || gradeYearCondition == GradeYearCondition.NineMonth)
                        {
                            //得到限制天数前的日期。
                            current = current.AddDays(-MallCardUpDeConfig.restrictDays);
                            //得出月份
                            int montyNumber = gradeYearCondition == GradeYearCondition.ThreeMonth ? 3 : (gradeYearCondition == GradeYearCondition.SixMonth ? 6 : 9);

                            //计算三个月，六个月，九个月为多少天
                            int monthDay = (startTime.AddMonths(montyNumber) - startTime).Days;

                            //当前时间减去积分变更记录的时间得到的天数。
                            int dayNumber = (current - startTime).Days;
                            //判断当天是否为计算的周期内，不在周期内返回
                            if (dayNumber < monthDay || dayNumber % monthDay != 0)
                            {
                                return model;
                            }
                            startTime = startTime.AddDays(dayNumber - monthDay);
                            endTime = startTime.AddDays(monthDay);
                        }
                        else
                        {
                            endTime = startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays);
                            if (endTime > current)
                            {
                                return model;
                            }

                            while (true)
                            {
                                if (endTime.AddYears((int)gradeYearCondition) > current)
                                {
                                    break;
                                }

                                endTime = endTime.AddYears((int)gradeYearCondition);
                            }

                            endTime = endTime.AddDays(-MallCardUpDeConfig.restrictDays);
                            startTime = endTime.AddYears(-(int)gradeYearCondition);

                            #region 注释

                            ////当前年减去 (变更时间+配置年)的年数
                            //var year = current.Year - startTime.AddYears((int)gradeYearCondition).Year;
                            ////计算起始时间
                            //if (year >= 0 && year % ((int)gradeYearCondition) == 0)
                            //{
                            //    //计算倍数
                            //    var multiple = (current.Year - startTime.Year) / ((int)gradeYearCondition);
                            //    //起始时间
                            //    startTime = startTime.AddYears((multiple - 1) * (int)gradeYearCondition);
                            //    if (startTime.Month == 12 && startTime.Day >= 2 && startTime.Day <= 31)
                            //    {
                            //        startTime = Convert.ToDateTime($"{current.Year - 2}-{startTime.Month}-{startTime.Day} {startTime.Hour}:{startTime.Minute}:{startTime.Second}.{startTime.Millisecond}");
                            //    }
                            //}
                            //else
                            //{
                            //    return model;
                            //}

                            ////变更时间+配置年<=当前时间
                            ////if (startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                            //if (startTime1.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                            //{
                            //    return model;
                            //}

                            //endTime = startTime.AddYears((int)gradeYearCondition);

                            #endregion
                        }

                        break;
                    case DeGradeTimeCondition.FiscalYear:
                        remark.Append("本财年");
                        //当前月月初（1号）
                        DateTime currentTime = current.Date.AddDays(1 - current.Day);
                        endTime = currentTime.AddMonths(mallCardSetting.FiscalStartMonth - currentTime.Month).AddMilliseconds(-1);
                        startTime = endTime.AddYears(-1).AddMilliseconds(1);

                        //在本财年内发生的等级变更
                        if (gradeRecord == null || gradeRecord.CreateTime >= startTime)
                        {
                            return model;
                        }
                        break;
                    default:
                        break;
                }
                remark.Append("消费次数小于");
                remark.Append(ConditionValue);
                //获取会员消费积分历史总条数

                var amountTotalCount = await consBonusHistoryRepo.CountAsync(t => t.UserID == userID && t.MallID == mallID && t.TradeTime >= startTime && t.TradeTime <= endTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);


                if (amountTotalCount < ConditionValue)
                {
                    var memberCardConfig = await memberCardConfigRepo.GetAsync(PositionMemberCardConfigID);
                    if (memberCardConfig != null)
                    {
                        //生成降级记录
                        var graderecord = await AddDeGradeRecord(gradeChangeRuleID, remark.ToString(), mallCard, memberCardConfig);

                        model.IsUp = true;
                        model.CardTypeBefore = graderecord.TitleBefore;
                        model.CardTypeAfter = graderecord.TitleAfter;

                        // await mallCardUpDeQueueRepo.AddAndUpdateUpDeQueue(mallCard.MallID, mallCard.UID, graderecord.CardTypeAfterID);
                    }
                }
            }

            return model;
        }
    }
}
