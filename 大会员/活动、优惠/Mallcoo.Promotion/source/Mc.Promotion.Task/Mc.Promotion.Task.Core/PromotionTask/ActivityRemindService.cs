using Mc.Promotion.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Core.PromotionTask
{
    /// <summary>
    /// 执行消息提醒
    /// </summary>
    public class ActivityRemindService
    {
        #region 仓储
        /// <summary>
        /// 活动仓储
        /// </summary>
        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        /// <summary>
        /// 场次
        /// </summary>
        private static PromotionSessionRepo promotionSessionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSessionRepo>();
            }
        }
        /// <summary>
        /// 提醒仓储
        /// </summary>
        private static ActivityRemindRepo activityRemindRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityRemindRepo>();
            }
        }
        /// <summary>
        /// 商场
        /// </summary>
        private static MallRepo mallRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<MallRepo>();
            }
        }
        #endregion

        #region 执行任务
        public static async System.Threading.Tasks.Task ExcuteJob()
        {
            await ExecuteTimelyRemind();
            await ExecuteDelayedRemind();
        }
        #endregion

        #region 及时消息
        /// <summary>
        /// 执行及时消息
        /// </summary>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task ExecuteTimelyRemind()
        {
            long remindId = 0;
            try
            {
                #region 判断数据是否存在
                var isExists = await activityRemindRepo.IsHasTimelyData();
                if (!isExists)
                    return;
                #endregion

                #region 得到一条待处理的数据
                var remindEn = await activityRemindRepo.GetTimelyData();
                if (remindEn == null)
                    return;
                remindId = remindEn.ID;
                #endregion

                #region 活动
                var activityEn = await promotionRepo.GetActiviy(id: remindEn.ActivityID);
                #endregion

                #region 获取场次数据
                var sessionEn = await promotionSessionRepo.GetSession(id: remindEn.SessionID);
                #endregion

                #region 获取商场数据 以及拼接发消息参数
                var mallEn = await mallRepo.GetAsync(id: remindEn.MallID);
                var mallName = "";
                if (mallEn != null)
                {
                    mallName = mallEn.Address;
                }
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("activityTime", string.Format("{0:F}", sessionEn.SessionStartTime));
                parameters.Add("activityId", remindEn.ActivityID.ToString());
                parameters.Add("activityName", activityEn.Name);
                parameters.Add("activityAddress", mallName);
                #endregion

                #region 判断报名成功时
                if (remindEn.RemindType == 3)
                {
                    try
                    {
                        //推送消息
                        var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
                        {
                            Event = "activitysignsuccess",
                            Module = "activity",
                            MallId = (int)remindEn.MallID,
                            Parameters = parameters,
                            UserAuth = new MessageCenter2.Client.contract.UserAuth { UserId = remindEn.UserID },
                            Order = new MessageCenter2.Client.contract.OrderCollection { AuthApplyId = remindEn.AuthApplyID }
                        };
                        var sendMsgResult = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
                    }
                    catch
                    {

                    }
                }
                #endregion

                #region 报名失败
                else if(remindEn.RemindType == 4)
                {
                    var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
                    {
                        Event = "activitysignFail",
                        Module = "activity",
                        MallId = remindEn.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.contract.UserAuth { UserId = remindEn.UserID },
                        Order = new MessageCenter2.Client.contract.OrderCollection { AuthApplyId = remindEn.AuthApplyID }
                    };
                    var result = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
                }
                #endregion

                #region 修改任务结果
                await activityRemindRepo.CompleteTask(id: remindEn.ID);
                #endregion
            }
            catch(Exception ex)
            {
                await activityRemindRepo.CompleteTask(id: remindId,
                                                      status: Mall.Enum.PromotionTaskStatus.Failure,
                                                      mess: ex.Message);
            }
        }
        #endregion

        #region 非及时消息
        /// <summary>
        /// 发放非及时消息
        /// </summary>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task ExecuteDelayedRemind()
        {
            long remindId = 0;
            try
            {
                #region 判断数据是否存在
                var isExists = await activityRemindRepo.IsHasDelayedData();
                if (!isExists)
                    return;
                #endregion

                #region 得到一条待处理的数据
                var remindEn = await activityRemindRepo.GetDelayedRemind();
                if (remindEn == null)
                    return;
                remindId = remindEn.ID;
                #endregion

                #region 活动
                var activityEn = await promotionRepo.GetActiviy(id: remindEn.ActivityID);
                #endregion

                #region 获取场次数据
                var sessionEn = await promotionSessionRepo.GetSession(id: remindEn.SessionID);
                #endregion

                #region 获取参数
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("effectStartTime", string.Format("{0:F}", activityEn.StartTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("effectEndTime", string.Format("{0:F}", activityEn.EndTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("activityId", activityEn.ID.ToString());
                parameters.Add("activityName", activityEn.Name);
                #endregion

                #region 活动报名提醒
                if(remindEn.RemindType == 1)
                {
                    if(remindEn.IsNeedSign && activityEn.SignStartTime.HasValue)
                    {
                        parameters.Add("signStartTime", string.Format("{0:F}", activityEn.SignStartTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                    }
                    var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
                    {
                        Event = "signstartremind",
                        Module = "activity",
                        MallId = remindEn.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.contract.UserAuth { UserId = remindEn.UserID },
                        Order = new MessageCenter2.Client.contract.OrderCollection { AuthApplyId = remindEn.AuthApplyID }
                    };
                    var result = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
                }
                #endregion
                #region 活动开始提醒
                else if(remindEn.RemindType == 2)
                {
                    if(remindEn.IsNeedSign)
                    {
                        parameters.Add("sessionStartTime", string.Format("{0:F}", sessionEn.SessionStartTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                        parameters.Add("sessionEndTime", string.Format("{0:F}", sessionEn.SessionEndTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                    }
                    else
                    {
                        parameters.Add("sessionStartTime", string.Format("{0:F}", activityEn.StartTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                        parameters.Add("sessionEndTime", string.Format("{0:F}", activityEn.EndTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                    }
                    var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
                    {
                        Event = "activitystart2",
                        Module = "activity",
                        MallId = remindEn.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.contract.UserAuth { UserId = remindEn.UserID },
                        Order = new MessageCenter2.Client.contract.OrderCollection { AuthApplyId = remindEn.AuthApplyID}
                    };
                    var result = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
                }
                #endregion

                #region 修改任务结果
                await activityRemindRepo.CompleteTask(id: remindEn.ID);
                #endregion
            }
            catch(Exception ex)
            {
                await activityRemindRepo.CompleteTask(id: remindId,
                                                      status: Mall.Enum.PromotionTaskStatus.Failure,
                                                      mess: ex.Message);
            }
        }
        #endregion


    }
}
