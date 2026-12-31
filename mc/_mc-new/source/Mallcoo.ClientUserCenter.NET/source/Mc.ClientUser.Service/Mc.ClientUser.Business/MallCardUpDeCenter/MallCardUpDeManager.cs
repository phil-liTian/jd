using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Business.MallCardUpDeCenter
{
    public static class MallCardUpDeManager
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

        private static MemberPrivilegeRepo memberPrivilegeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberPrivilegeRepo>();
            }
        }
        private static MemberPrivilegeRepoV2 memberPrivilegeRepoV2
        {
            get
            {
                return RepositoryContainer.Resolve<MemberPrivilegeRepoV2>();
            }
        }
        /// <summary>
        /// 卡等级数据同步时间
        /// </summary>
        //private static DateTime degreeUpdateTime = DateTime.Now;
        /// <summary>
        /// 卡等级数据，每天更新一次
        /// </summary>
        //private static Dictionary<long, int> MemberCardConfigDegree = new Dictionary<long, int>();

        #endregion

        /// <summary>
        /// 升级触发
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="cardTypeID">会员卡ID</param>
        /// <param name="cardTitle">会员卡名称</param>
        /// <param name="isRecalculate">是否重算升级</param>
        /// <param name="islast">是否是最后一笔消费</param>
        /// <param name="consumeCreateTime">这笔消费的创建时间</param>
        /// <returns></returns>
        public static async Task<ResponseModel<MallCardUpDeModel>> MallCardUP(long mallID, long userID, DateTime orderTime, DateTime calculateTime, long? cardTypeID = null, string cardTitle = "", bool isRecalculate = false, bool islast = false, DateTime? consumeCreateTime = null, long? consumeBonusID = null, List<GradeRecord> gradeRecoreList = null)
        {
            ResponseModel<MallCardUpDeModel> res = new ResponseModel<MallCardUpDeModel>();
            res.Data = new MallCardUpDeModel();
            MallCardUpDeModel model = new MallCardUpDeModel();
            Dictionary<long, int> MemberCardConfigDegree = new Dictionary<long, int>();
            //首次执行时填充卡等级数据
            if (MemberCardConfigDegree.Count <= 0)
            {
                var list = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.CardLevel });
                if (list != null && list.Count > 0)
                {
                    list.ForEach(t => MemberCardConfigDegree.Add(t.ID, (int)t.CardLevel));
                }
            }

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallcardsetting != null)
            {
                if (mallcardsetting.IsThirdCRM || !mallcardsetting.IsCardAutoUpgrade)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "是第三方会员卡或者没有开启会员卡自动升级";
                    return res;
                }
            }
            var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard != null)
            {
                if (cardTypeID.HasValue)
                {
                    mallcard.CardTypeID = cardTypeID.Value;
                    mallcard.CardTitle = cardTitle;
                }

                var gradechangerulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == mallID && t.GradeType == GradeType.Upgrade && (t.CurrentMemberCardConfigID == mallcard.CardTypeID.Value || t.CurrentMemberCardConfigID == -1) && t.Status == Mall.Enum.Status.Normal);
                List<gradeChangeRuleSort> sortList = new List<gradeChangeRuleSort>();


                if (gradechangerulelist != null && gradechangerulelist.Count > 0)
                {
                    foreach (var gr in gradechangerulelist)
                    {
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
                        if (gr.GradeConditionList != null && gr.GradeConditionList.Count > 0)
                        {
                            foreach (var gc in gr.GradeConditionList)
                            {
                                sortList.Add(new gradeChangeRuleSort
                                {
                                    RuleID = gr.ID,
                                    CurrentMemberCardConfigID = gr.CurrentMemberCardConfigID,
                                    PositionMemberCardConfigID = gr.PositionMemberCardConfigID,
                                    CurrentCardLevel = currentcardlevel,
                                    PositionCardLevel = positioncardlevel,
                                    GradeCondition = gc
                                });
                            }
                        }

                    }
                };
                //优先计算目标等级高的规则
                sortList.Sort((a, b) =>
                {
                    if (b.PositionCardLevel != a.PositionCardLevel)
                    {
                        return b.PositionCardLevel.CompareTo(a.PositionCardLevel);
                    }
                    else
                    {
                        return a.GradeCondition.ConditionValue.CompareTo(b.GradeCondition.ConditionValue);
                    };
                });

                var index = 1;
                var islastRule = false;

                var _sortList = new List<gradeChangeRuleSort>();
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

                    _sortList.Add(s);
                }

                if (_sortList == null || _sortList.Count == 0)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "没有匹配当前用户等级的会员升降级规则";
                    return res;
                }


                foreach (var s in _sortList)
                {
                    if (index == _sortList.Count)
                    {
                        islastRule = true;
                    }

                    var context = new MallCardUpContext(mallID, s.GradeCondition.UpGradeCondition, s.GradeCondition.UpGradeTimeCondition);

                    model = await context.MallCardUpTatic(mallID, userID, s.CurrentMemberCardConfigID, s.PositionMemberCardConfigID, s.RuleID, s.GradeCondition.UpGradeTimeCondition, s.GradeCondition.GradeTimeYearCondition, s.GradeCondition.UpGradeCondition, s.GradeCondition.ConditionValue, true, mallcard, orderTime, calculateTime, isRecalculate, islast, islastRule, consumeCreateTime, consumeBonusID, gradeRecoreList);
                    //发生升级操作&&属于退货退积分重算&&不是最后一次消费
                    if (model.IsUp && isRecalculate == true && islast == false)
                    {
                        break;
                    }

                    if (model.IsUp && isRecalculate == true && islast == true && model.CardTypeBefore.Equals(model.CardTypeAfter))
                    {
                        break;
                    }

                    if (model.IsUp)
                    {
                        ////消息中心信息变更埋点
                        //try
                        //{

                        //    MessageCenter.Protocol.MemberInfoRequest requestmessage = new MessageCenter.Protocol.MemberInfoRequest()
                        //    {
                        //        //MallID = mallID,
                        //        UserId = userID
                        //    };
                        //    Mc.MessageCenter.Client.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);

                        //}
                        //catch { }
                        break;
                    }

                    index++;
                }
            }
            res.Data = model;
            return res;
        }


        ///// <summary>
        ///// 升级触发
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="userID"></param>
        ///// <returns></returns>
        //public static async Task<MallCardUpDeModel> MallCardUP(long mallID, long userID)
        //{
        //    MallCardUpDeModel model = new MallCardUpDeModel();
        //    Dictionary<long, int> MemberCardConfigDegree = new Dictionary<long, int>();
        //    //首次执行时填充卡等级数据
        //    if (MemberCardConfigDegree.Count <= 0)
        //    {
        //        var list = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.CardLevel });
        //        if (list != null && list.Count > 0)
        //        {
        //            list.ForEach(t => MemberCardConfigDegree.Add(t.ID, (int)t.CardLevel));
        //        }
        //    }
        //    //超过一天时重新填充
        //    //if (degreeUpdateTime.AddDays(1).Date <= DateTime.Now)
        //    //{
        //    //    MemberCardConfigDegree.Clear();
        //    //    var list = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.CardLevel });
        //    //    if (list != null && list.Count > 0)
        //    //    {
        //    //        list.ForEach(t => MemberCardConfigDegree.Add(t.ID, (int)t.CardLevel));
        //    //    }
        //    //    degreeUpdateTime = DateTime.Now;
        //    //}
        //    var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
        //    if (mallcardsetting != null)
        //    {
        //        if (mallcardsetting.IsThirdCRM || !mallcardsetting.IsCardAutoUpgrade)
        //        {
        //            return model;
        //        }
        //    }
        //    var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true,readPreference:MongoDB.Driver.ReadPreference.PrimaryPreferred);

        //    if (mallcard != null)
        //    {
        //        var gradechangerulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == mallID && t.GradeType == GradeType.Upgrade && (t.CurrentMemberCardConfigID == mallcard.CardTypeID.Value || t.CurrentMemberCardConfigID == -1) && t.Status == Mall.Enum.Status.Normal);
        //        List<gradeChangeRuleSort> sortList = new List<gradeChangeRuleSort>();


        //        if (gradechangerulelist != null && gradechangerulelist.Count > 0)
        //        {
        //            foreach (var gr in gradechangerulelist)
        //            {
        //                //if (gr.CurrentMemberCardConfigID != -1 && gr.CurrentMemberCardConfigID >= gr.PositionMemberCardConfigID)
        //                //{
        //                //    continue;
        //                //}

        //                int currentcardlevel = 0;
        //                if (MemberCardConfigDegree.Keys.Contains(gr.CurrentMemberCardConfigID))
        //                {
        //                    currentcardlevel = MemberCardConfigDegree[gr.CurrentMemberCardConfigID];
        //                }

        //                int positioncardlevel = 0;
        //                if (MemberCardConfigDegree.Keys.Contains(gr.PositionMemberCardConfigID))
        //                {
        //                    positioncardlevel = MemberCardConfigDegree[gr.PositionMemberCardConfigID];
        //                }
        //                if (positioncardlevel == 0)
        //                {
        //                    continue;
        //                }
        //                if (gr.GradeConditionList != null && gr.GradeConditionList.Count > 0)
        //                {
        //                    foreach (var gc in gr.GradeConditionList)
        //                    {
        //                        sortList.Add(new gradeChangeRuleSort
        //                        {
        //                            RuleID = gr.ID,
        //                            CurrentMemberCardConfigID = gr.CurrentMemberCardConfigID,
        //                            PositionMemberCardConfigID = gr.PositionMemberCardConfigID,
        //                            CurrentCardLevel = currentcardlevel,
        //                            PositionCardLevel = positioncardlevel,
        //                            GradeCondition = gc
        //                        });
        //                    }
        //                }

        //            }
        //        };
        //        //优先计算目标等级高的规则
        //        sortList.Sort((a, b) =>
        //        {
        //            if (b.PositionCardLevel != a.PositionCardLevel)
        //            {
        //                return b.PositionCardLevel.CompareTo(a.PositionCardLevel);
        //            }
        //            else
        //            {
        //                return a.GradeCondition.ConditionValue.CompareTo(b.GradeCondition.ConditionValue);
        //            };
        //        });

        //        foreach (var s in sortList)
        //        {
        //            if (!MemberCardConfigDegree.Keys.Contains(mallcard.CardTypeID.Value))
        //            {
        //                continue;
        //            }
        //            if (MemberCardConfigDegree[mallcard.CardTypeID.Value] >= s.PositionCardLevel)
        //            {
        //                continue;
        //            }

        //            var context = new MallCardUpContext(mallID, s.GradeCondition.UpGradeCondition, s.GradeCondition.UpGradeTimeCondition);
        //            model = await context.MallCardUpTatic(mallID, userID, s.CurrentMemberCardConfigID, s.PositionMemberCardConfigID, s.GradeCondition.UpGradeTimeCondition, s.GradeCondition.GradeTimeYearCondition, s.GradeCondition.UpGradeCondition, s.GradeCondition.ConditionValue,true);
        //            if (model.IsUp)
        //            {
        //                break;
        //            }
        //            //var gradechangerule = gradechangerulelist.FirstOrDefault(t => t.ID == s.RuleID);
        //            ////优先计算需要积分低的条件
        //            //var gradeconlist = gradechangerule.GradeConditionList.OrderBy(t => t.ConditionValue).ToList();
        //            //if (gradeconlist != null && gradeconlist.Count > 0)
        //            //{
        //            //    foreach (var gc in gradeconlist)
        //            //    {
        //            //        var context = new MallCardUpContext(mallID, gc.UpGradeCondition, gc.UpGradeTimeCondition);
        //            //        model = await context.MallCardUpTatic(mallID, userID, gradechangerule.CurrentMemberCardConfigID, gradechangerule.PositionMemberCardConfigID, gc.UpGradeTimeCondition, gc.GradeTimeYearCondition, gc.UpGradeCondition, gc.ConditionValue);
        //            //        if (model.IsUp)
        //            //        {
        //            //            break;
        //            //        }
        //            //    }
        //            //}
        //        }
        //    }
        //    return model;
        //}
        ///// <summary>
        ///// 降级触发
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="userID"></param>
        ///// <returns></returns>
        //public static async Task<MallCardUpDeModel> MallCardDe(long mallID, long userID)
        //{
        //    MallCardUpDeModel model = new MallCardUpDeModel();
        //    var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
        //    if (mallcardsetting != null)
        //    {
        //        if (mallcardsetting.IsThirdCRM || !mallcardsetting.IsCardAutoDegrade)
        //        {
        //            return model;
        //        }
        //    }
        //    var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

        //    if (mallcard != null)
        //    {
        //        var gradechangerule = await gradeChangeRuleRepo.GetAsync(t => t.MallID == mallID && t.GradeType == GradeType.Degrade && t.CurrentMemberCardConfigID == mallcard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.BonusCondition, sortType: MongoDB.Repository.SortType.Ascending);
        //        if (gradechangerule != null)
        //        {
        //            var context = new MallCardDeContext(mallID, gradechangerule.DeGradeCondition, gradechangerule.DeGradeTimeCondition, null, null);
        //            model = await context.MallCardUpDeTatic(mallID, userID, gradechangerule);
        //        }
        //    }
        //    return model;
        //}

        /// <summary>
        /// 降级触发（返还积分时）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="cardTypeID"></param>
        /// <param name="cardTitle"></param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> MallCardDe(long mallID, long userID, long? cardTypeID, string cardTitle)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            DateTime time = DateTime.Now.Date;

            var gradeChangeRule_DeList = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == mallID && t.GradeType == GradeType.Degrade && t.Status == Status.Normal);

            var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (mallcard == null)
            {
                return model;
            }

            if (cardTypeID.HasValue)
            {
                mallcard.CardTypeID = cardTypeID.Value;
                mallcard.CardTitle = cardTitle;
            }

            if (gradeChangeRule_DeList != null && gradeChangeRule_DeList.Count > 0)
            {
                foreach (var gradechangerule in gradeChangeRule_DeList)
                {
                    GradeChangeRuleV2.GradeCondition gradecondition = gradechangerule.GradeConditionList.FirstOrDefault();
                    if (gradecondition.DeGradeTimeCondition == DeGradeTimeCondition.FiscalYear)
                    {
                        var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == gradechangerule.MallID);
                        if (mallcardsetting == null)
                        {
                            return model;
                        }

                        DateTime currentDate = time.Date.AddDays(1 - time.Day);
                        DateTime fiscalDate = currentDate.AddMonths(mallcardsetting.FiscalStartMonth - currentDate.Month);

                        if (time > fiscalDate)
                        {
                            var context = new MallCardDeContext(gradechangerule.MallID, gradecondition.DeGradeCondition, gradecondition.DeGradeTimeCondition);
                            model = await context.MallCardDeTatic(gradechangerule.MallID, mallcard.UID, gradechangerule.CurrentMemberCardConfigID, gradechangerule.PositionMemberCardConfigID, gradechangerule.ID, gradecondition.DeGradeTimeCondition, gradecondition.GradeTimeYearCondition, gradecondition.DeGradeCondition, gradecondition.ConditionValue, mallcard);
                        }
                        else
                        {
                            return model;
                        }
                    }
                    else if (gradecondition.DeGradeTimeCondition == DeGradeTimeCondition.CurrentTotalYear)
                    {
                        var context = new MallCardDeContext(gradechangerule.MallID, gradecondition.DeGradeCondition, gradecondition.DeGradeTimeCondition);
                        model = await context.MallCardDeTatic(gradechangerule.MallID, mallcard.UID, gradechangerule.CurrentMemberCardConfigID, gradechangerule.PositionMemberCardConfigID, gradechangerule.ID, gradecondition.DeGradeTimeCondition, gradecondition.GradeTimeYearCondition, gradecondition.DeGradeCondition, gradecondition.ConditionValue, mallcard);
                    }
                }
            }

            return model;
        }


        /// <summary>
        /// 降级触发
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public static async Task<MallCardUpDeModel> MallCardDe(GradeChangeRuleV2 gradechangerule)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();

            DateTime time = DateTime.Now.Date;
            GradeChangeRuleV2.GradeCondition gradecondition = gradechangerule.GradeConditionList.FirstOrDefault();
            if (gradecondition.DeGradeTimeCondition == DeGradeTimeCondition.FiscalYear)
            {
                var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == gradechangerule.MallID);
                if (mallcardsetting == null)
                {
                    return model;
                }

                //月初（1号）
                DateTime currentTime = time.Date.AddDays(1 - time.Day);
                DateTime startTime = currentTime.AddMonths(mallcardsetting.FiscalStartMonth - currentTime.Month);
                startTime = startTime.AddDays(MallCardUpDeConfig.restrictDays).AddMilliseconds(-1);

                //if (mallcardsetting.FiscalStartMonth == time.Month && time.Day == 1)
                if (startTime.Date == time.Date)
                {
                    //查询最后执行的ID
                    long lastExecId = 0;
                    while (true)
                    {
                        var mallcardlist = await mallCardRepo.GetListAsync(t => t.ID > lastExecId && t.MallID == gradechangerule.MallID && t.CardTypeID == gradechangerule.CurrentMemberCardConfigID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal,
                            sortExp: s => s.ID, sortType: SortType.Ascending, skip: 0, limit: 1000);
                        if (mallcardlist == null || mallcardlist.Count == 0)
                        {
                            break;
                        }

                        foreach (var mc in mallcardlist)
                        {
                            var context = new MallCardDeContext(gradechangerule.MallID, gradecondition.DeGradeCondition, gradecondition.DeGradeTimeCondition);

                            model = await context.MallCardDeTatic(gradechangerule.MallID, mc.UID, gradechangerule.CurrentMemberCardConfigID, gradechangerule.PositionMemberCardConfigID, gradechangerule.ID, gradecondition.DeGradeTimeCondition, gradecondition.GradeTimeYearCondition, gradecondition.DeGradeCondition, gradecondition.ConditionValue, mc);

                            if (model.IsUp)
                            {
                                //消息中心信息变更埋点
                                try
                                {

                                    MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                                    {
                                        //MallID = mc.MallID,
                                        UserId = mc.UID
                                    };
                                    Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);

                                }
                                catch
                                {
                                }


                                #region 等级变更通知第三方平台

                                //CRMSubject.MallCardNotify(new Service.ContractModel.MallCardNotifyRequest() { MallID = mc.MallID, UserID = mc.UID, Act = 2 });
                                await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { MallID = mc.MallID, UserID = mc.UID, Act = 2 });

                                #endregion
                            }
                        }

                        lastExecId = mallcardlist[mallcardlist.Count - 1].ID;
                    }
                }
                else
                {
                    return model;
                }
            }
            else if (gradecondition.DeGradeTimeCondition == DeGradeTimeCondition.CurrentTotalYear)
            {
                //查询最后执行的ID
                long lastExecId1 = 0;
                while (true)
                {
                    var mallcardlist = await mallCardRepo.GetListAsync(t => t.ID > lastExecId1 && t.MallID == gradechangerule.MallID && t.CardTypeID == gradechangerule.CurrentMemberCardConfigID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal,
                        sortExp: s => s.ID, sortType: SortType.Ascending, skip: 0, limit: 1000);
                    if (mallcardlist == null || mallcardlist.Count == 0)
                    {
                        break;
                    }

                    foreach (var mc in mallcardlist)
                    {
                        var context = new MallCardDeContext(gradechangerule.MallID, gradecondition.DeGradeCondition, gradecondition.DeGradeTimeCondition);
                        model = await context.MallCardDeTatic(gradechangerule.MallID, mc.UID, gradechangerule.CurrentMemberCardConfigID, gradechangerule.PositionMemberCardConfigID, gradechangerule.ID, gradecondition.DeGradeTimeCondition, gradecondition.GradeTimeYearCondition, gradecondition.DeGradeCondition, gradecondition.ConditionValue, mc);
                        if (model.IsUp)
                        {
                            //消息中心信息变更埋点
                            try
                            {

                                MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                                {
                                    //MallID = mc.MallID,
                                    UserId = mc.UID
                                };
                                Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);

                            }
                            catch
                            {
                            }

                            #region 等级变更通知第三方平台

                            //CRMSubject.MallCardNotify(new Service.ContractModel.MallCardNotifyRequest() { MallID = mc.MallID, UserID = mc.UID, Act = 2 });
                            await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { MallID = mc.MallID, UserID = mc.UID, Act = 2 });
                            #endregion
                        }
                    }

                    lastExecId1 = mallcardlist[mallcardlist.Count - 1].ID;
                }

                //DateTime sttime;
                //DateTime.TryParse(time.AddYears(-(int)gradecondition.GradeTimeYearCondition).ToString("yyyy-MM-dd 23:59:59"), out sttime);
                //var mallcardupdelist = await mallCardUpDeQueueRepo.GetListAsync(t => t.MallID == gradechangerule.MallID && t.CurrentMemberCardConfigID == gradechangerule.CurrentMemberCardConfigID && sttime > t.UpdateTime);

                //if (mallcardupdelist != null && mallcardupdelist.Count > 0)
                //{
                //    foreach (var mc in mallcardupdelist)
                //    {
                //        var context = new MallCardDeContext(gradechangerule.MallID, gradecondition.DeGradeCondition, gradecondition.DeGradeTimeCondition);
                //        model = await context.MallCardDeTatic(gradechangerule.MallID, mc.UserID, gradechangerule.CurrentMemberCardConfigID, gradechangerule.PositionMemberCardConfigID, gradecondition.DeGradeTimeCondition, gradecondition.GradeTimeYearCondition, gradecondition.DeGradeCondition, gradecondition.ConditionValue);
                //    }
                //}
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

            /// <summary>
            /// 升降级规则条件
            /// </summary>
            public GradeChangeRuleV2.GradeCondition GradeCondition { get; set; }


        }

        public static async Task SendGeaderChangeMessage(Mc.ClientUser.Entity.MallCard mallcard, GradeRecord graderecord)
        {
            try
            {
                //等级变更提醒
                //var memberpri = await memberPrivilegeRepo.GetAsync(t => t.MallID == mallcard.MallID);
                //var privilegeStr = "";
                //if (memberpri != null && memberpri.MemberPrivilegeItemList != null && memberpri.MemberPrivilegeItemList.Count > 0)
                //{
                //    if (memberpri.MemberPrivilegeItemList != null && memberpri.MemberPrivilegeItemList.Count > 0)
                //    {
                //        memberpri.MemberPrivilegeItemList.ForEach(t =>
                //        {
                //            if (t.CardTypePrivilegeList != null && t.CardTypePrivilegeList.Count > 0 && t.CardTypePrivilegeList.FirstOrDefault(s => s.MemberCardConfigID == mallcard.CardTypeID) != null)
                //            {
                //                privilegeStr += t.MainTitle + ";";
                //            }
                //        });
                //        privilegeStr = privilegeStr.Length > 0 ? privilegeStr.Substring(0, privilegeStr.Length - 1) : privilegeStr;
                //    }
                //}

                var memberPrivileges = await memberPrivilegeRepoV2.GetListAsync(mallcard.MallID);
                var privilegeStr = "";
                if (memberPrivileges != null && memberPrivileges.Count > 0)
                {
                    var now = DateTime.Now;
                    foreach (var item in memberPrivileges)
                    {
                        if (item.IncludeAllCardConfig || item.MemberCardConfigs != null && item.MemberCardConfigs.Count > 0 && item.MemberCardConfigs.Any(t => t.CardConfigId == graderecord.CardTypeAfterID))
                        {
                            privilegeStr += item.Title + ";";
                        }
                    }
                    privilegeStr = privilegeStr.Length > 0 ? privilegeStr.Substring(0, privilegeStr.Length - 1) : privilegeStr;
                }

                #region 消息中心推送1.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("right", privilegeStr);
                    parameters.Add("originalCard", graderecord.TitleBefore);
                    parameters.Add("curCard", graderecord.TitleAfter);
                    parameters.Add("changeTime", string.Format("{0:F}", DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                    parameters.Add("changeRemark", graderecord.Remark);
                    TemplateMessage templateMessage = new TemplateMessage()
                    {
                        BusinessModuleId = "member",
                        BusinessNodeId = "gradechange",
                        MallId = (int)mallcard.MallID,
                        Parameters = parameters,
                        UserId = mallcard.UID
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
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("right", privilegeStr);
                    parameters.Add("originalCard", graderecord.TitleBefore);
                    parameters.Add("curCard", graderecord.TitleAfter);
                    parameters.Add("changeTime", string.Format("{0:F}", DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                    parameters.Add("changeRemark", graderecord.Remark);
                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "member",
                        Event = "gradechange",
                        MallId = mallcard.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                    };
                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {
                }
                #endregion
            }
            catch (Exception ex)
            {

            }
        }

    }
}
