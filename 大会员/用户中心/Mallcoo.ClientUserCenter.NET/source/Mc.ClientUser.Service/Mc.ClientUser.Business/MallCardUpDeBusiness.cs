using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public static class MallCardUpDeBusiness
    {
        #region 仓储
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
            }
        }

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

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static UserConsumeStaticByMonthRepo userConsumeStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserConsumeStaticByMonthRepo>();

            }
        }
        /// <summary>
        /// 卡等级数据同步时间
        /// </summary>
        private static DateTime degreeUpdateTime = DateTime.Now;
        /// <summary>
        /// 卡等级数据，每天更新一次
        /// </summary>
        private static Dictionary<long, int> MemberCardConfigDegree = new Dictionary<long, int>();

        #endregion

        public static async Task<GradeChangeRuleV2> MallCardUP(long mallID, long userID)
        {
            GradeChangeRuleV2 model = new GradeChangeRuleV2();
            //首次执行时填充卡等级数据
            if (MemberCardConfigDegree.Count <= 0)
            {
                var list = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.CardLevel });
                if (list != null && list.Count > 0)
                {
                    list.ForEach(t => MemberCardConfigDegree.Add(t.ID, (int)t.CardLevel));
                }
            }
            //超过一天时重新填充
            if (degreeUpdateTime.AddDays(1).Date <= DateTime.Now)
            {
                MemberCardConfigDegree.Clear();
                var list = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.CardLevel });
                if (list != null && list.Count > 0)
                {
                    list.ForEach(t => MemberCardConfigDegree.Add(t.ID, (int)t.CardLevel));
                }
                degreeUpdateTime = DateTime.Now;
            }
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallcardsetting != null)
            {
                if (mallcardsetting.IsThirdCRM || !mallcardsetting.IsCardAutoUpgrade)
                {
                    return model;
                }
            }
            var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

            if (mallcard != null)
            {
                var gradechangerulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == mallID && t.GradeType == GradeType.Upgrade && (t.CurrentMemberCardConfigID == mallcard.CardTypeID.Value || t.CurrentMemberCardConfigID == -1) && t.Status == Mall.Enum.Status.Normal);
                List<gradeChangeRuleSort> sortList = new List<gradeChangeRuleSort>();


                if (gradechangerulelist != null && gradechangerulelist.Count > 0)
                {
                    foreach (var gr in gradechangerulelist)
                    {

                        if (gr.CurrentMemberCardConfigID != -1 && gr.CurrentMemberCardConfigID >= gr.PositionMemberCardConfigID)
                        {
                            continue;
                        }

                        int currentcardlevel = 0;
                        if (MemberCardConfigDegree.Keys.Contains(gr.CurrentMemberCardConfigID))
                        {
                            currentcardlevel = MemberCardConfigDegree[gr.CurrentMemberCardConfigID];
                        }

                        int positioncardlevel = 0;
                        if (MemberCardConfigDegree.Keys.Contains(gr.PositionMemberCardConfigID))
                        {
                            positioncardlevel = MemberCardConfigDegree[gr.PositionMemberCardConfigID];
                        }
                        if (positioncardlevel == 0)
                        {
                            continue;
                        }
                        sortList.Add(new gradeChangeRuleSort
                        {
                            RuleID = gr.ID,
                            CurrentMemberCardConfigID = gr.CurrentMemberCardConfigID,
                            PositionMemberCardConfigID = gr.PositionMemberCardConfigID,
                            CurrentCardLevel = currentcardlevel,
                            PositionCardLevel = positioncardlevel
                        });
                    }
                };
                //优先计算目标等级高的规则
                sortList.Sort((a, b) => { return b.PositionCardLevel.CompareTo(a.PositionCardLevel); });

                foreach (var s in sortList)
                {
                    if (!MemberCardConfigDegree.Keys.Contains(mallcard.CardTypeID.Value))
                    {
                        continue;
                    }
                    if (MemberCardConfigDegree[mallcard.CardTypeID.Value] >= s.PositionCardLevel)
                    {
                        continue;
                    }

                    var gradechangerule = gradechangerulelist.FirstOrDefault(t => t.ID == s.RuleID);
                    return gradechangerule;
                }
            }
            return model;
        }

        private class gradeChangeRuleSort
        {
            public long RuleID { get; set; }
            /// <summary>
            /// 当前卡类型
            /// </summary>
            public long CurrentMemberCardConfigID { get; set; }
            /// <summary>
            /// 当前卡等级
            /// </summary>

            public int CurrentCardLevel { get; set; }

            /// <summary>
            /// 目标卡类型
            /// </summary>
            public long PositionMemberCardConfigID { get; set; }
            /// <summary>
            ///目标卡等级
            /// </summary>
            public int PositionCardLevel { get; set; }


        }

        #region 根据不同时间段查询用户积分

        /// <summary>
        /// 查询用户变更月的积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="startTime">变更时间</param>
        /// <returns></returns>
        public static async Task<double> ChangeMonthTotalBonus(long mallID, long userID, DateTime startTime,DateTime orderTime)
        {
            //月初（1号）
            DateTime currentDate = orderTime.Date.AddDays(1 - orderTime.Day);
            DateTime endTime = startTime.Date.AddDays(1 - startTime.Day).AddMonths(1).AddMilliseconds(-1);

            if (startTime.Date.AddDays(1 - startTime.Day) >= currentDate)
                endTime = orderTime;

            var bhList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime > startTime && t.CreateTime <= endTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
            double bonusTotal = (bhList != null && bhList.Count > 0 ? bhList.Sum(t => t.RealBonus) : 0);

            return bonusTotal;
        }

        /// <summary>
        /// 查询用户月度积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="changeTime">变更时间</param>
        /// <param name="upGradeTimeCondition">升级时间条件</param>
        /// <param name="fiscalEndTime">财年结束时间</param>
        /// <param name="totalYearEndTime">开卡后多少年的结束时间</param>
        /// <param name="gradeYear">年</param>
        /// <returns></returns>
        public static async Task<double> monthTotalBonus(long mallID, long userID, DateTime changeTime,DateTime orderTime, UpGradeTimeCondition upGradeTimeCondition,DateTime? fiscalEndTime,DateTime? totalYearEndTime, int gradeYear)
        {
            //月初（1号）
            DateTime currentDate = orderTime.Date.AddDays(1 - orderTime.Day);
            DateTime startTime = changeTime.Date.AddDays(1 - changeTime.Day).AddMonths(1);
            DateTime endTime= currentDate.AddMonths(-1).AddMilliseconds(-1); 
            //根据升级时间条件获取月度结束时间
            switch (upGradeTimeCondition)
            {
                case UpGradeTimeCondition.AllTime:
                    //endTime = currentDate.AddMonths(-1).AddMilliseconds(-1);
                    break;
                case UpGradeTimeCondition.CurrentTotalYear:
                    if (changeTime.Date.AddYears(gradeYear).AddDays(1 - changeTime.Day) <= currentDate)                    
                        endTime = changeTime.Date.AddYears(gradeYear).AddDays(1 - changeTime.Day).AddMonths(-1).AddMilliseconds(-1);                    
                    break;
                case UpGradeTimeCondition.FiscalYear:
                    if(fiscalEndTime.Value.AddDays(1-fiscalEndTime.Value.Day)<=currentDate)
                        endTime = fiscalEndTime.Value;

                    break;
                case UpGradeTimeCondition.ForThreeMonth:
                    //endTime = currentDate.AddMonths(-1).AddMilliseconds(-1);
                    break;
                case UpGradeTimeCondition.RecentlyOneYear:
                    //endTime = currentDate.AddMonths(-1).AddMilliseconds(-1);
                    break;
                case UpGradeTimeCondition.TotalYear:
                    if(totalYearEndTime.Value.AddDays(1-totalYearEndTime.Value.Day)<=currentDate)
                        endTime = totalYearEndTime.Value;
                    break;
            }

            //获取会员积分月度统计
            var userBonusStaticByMonthList = await userBonusStaticByMonthRepo.GetListAsync(t => t.MallID == mallID && t.UserID == userID && t.StaticMonth >= startTime && t.StaticMonth < endTime && t.TotalBonus > 0, includeFieldExp: t => new { t.TotalBonus });
            double bonusTotal = (userBonusStaticByMonthList != null && userBonusStaticByMonthList.Count > 0 ? userBonusStaticByMonthList.Sum(t => t.TotalBonus) : 0);
            return bonusTotal;
        }

        /// <summary>
        /// 查询用户最后一个月的积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="changeTiem">变更时间</param>
        /// <param name="upGradeTimeCondition">升级时间条件</param>
        /// <param name="fiscalEndTime">财年结束时间</param>
        /// <param name="totalYearEndTime">开卡后多少年的结束时间</param>
        /// <param name="gradeYear">年</param>
        /// <returns></returns>
        public static async Task<double> LastMonthTotalBonus(long mallID, long userID, DateTime changeTiem,DateTime orderTime, UpGradeTimeCondition upGradeTimeCondition, DateTime? fiscalEndTime, DateTime? totalYearEndTime, int gradeYear)
        {
            //月初（1号）
            DateTime currentStartTime = orderTime.Date.AddDays(1 - orderTime.Day);
            DateTime lastStartTime=changeTiem;
            DateTime endTime = orderTime;

            //根据升级条件获取结束时间
            switch (upGradeTimeCondition)
            {
                case UpGradeTimeCondition.AllTime:
                    //endTime = currentTime;
                    break;
                case UpGradeTimeCondition.CurrentTotalYear:
                    endTime = changeTiem.AddYears(gradeYear);
                    break;
                case UpGradeTimeCondition.FiscalYear:
                    endTime = fiscalEndTime.Value;
                    break;
                case UpGradeTimeCondition.ForThreeMonth:
                    //endTime = currentTime;
                    break;
                case UpGradeTimeCondition.RecentlyOneYear:
                    //endTime = currentTime;
                    break;
                case UpGradeTimeCondition.TotalYear:
                    endTime = totalYearEndTime.Value;
                    break;
            }

            //获取最后一个月的结束时间
            DateTime lastEndTime = endTime.AddDays(1 - endTime.Day) < currentStartTime ? endTime : orderTime;

            var bhList = new List<BonusHistoryUser>();
            //获取最后一个月加上个月积分
            if (lastEndTime.Date.AddDays(1 - lastEndTime.Day).AddMonths(-1) > changeTiem.AddDays(1 - changeTiem.Day))
            {
                lastStartTime = lastEndTime.Date.AddDays(1 - lastEndTime.Day).AddMonths(-1);
                bhList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= lastStartTime && t.CreateTime <= lastEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
            }
            //获取最后一个月积分
            else if (lastEndTime.Date.AddDays(1 - lastEndTime.Day).AddMonths(-1) == changeTiem.AddDays(1 - changeTiem.Day))
            {
                lastStartTime = lastEndTime.Date.AddDays(1 - lastEndTime.Day);
                bhList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= lastStartTime && t.CreateTime <= lastEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
            }

            double bonusTotal = (bhList != null && bhList.Count > 0 ? bhList.Sum(t => t.RealBonus) : 0);
            return bonusTotal;
        }

        #endregion

        #region 根据不同时间段查询用户消费

        /// <summary>
        /// 查询用户变更月的消费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="startTime">变更时间</param>
        /// <returns></returns>
        public static async Task<double> ChangeMonthTotalConsume(long mallID, long userID, DateTime startTime,DateTime orderTime)
        {
            //月初（1号）
            DateTime currentDate = orderTime.Date.AddDays(1 - orderTime.Day);
            DateTime endTime = startTime.Date.AddDays(1 - startTime.Day).AddMonths(1).AddMilliseconds(-1);

            if (startTime.Date.AddDays(1 - startTime.Day) >= currentDate)
                endTime = orderTime;

            var bhList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime > startTime && t.CreateTime <= endTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount });
            double amountTotal = (bhList != null && bhList.Count > 0 ? bhList.Sum(t => t.RealAmount) : 0);
            return amountTotal;
        }

        /// <summary>
        /// 查询用户月度消费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="changeTime">变更时间</param>
        /// <param name="upGradeTimeCondition">升级时间条件</param>
        /// <param name="fiscalEndTime">财年结束时间</param>
        /// <param name="totalYearEndTime">开卡后多少年的结束时间</param>
        /// <param name="gradeYear">年</param>
        /// <returns></returns>
        public static async Task<double> monthTotalConsume(long mallID, long userID, DateTime changeTime, DateTime orderTime, UpGradeTimeCondition upGradeTimeCondition, DateTime? fiscalEndTime, DateTime? totalYearEndTime, int gradeYear)
        {
            //月初（1号）
            DateTime currentDate = orderTime.Date.AddDays(1 - orderTime.Day);
            DateTime startTime = changeTime.Date.AddDays(1 - changeTime.Day).AddMonths(1);
            DateTime endTime = currentDate.AddMonths(-1).AddMilliseconds(-1);
            //根据升级时间条件获取月度结束时间
            switch (upGradeTimeCondition)
            {
                case UpGradeTimeCondition.AllTime:
                    //endTime = currentDate.AddMonths(-1).AddMilliseconds(-1);
                    break;
                case UpGradeTimeCondition.CurrentTotalYear:
                    if (changeTime.Date.AddYears(gradeYear).AddDays(1 - changeTime.Day) <= currentDate)                    
                        endTime = changeTime.Date.AddYears(gradeYear).AddDays(1 - changeTime.Day).AddMonths(-1).AddMilliseconds(-1);                    
                    break;
                case UpGradeTimeCondition.FiscalYear:
                    if(fiscalEndTime.Value.AddDays(1-fiscalEndTime.Value.Day)<=currentDate)
                        endTime = fiscalEndTime.Value;
                    break;
                case UpGradeTimeCondition.ForThreeMonth:
                    //endTime = currentDate.AddMonths(-1).AddMilliseconds(-1);
                    break;
                case UpGradeTimeCondition.RecentlyOneYear:
                    //endTime = currentDate.AddMonths(-1).AddMilliseconds(-1);
                    break;
                case UpGradeTimeCondition.TotalYear:
                    if(totalYearEndTime.Value.AddDays(1-totalYearEndTime.Value.Day)<=currentDate)
                        endTime = totalYearEndTime.Value;
                    break;
            }

            //获取会员积分月度统计
            var userConsumeStaticByMonthList = await userConsumeStaticByMonthRepo.GetListAsync(t => t.MallID == mallID && t.UserID == userID && t.StaticMonth >= startTime && t.StaticMonth < endTime && t.TotalBonus > 0, includeFieldExp: t => new { t.TotalBonus });
            double amountTotal = (userConsumeStaticByMonthList != null && userConsumeStaticByMonthList.Count > 0 ? userConsumeStaticByMonthList.Sum(t => t.TotalBonus) : 0);
            return amountTotal;
        }

        /// <summary>
        /// 查询用户最后一个月的消费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="changeTiem">变更时间</param>
        /// <param name="upGradeTimeCondition">升级时间条件</param>
        /// <param name="fiscalEndTime">财年结束时间</param>
        /// <param name="totalYearEndTime">开卡后多少年的结束时间</param>
        /// <param name="gradeYear">年</param>
        /// <returns></returns>
        public static async Task<double> LastMonthTotalConsume(long mallID, long userID, DateTime changeTiem, DateTime orderTime, UpGradeTimeCondition upGradeTimeCondition, DateTime? fiscalEndTime, DateTime? totalYearEndTime, int gradeYear)
        {
            //月初（1号）
            DateTime currentStartTime = orderTime.Date.AddDays(1 - orderTime.Day);
            DateTime lastStartTime = changeTiem;
            DateTime endTime = orderTime;
            
            //根据升级时间条件获取结束时间
            switch (upGradeTimeCondition)
            {
                case UpGradeTimeCondition.AllTime:
                    //endTime = currentTime;
                    break;
                case UpGradeTimeCondition.CurrentTotalYear:
                    endTime = changeTiem.AddYears(gradeYear);
                    break;
                case UpGradeTimeCondition.FiscalYear:
                    endTime = fiscalEndTime.Value;
                    break;
                case UpGradeTimeCondition.ForThreeMonth:
                    //endTime = currentTime;
                    break;
                case UpGradeTimeCondition.RecentlyOneYear:
                    //endTime = currentTime;
                    break;
                case UpGradeTimeCondition.TotalYear:
                    endTime = totalYearEndTime.Value;
                    break;
            }

            //获取最后一个月的结束时间
            DateTime lastEndTime = endTime.AddDays(1 - endTime.Day) < currentStartTime ? endTime : orderTime;

            var bhList = new List<ConsBonusHistory>();
            //获取最后一个月加上个月消费
            if (lastEndTime.Date.AddDays(1 - lastEndTime.Day).AddMonths(-1) > changeTiem.AddDays(1 - changeTiem.Day))
            {
                lastStartTime = lastEndTime.Date.AddDays(1 - lastEndTime.Day).AddMonths(-1);
                bhList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= lastStartTime && t.CreateTime <= lastEndTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount });
            }
            //获取最后一个月消费
            else if (lastEndTime.Date.AddDays(1 - lastEndTime.Day).AddMonths(-1) == changeTiem.AddDays(1 - changeTiem.Day))
            {
                lastStartTime = lastEndTime.Date.AddDays(1 - lastEndTime.Day);
                bhList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= lastStartTime && t.CreateTime <= lastEndTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount });
            }

            double amountTotal = (bhList != null && bhList.Count > 0 ? bhList.Sum(t => t.RealAmount) : 0);
            return amountTotal;
        }

        #endregion
    }
}
