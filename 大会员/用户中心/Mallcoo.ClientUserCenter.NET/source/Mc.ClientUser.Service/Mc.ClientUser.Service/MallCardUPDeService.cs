using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MallCardUpDeCenter;
using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using Mc.ClientUser.ThirdPartAgent;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Service
{
    public class MallCardUPDeService
    {
        #region 仓储
        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static GradeChangeRuleRepo gradeChangeRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleRepo>();
            }
        }

        private static GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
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

        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }

        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }

        private static UserConsumeStaticByMonthRepo userConsumeStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserConsumeStaticByMonthRepo>();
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

        #endregion

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(GradeChangeRuleV2CModelRequest request)
        {
            //GradeChangeRuleV2CModelResponse res = new GradeChangeRuleV2CModelResponse();
            //res.Data = new List<GradeChangeRuleV2CModel>();


            //var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == request.MallID, t => new { t.ID, t.Title, t.CardLevel });


            //var rulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            //if (rulelist != null && rulelist.Count > 0)
            //{
            //    rulelist.ForEach((t) =>
            //    {
            //        var cardcurr = cardconfiglist.Where(s => s.ID == t.CurrentMemberCardConfigID).FirstOrDefault();
            //        var cardposi = cardconfiglist.Where(s => s.ID == t.PositionMemberCardConfigID).FirstOrDefault();
            //        res.Data.Add(new GradeChangeRuleV2CModel()
            //        {
            //            CurrentMemberCardConfigID = t.CurrentMemberCardConfigID,
            //            GradeType = t.GradeType,
            //            MallID = t.MallID,
            //            PositionMemberCardConfigID = t.PositionMemberCardConfigID,
            //            CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
            //            PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
            //            PositionCardLevel = cardposi.CardLevel,
            //            GradeConditionList = GetGradeConditionData(t.GradeConditionList)
            //        });
            //    });
            //}
            //return res;
            GradeChangeRuleV2CModelResponse res = new GradeChangeRuleV2CModelResponse();
            res.Data = new List<GradeChangeRuleV2CModel>();
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var crmType = await userContext.CRMType(request.MallID);
            if (crmType != 2)
            {
                res = await userContext.GetGradeChangeRuleV2List(request.MallID, request.UserID);
                return res;
            }

            var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == request.MallID, t => new { t.ID, t.Title, t.CardLevel });
            var rulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (rulelist != null && rulelist.Count > 0)
            {
                rulelist.ForEach((t) =>
                {
                    var cardcurr = cardconfiglist.Where(s => s.ID == t.CurrentMemberCardConfigID).FirstOrDefault();
                    var cardposi = cardconfiglist.Where(s => s.ID == t.PositionMemberCardConfigID).FirstOrDefault();
                    res.Data.Add(new GradeChangeRuleV2CModel()
                    {
                        CurrentMemberCardConfigID = t.CurrentMemberCardConfigID,
                        GradeType = t.GradeType,
                        MallID = t.MallID,
                        PositionMemberCardConfigID = t.PositionMemberCardConfigID,
                        CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
                        PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
                        PositionCardLevel = cardposi != null ? cardposi.CardLevel : 0,
                        GradeConditionList = GetGradeConditionData(t.GradeConditionList)
                    });
                });
            }

            return res;
        }

        /// <summary>
        /// 获取升级到目标卡条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(GradeMarginConditionModelRequest request)
        {
            GradeMarginConditionModelResponse res = new GradeMarginConditionModelResponse();
            res.Data = new GradeMarginConditionModel();
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            var crmType = await userContext.CRMType(request.MallID);
            if (crmType != 1 && crmType != 2)
            {
                res = await userContext.GetMallCardUpCondition(request.MallID, request.UserID, mallCard.RefID);
                return res;
            }

            //GradeMarginConditionModelResponse res = new GradeMarginConditionModelResponse();
            //res.Data = new GradeMarginConditionModel();

            //获取会员卡
            var mallcard = await mallCardRepo.GetAsync(t => t.UID == request.UserID && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var memberCardConfigList = await memberCardConfigRepo.GetList(request.MallID);
            if (memberCardConfigList == null || memberCardConfigList.Count == 0)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallcardsetting != null && (mallcardsetting.CRMType == 3 || mallcardsetting.CRMType == 4 || mallcardsetting.CRMType == 5 || mallcardsetting.CRMType == 6))
            {
                if (request != null)
                {
                    //var userContext = await ThirdPartContext.GetThirdAgent(request.MallID);
                    long refID = 0;
                    if (!long.TryParse(mallcard.RefID, out refID))
                    {
                        res.Code = -1;
                        res.Message = "RefID转化失败";
                        return res;
                    }

                    request.UserID = refID;
                    res = await userContext.GetMallCardUpCondition(request.MallID, mallcard.UID, mallcard.RefID);
                }
            }
            else
            {
                ///未开启会员卡自动升级开关直接返回
                if (mallcardsetting != null && !mallcardsetting.IsCardAutoUpgrade)
                {
                    return res;
                }

                string cardName = string.Empty;
                string curCardName = string.Empty;
                long curCardID = 0;
                List<GradeChangeRuleV2> gList = new List<GradeChangeRuleV2>();
                var gradeList = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == request.MallID && (t.CurrentMemberCardConfigID == -1 || t.CurrentMemberCardConfigID == mallcard.CardTypeID.Value) && t.Status == Status.Normal && t.GradeType == GradeType.Upgrade);
                var curMemberCard = memberCardConfigList.FirstOrDefault(m => m.ID == mallcard.CardTypeID.Value);
                if (curMemberCard == null)
                {
                    res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                    res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                    return res;
                }

                res.Data.CurrentMemberCardID = curCardID = curMemberCard.ID;
                res.Data.CurrentMemberCardName = curCardName = curMemberCard.Title;

                //查找匹配的目标卡
                do
                {
                    var nextMemberCard = memberCardConfigList.FirstOrDefault(m => m.CardLevel > curMemberCard.CardLevel);
                    if (nextMemberCard == null)
                        return res;
                    gList = gradeList.Where(t => t.PositionMemberCardConfigID == nextMemberCard.ID).ToList();
                    curMemberCard = nextMemberCard;
                } while (gList == null || gList.Count == 0);
                cardName = curMemberCard.Title;

                if (gList != null && gList.Count > 0)
                {
                    var gradeMarginCondition = await GetGradeMarginCondition(mallcard, gList, request.MallID, request.UserID);
                    gradeMarginCondition.Data.MemberCardName = cardName;
                    gradeMarginCondition.Data.MemberCardID = curMemberCard.ID;
                    gradeMarginCondition.Data.CurrentMemberCardName = curCardName;
                    gradeMarginCondition.Data.CurrentMemberCardID = curCardID;
                    return gradeMarginCondition;

                }
            }

            return res;
        }

        private static async Task<GradeMarginConditionModelResponse> GetGradeMarginCondition(MallCard mallcard, List<GradeChangeRuleV2> gradeList, long mallID, long userID)
        {
            GradeMarginConditionModelResponse res = new GradeMarginConditionModelResponse();
            res.Data = new GradeMarginConditionModel();
            res.Data.GradeConditionList = new List<GradeConditionModel>();

            //升级相差积分
            double totalValue = 0;
            foreach (var grade in gradeList)
            {
                if (grade.GradeConditionList == null || grade.GradeConditionList.Count == 0)
                {
                    continue;
                }
                //当前等级变更记录
                var gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallcard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                foreach (var item in grade.GradeConditionList)
                {
                    var context = new MallCardUpContext(mallID, item.UpGradeCondition, item.UpGradeTimeCondition);
                    var model = await context.MallCardUpTatic(mallID, userID, grade.CurrentMemberCardConfigID, grade.CurrentMemberCardConfigID, grade.ID, item.UpGradeTimeCondition, item.GradeTimeYearCondition, item.UpGradeCondition, item.ConditionValue, false, null, DateTime.Now, DateTime.Now);
                    if (model != null)
                        totalValue = model.TotalNumber;

                    GradeConditionModel condition = new GradeConditionModel();
                    condition.UpGradeTimeCondition = item.UpGradeTimeCondition;
                    condition.UpGradeCondition = item.UpGradeCondition;
                    condition.ConditionValue = Convert.ToDouble((decimal)item.ConditionValue - (decimal)totalValue);
                    condition.GradeYearCondition = item.GradeTimeYearCondition;
                    condition.ProgressRate = item.ConditionValue == 0 || (360 / item.ConditionValue) * totalValue > 360 ? 360 : (360 / item.ConditionValue) * totalValue;
                    condition.ConditionSumValue = item.ConditionValue;
                    condition.CurrentConditionValue = totalValue;

                    if (condition.ConditionValue > 0)
                    {
                        res.Data.GradeConditionList.Add(condition);
                    }
                }
            }


            return res;
        }

        /// <summary>
        /// 升降级条件转换
        /// </summary>
        /// <param name="conditionList"></param>
        /// <returns></returns>
        private static List<GradeCondition> GetGradeConditionData(List<GradeChangeRuleV2.GradeCondition> conditionList)
        {
            List<GradeCondition> gradeConditionList = new List<GradeCondition>();
            if (conditionList == null || conditionList.Count == 0)
            {
                return gradeConditionList;
            }

            conditionList.ForEach((t) =>
            {
                gradeConditionList.Add(new GradeCondition()
                {
                    DeGradeTimeCondition = t.DeGradeTimeCondition,
                    DeGradeCondition = t.DeGradeCondition,
                    UpGradeTimeCondition = t.UpGradeTimeCondition,
                    UpGradeCondition = t.UpGradeCondition,
                    ConditionValue = t.ConditionValue,
                    GradeTimeYearCondition = t.GradeTimeYearCondition
                });
            });

            return gradeConditionList;
        }

        /// <summary>
        /// 退货退积分升降级重算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<MallCardUpDeModel>> MallCardUpDeGradeRecalculate(MallCardUpDeRequest request)
        {
            ResponseModel<MallCardUpDeModel> res = new ResponseModel<MallCardUpDeModel>();
            res.Data = new MallCardUpDeModel();

            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //获取这次消费以及这次消费以后的所有消费信息
            var consBonusHitsoryList = await consBonusHistoryRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.CreateTime >= request.ChangeDateTime, sortExp: t => t.CreateTime, sortType: SortType.Ascending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (consBonusHitsoryList == null || consBonusHitsoryList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "用户消费信息不存在";
                return res;
            }
            //临时等级变更记录集合
            List<GradeRecord> gradeRecordList = new List<GradeRecord>();
            for (int i = 0; i < consBonusHitsoryList.Count; i++)
            {
                //最后一条消费记录标识
                var isLast = false;
                if (i == consBonusHitsoryList.Count - 1)
                    isLast = true;

                var consBonusHistory = consBonusHitsoryList[i];
                GradeRecord gradeRecord = null;

                //第一笔消费积分记录
                if (i == 0)
                {
                    //获取变更记录(获取第一笔消费积分之前的等级变更记录)
                    gradeRecord = await gradeRecordRepo.GetGradeRecord(request.MallID, request.UserID, null, consBonusHistory.CreateTime);
                    if (gradeRecord != null)
                    {
                        gradeRecordList.Add(gradeRecord);
                    }
                }
                else //不是第一笔消费记录则在临时缓存中获取最后一条变更记录
                {
                    //获取变更记录(最后一条临时等级变更记录)
                    gradeRecord = gradeRecordList.LastOrDefault();
                }

                //获取变更记录
                //gradeRecord = await gradeRecordRepo.GetGradeRecord(request.MallID, request.UserID, null, consBonusHistory.CreateTime);
                if (gradeRecord == null)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "用户等级变更记录信息不存在";
                    return res;
                }

                //获取手动调整的变更记录
                var manualGradeRecord = await gradeRecordRepo.GetManualAdjustGradeRecord(request.MallID, request.UserID, null, consBonusHistory.CreateTime);
                if (manualGradeRecord != null)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "用户手动调整过等级变更记录信息";
                    return res;
                }

                //if (i == 0)
                //{
                //    //设置脱货退积分的这笔消费之后的变更记录为无效
                //    await gradeRecordRepo.UpdateManyAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.CreateTime >= consBonusHistory.CreateTime && t.IsInvalid != true, GradeRecordRepo.Update.Set(t => t.IsInvalid, true));
                //    //await gradeRecordRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.CreateTime > request.ChangeDateTime && t.IsInvalid != true, GradeRecordRepo.Update.Set(t => t.IsInvalid, true));
                //}

                var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.ID == gradeRecord.CardTypeAfterID && t.Status == Mall.Enum.Status.Normal);
                if (memberCardConfig == null)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "商场/商家会员卡配置信息不存在";
                    return res;
                }

                long? cardTypeID = memberCardConfig.ID;
                string cardTitle = memberCardConfig.Title;

                res = await MallCardUpDeManager.MallCardUP(request.MallID, request.UserID, consBonusHistory.CreateTime, consBonusHistory.TradeTime.Value, cardTypeID, cardTitle, true, isLast, consBonusHistory.CreateTime, consBonusHistory.ID, gradeRecordList);

            }

            return res;
        }

        /// <summary>
        /// 退货退积分重算积分&消费月度数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="consumeTime">消费时间</param>
        /// <returns></returns>
        public static async Task<UserCAndBMonthRecalculateResponse> UserBonusAndConsumeStaticByMonthRecalculate(UserCAndBMonthRecalculateRequest request)
        {
            UserCAndBMonthRecalculateResponse res = new UserCAndBMonthRecalculateResponse();

            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            DateTime currentTime = DateTime.Now;
            //上一个月月初（1号）
            DateTime lastMonth = currentTime.Date.AddDays(1 - currentTime.Day).AddMonths(-1);
            //用户消费积分月月初（1号）
            DateTime consumeTime = request.ConsumeDateTime.Date.AddDays(1 - request.ConsumeDateTime.Day);

            if (lastMonth == consumeTime)
            {
                DateTime startTime = lastMonth;
                DateTime endTime = startTime.AddMonths(1).AddMinutes(-1);
                //消费月度
                var userConsumeStatic = await userConsumeStaticByMonthRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.StaticMonth == consumeTime);
                if (userConsumeStatic != null)
                {
                    var list = await consBonusHistoryRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount });
                    var amountTotal = (list != null && list.Count > 0 ? list.Sum(t => t.RealAmount) : 0);
                    await userConsumeStaticByMonthRepo.FindOneAndUpdateAsync(t => t.ID == userConsumeStatic.ID, UserConsumeStaticByMonthRepo.Update.Set(t => t.TotalBonus, amountTotal));
                }
                //积分月度
                var userBonusStatic = await userBonusStaticByMonthRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.StaticMonth == consumeTime);
                if (userBonusStatic != null)
                {
                    var list = await bonusHistoryUserRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.RealBonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
                    var bonusTotal = (list != null && list.Count > 0 ? list.Sum(t => t.RealBonus) : 0);
                    await userBonusStaticByMonthRepo.FindOneAndUpdateAsync(t => t.ID == userBonusStatic.ID, UserBonusStaticByMonthRepo.Update.Set(t => t.TotalBonus, bonusTotal));
                }
            }

            return res;
        }

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardPreDeConditionResponse> GetMallCardPreDeCondition(GetMallCardPreDeConditionRequest request)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();
            res.Data = new MallCardPreDeConditionModel();

            //获取会员卡
            var mallcard = await mallCardRepo.GetAsync(t => t.UID == request.UserID && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var crmType = await userContext.CRMType(request.MallID);
            if (crmType != 2)
            {
                res = await userContext.GetMallCardPreDeCondition(request.MallID, mallcard.UID, mallcard.RefID);
                return res;
            }

            // 第三方crm不支持保级
            return res;
        }

        /// <summary>
        /// 添加保级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddProtectionRecord(AddProtectionRecordRequest request)
        {
            ResponseModel res = new ResponseModel();
            //获取会员卡
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            res = await userContext.AddProtectionRecord(request.MallID, mallCard.UID, mallCard.RefID);

            return res;
        }

        /// <summary>
        /// 只升级会员等级并写入降级白名单
        /// </summary>
        public static async Task<ResponseModel> UpgradeMemberLevelWithWhite(UpgradeMemberLevelWithWhiteRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0 ||  request.PositionMemberCardConfigId <= 0)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "参数错误";
                return res;
            }
            if (string.IsNullOrWhiteSpace(request.Mobile) && string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.RefID_get))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "RefID_get、Mobile、CardNo 三个最少选一个填写";
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, cardNo: request.CardNo, mobile: request.Mobile, refID: request.RefID_get);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            var memberCardConfigItem= await memberCardConfigRepo.GetAsync(g=>g.ID==request.PositionMemberCardConfigId);
            if (memberCardConfigItem == null|| memberCardConfigItem.Status!=Status.Normal)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "会员卡样不存在";
                return res;
            }
            long crmMemberCardConfigId;
            if (!long.TryParse(memberCardConfigItem.Code, out crmMemberCardConfigId))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = $"会员卡样code【{memberCardConfigItem.Code}】错误";
                return res;
            }

            return await userContext.UpgradeMemberLevelWithWhite(
                request.MallID,
                mallCard,
                crmMemberCardConfigId,
                request.StartTime,
                request.EndTime,
                request.OperateId,
                request.Operator,
                request.Remark);
        }

        /// <summary>
        /// 查询会员最近一次等级变更记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetLastGradeRecordResponse> GetLastGradeRecord(GetGradeRecordRequest request)
        {
            GetLastGradeRecordResponse res = new GetLastGradeRecordResponse();
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetLastGradeRecord(request.MallID, request.UserID);
            return res;
        }

        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(NewGradeChangeRuleRequest request)
        {
            var res = new NewGradeChangeRuleResponse();
            if (request == null || request.MallID <= 0) 
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            return await userContext.GetNewGradeChangeRuleList(request.MallID, request.UserID);
        }

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(GetMallCardPreDeConditionRequest request)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();

            if (request == null || request.UserID <= 0) 
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            res = await userContext.GetNewMallCardPreDeCondition(request.MallID, mallCard.UID, mallCard.RefID);

            return res;
        }
    }
}
