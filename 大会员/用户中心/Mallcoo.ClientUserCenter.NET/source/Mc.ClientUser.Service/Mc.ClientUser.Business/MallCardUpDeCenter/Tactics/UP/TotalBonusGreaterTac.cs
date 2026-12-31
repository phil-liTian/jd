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

namespace Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.UP
{
    /// <summary>
    /// 升级规则（无时间限制，总积分大于等于）
    /// </summary>
    public class TotalBonusGreaterTac : MallCardUpDeSuper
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

        public override async Task<MallCardUpDeModel> Handling(long mallID, long userID, GradeChangeRule gradeChangeRule)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID &&t.MallID==mallID&& t.Status==Mall.Enum.Status.Normal && t.IsBindUser==true);
            if (mallcard != null)
            {

                var gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID&& t.MallID==mallID && t.CardTypeAfterID == mallcard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Ascending,readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

                DateTime startime;
                //DateTime endtime;

                if (gradeRecord != null)
                {
                    startime = gradeRecord.CreateTime;
                    //endtime = gradeRecord.CreateTime.AddYears(1);
                }
                else
                {
                    startime = mallcard.CreateTime;
                    //endtime = mallcard.CreateTime.AddYears(1);
                }

                var bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID&&t.MallID==mallID && t.CreateTime >= startime && t.Bonus > 0,readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                var allTotal = bonusHistoryList.Sum(t => t.Bonus);




                if (allTotal >= gradeChangeRule.BonusCondition)
                {
                    var memberCardConfig = await memberCardConfigRepo.GetAsync(gradeChangeRule.PositionMemberCardConfigID);
                    if (memberCardConfig != null)
                    {
                        //生成升级记录
                        var graderecord = new GradeRecord()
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
                            Bonus = mallcard.TotalBonus

                        };
                        //升级
                        mallcard.CardTypeID = memberCardConfig.ID;
                        mallcard.CardTitle = memberCardConfig.Title;
                        mallcard.UpdateTime = DateTime.Now;
                        await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);
                        await gradeRecordRepo.InsertAsync(graderecord);

                        model.IsUp = true;
                        model.CardTypeBefore = graderecord.TitleBefore;
                        model.CardTypeAfter = graderecord.TitleAfter;
                    }
                }
            }
            return model;
        }
    }
}
