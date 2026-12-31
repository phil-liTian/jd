using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.UP.Bonus
{
    /// <summary>
    /// 升级规则（最近一年，获得积分大于等于）
    /// </summary>
    public class RecentlyOneYear : MallCardUpSuper
    {
        #region 仓储
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static GradeChangeRuleRepo gradeChangeRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleRepo>();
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

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        #endregion

        public async Task<MallCardUpDeModel> Handling(long mallID, long userID, GradeChangeRule gradeChangeRule)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID &&t.MallID==mallID&& t.Status==Mall.Enum.Status.Normal && t.IsBindUser==true);
            if (mallcard != null)
            {
                var gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID&&t.MallID==mallID && t.CardTypeAfterID == mallcard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

                DateTime startime;
                DateTime endtime;

                if (gradeRecord != null)
                {
                    startime = gradeRecord.CreateTime;
                    endtime = gradeRecord.CreateTime.AddYears(1);
                }
                else
                {
                    startime = mallcard.CreateTime;
                    endtime = mallcard.CreateTime.AddYears(1);
                }

                var bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID&&t.MallID==mallID && t.CreateTime >= startime && t.CreateTime < endtime && t.Bonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                var bonusTotal = bonusHistoryList.Sum(t => t.Bonus);
                if (bonusTotal >= gradeChangeRule.BonusCondition)
                {
                    var memberCardConfig = await memberCardConfigRepo.GetAsync(gradeChangeRule.PositionMemberCardConfigID);
                    if (memberCardConfig != null)
                    {
                        //生成升级记录
                        var graderecord = await AddUpGradeRecord(0,"",mallcard, memberCardConfig,false);

                        model.IsUp = true;
                        model.CardTypeBefore = graderecord.TitleBefore;
                        model.CardTypeAfter = graderecord.TitleAfter;
                    }
                }

            }

            return model;
        }

        public override Task<MallCardUpDeModel> Handling(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, UpGradeTimeCondition upGradeTimeCondition, GradeYearCondition gradeYearCondition, UpGradeCondition upGradeCondition, double ConditionValue, bool isTriggerUp, Mc.ClientUser.Entity.MallCard mallCard, DateTime orderTime, DateTime calculateTime, bool isRecalculate = false, bool islast = false, bool islastRule = false, DateTime? consumeCreateTime = null, long? consumeBonusID = null, List<GradeRecord> gradeRecoreList = null)
        {
            throw new NotImplementedException();
        }
    }
}
