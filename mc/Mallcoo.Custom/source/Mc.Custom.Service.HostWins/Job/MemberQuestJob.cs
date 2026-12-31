using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    public class MemberQuestJob : IJob
    {
        private MemberQuestConfigRepository questConfigRepository => RepositoryContainer.Resolve<MemberQuestConfigRepository>();
        private MemberQuestHistoryRepository questHistoryRepository => RepositoryContainer.Resolve<MemberQuestHistoryRepository>();

        private MemberQuestClearRewardRepository questClearRewardRepository => RepositoryContainer.Resolve<MemberQuestClearRewardRepository>();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {

            DateTime toDay = DateTime.Now.Date;
            //获取所有的有效周期任务信息
            var allQuestConfigs = await questConfigRepository.GetListAsync(o => o.Status == Mall.Enum.Status.Normal && o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle);

            DateTime weekStart = toDay.AddDays(toDay.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)toDay.DayOfWeek);
            DateTime monthStart = new DateTime(toDay.Year, toDay.Month, 1);
            DateTime yearStart = new DateTime(toDay.Year, 1, 1);


            List<long> cycleClearIds = new List<long>();
            //foreach (var quest in allQuestConfigs)
            //{
            //    switch (quest.QuestType)
            //    {
            //        case Enum.MemberQuest.MemberQuestType.Cycle:
            //            switch (quest.CycleType)
            //            {
            //                case Enum.MemberQuest.MemberQuestCycleType.Day:
            //                    cycleClearIds.Add(quest.ID);
            //                    break;
            //                case Enum.MemberQuest.MemberQuestCycleType.Week:
            //                    if (toDay.DayOfWeek == DayOfWeek.Monday)
            //                    {
            //                        cycleClearIds.Add(quest.ID);
            //                    }
            //                    break;
            //                case Enum.MemberQuest.MemberQuestCycleType.Month:
            //                    if (toDay.Day == 1)
            //                    {
            //                        cycleClearIds.Add(quest.ID);
            //                    }
            //                    break;
            //                case Enum.MemberQuest.MemberQuestCycleType.Year:
            //                    if (toDay.DayOfYear == 1)
            //                    {
            //                        cycleClearIds.Add(quest.ID);
            //                    }
            //                    break;
            //            }
            //            break;
            //    }
            //}
            if (allQuestConfigs != null && allQuestConfigs.Count > 0)
            {
                //周期任务完成数及金额清零

                //年
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Year).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, yearStart);
                cycleClearIds.Clear();
                //月
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Month).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, monthStart);
                cycleClearIds.Clear();
                //周
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Week).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, weekStart);
                cycleClearIds.Clear();
                //日
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Day).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, toDay);



                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.Num && o.LastClearTime < now, update: MemberQuestHistoryRepository.Update.Set(o => o.CycleClearCount, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.Amount && o.LastConsumeTime < now, update: MemberQuestHistoryRepository.Update.Set(o => o.CycleClearCount, 0).Set(o => o.Amount, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.IMSActiveNum && o.LastClearTime < toDay, update: MemberQuestHistoryRepository.Update
                //    .Set(o => o.CycleClearCount, 0)
                //    .Set(o => o.IMSActiveNum, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeAmount && o.LastConsumeTime < toDay, update: MemberQuestHistoryRepository.Update
                //    .Set(o => o.CycleClearCount, 0)
                //    .Set(o => o.Amount, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeNum && o.LastConsumeTime < toDay, update: MemberQuestHistoryRepository.Update
                //    .Set(o => o.CycleClearCount, 0)
                //    .Set(o => o.ConsumeNum, 0));
            }

            //历史奖励状态变更
            await questClearRewardRepository.UpdateManyAsync(o => o.IsNowCycle == true && o.FinalReceiveTime < toDay, MemberQuestClearRewardRepository.Update.Set(o => o.IsNowCycle, false));

            //自动禁用过期的限时任务
            await questConfigRepository.UpdateManyAsync(o => o.Status == Mall.Enum.Status.Normal && o.QuestType == Enum.MemberQuest.MemberQuestType.Period && o.EndTime < toDay, update: MemberQuestConfigRepository.Update.Set(o => o.Status, Mall.Enum.Status.Freezed));
        }

        private async Task ClearQuestClearHistoryByDate(List<long> cycleClearIds, DateTime targetDate)
        {
            await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.IMSActiveNum && o.LastClearTime < targetDate, update: MemberQuestHistoryRepository.Update
                    .Set(o => o.CycleClearCount, 0)
                    .Set(o => o.IMSActiveNum, 0));
            await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeAmount && o.LastConsumeTime < targetDate, update: MemberQuestHistoryRepository.Update
                .Set(o => o.CycleClearCount, 0)
                .Set(o => o.Amount, 0)
                .Set(o => o.ConsumeNum, 0));
            await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeNum && o.LastConsumeTime < targetDate, update: MemberQuestHistoryRepository.Update
                .Set(o => o.CycleClearCount, 0)
                .Set(o => o.Amount, 0)
                .Set(o => o.ConsumeNum, 0));
        }
    }
}
