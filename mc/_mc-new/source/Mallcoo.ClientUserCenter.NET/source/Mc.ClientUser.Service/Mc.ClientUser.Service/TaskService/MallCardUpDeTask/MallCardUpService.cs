using Mc.ClientUser.Business.MallCardUpDeCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using MongoDB.Driver;
using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Business;

namespace Mc.ClientUser.Service.TaskService.MallCardUpDeTask
{
    public class MallCardUpService
    {
        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
            }
        }
        private static GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MallCardUpDeTaskRepo mallCardUpDeTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeTaskRepo>();
            }
        }
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        /// <summary>
        /// 降级规则集合，内存中，每天更新一次，后台更新后次日生效
        /// </summary>
        private static List<GradeChangeRuleV2> gradeChangeRule_DeList;
        /// <summary>
        /// 商场开关配置集合
        /// </summary>
        private static List<MallCardSetting> mallCardSettingList;
        /// <summary>
        /// 同步时间
        /// </summary>
        public static DateTime updateTime = DateTime.Now.Date;

        /// <summary>
        /// 会员升级作业
        /// </summary>
        /// <returns></returns>
        public static async Task MallCardUpJob()
        {
            var list = await mallCardUpDeTaskRepo.GetList();
            if (list == null || list.Count == 0)
            {
                return;
            }

            foreach (var item in list)
            {
                try
                {
                    ContractModel.ResponseModel<MallCardUpDeModel> result = null;
                    if (item.UpDeTaskType == UpDeTaskType.Normal)
                    {
                        result = await MallCardUpDeManager.MallCardUP(item.MallID, item.UserID, item.OrderTime, item.CalculateTime);
                    }
                    else if (item.UpDeTaskType == UpDeTaskType.Recalculate)
                    {
                        var consumeBonus = await consBonusHistoryRepo.GetAsync(t => t.ID == item.ConsumeBonusID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (consumeBonus == null)
                        {
                            await mallCardUpDeTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallCardUpDeTaskRepo.Update.Inc(t => t.RunNumber, 1).Set(t => t.ErrMessage, "用户消费积分信息不存在").Set(t => t.SyncState, SyncState.Fail).Set(t => t.UpdateTime, DateTime.Now));
                            return;
                        }

                        ContractModel.MallCardUpDeRequest request = new ContractModel.MallCardUpDeRequest()
                        {
                            MallID = item.MallID,
                            UserID = item.UserID,
                            ChangeDateTime = consumeBonus.CreateTime
                        };
                        result = await MallCardUPDeService.MallCardUpDeGradeRecalculate(request);
                    }

                    if (result == null)
                        return;

                    if (result.Code == CodeEnum.Success.GetValue())
                    {
                        //成功后删除任务数据
                        await mallCardUpDeTaskRepo.FindOneAndDeleteAsync(t => t.ID == item.ID);
                        //await mallCardUpDeTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallCardUpDeTaskRepo.Update.Inc(t => t.RunNumber, 1).Set(t => t.SyncState, SyncState.Success).Set(t => t.UpdateTime, DateTime.Now));

                        #region 等级变更消息推送
                        //消息中心信息变更埋点
                        try
                        {

                            MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                            {
                                //MallID = mallID,
                                UserId = item.UserID
                            };
                            Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);

                        }
                        catch { }
                        #endregion


                        #region 等级变更通知第三方平台
                        //CRMSubject.MallCardNotify(new ContractModel.MallCardNotifyRequest() { MallID = item.MallID, UserID = item.UserID, Act = 2 });
                        await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { MallID = item.MallID, UserID = item.UserID, Act = 2 });
                        #endregion
                    }
                    else
                    {
                        await mallCardUpDeTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallCardUpDeTaskRepo.Update.Inc(t => t.RunNumber, 1).Set(t => t.ErrMessage, result.Message).Set(t => t.SyncState, SyncState.Fail).Set(t => t.UpdateTime, DateTime.Now));
                    }
                }
                catch (Exception ex)
                {
                    await mallCardUpDeTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallCardUpDeTaskRepo.Update.Inc(t => t.RunNumber, 1).Set(t => t.ErrMessage, Newtonsoft.Json.JsonConvert.SerializeObject(ex)).Set(t => t.SyncState, SyncState.Fail).Set(t => t.UpdateTime, DateTime.Now));
                }
            }
        }
    }
}
