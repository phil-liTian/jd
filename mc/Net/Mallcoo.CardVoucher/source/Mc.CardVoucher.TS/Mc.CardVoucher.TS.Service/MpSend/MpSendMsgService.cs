using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.MpSend
{
    /// <summary>
    /// 后台发券 发放结束后发送消息通知service
    /// </summary>
    public class MpSendMsgService
    {
        #region GetInstance
        private static Lazy<MpSendMsgService> lazy = new Lazy<MpSendMsgService>(() => { return new MpSendMsgService(); });
        private MpSendMsgService() { }
        public static MpSendMsgService GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 后台发券任务表 - 异步仓储
        /// </summary>
        private MPPutInCouponRuleRepositoryAsync mppicrRepAsync => RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();

        /// <summary>
        /// 后台发券结束后的给用户发送消息聚合任务表 仓储实例
        /// </summary>
        private MpSendMsgGroupTaskRepository mpSendMsgGroupTaskRepAsync => RepositoryContainer.Resolve<MpSendMsgGroupTaskRepository>();

        /// <summary>
        /// 后台发券任务发券结束后给对应用户推送消息通知任务表 仓储实例
        /// </summary>
        private MpSendUserMsgTaskRepository mpSendUserMsgTaskRepAsync => RepositoryContainer.Resolve<MpSendUserMsgTaskRepository>();
        #endregion

        /// <summary>
        /// 卡券模块标识
        /// </summary>
        private const string MODULE_ID = "cardvoucher";

        /// <summary>
        ///  后台发券全部发放成功后给用户发消息节点标识
        /// </summary>
        private const string NODE_ID = "couponmpsend";

        /// <summary>
        /// 后台发券-启动用户发消息任务的任务 最大执行次数
        /// </summary>
        private const int LIFTBANUSERTASK_MAX_COUNT = 3;

        /// <summary>
        /// 后台发券-启动用户发消息任务的任务 每批次获取的要解禁的任务数量
        /// </summary>
        private const int LIFTBANUSERTASK_BATCH_LIMIT = 2000;


        /// <summary>
        /// 后台发券 - 用户发券成功后发消息任务 最大执行次数
        /// </summary>
        private const int SENDUSERMSGTASK_MAX_COUNT = 3;

        /// <summary>
        /// 后台发券 - 用户发券成功后发消息任务 每批次获取的最大任务数
        /// </summary>
        private const int SENDUSERMSGTASK_LIMIT = 1000;


        #region 后台发券 - 用户发消息解禁任务
        /// <summary>
        /// 后台发券 - 用户发消息解禁任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> LiftBanUserTask()
        {
            //获取一条待处理任务
            MpSendMsgGroupTask task = await mpSendMsgGroupTaskRepAsync.GetWait(LIFTBANUSERTASK_MAX_COUNT);
            if (task == null)
            {
                return JobResponse<string>.Ok(null, "未获取到任何需处理任务");
            }

            int count = 0;
            //分批次解禁任务
            for (int i = 0; i < 100; i++)
            {
                //获取一批待解禁任务
                List<MpSendUserMsgTask> msumTaskList = await mpSendUserMsgTaskRepAsync.GetListByNeedNotHandle(task.MPPutInCouponRuleID, LIFTBANUSERTASK_BATCH_LIMIT);
                if (msumTaskList.Count == 0)
                {
                    break;
                }

                //将这批任务解禁
                await mpSendUserMsgTaskRepAsync.LifeBanByIds(msumTaskList.Select(x => x.ID));

                count += msumTaskList.Count;
            }

            //任务执行结束
            await mpSendMsgGroupTaskRepAsync.Finish(task.ID, $"处理完成，一共解禁了 {count} 条任务", TaskStatusEnum.Success, null);

            return JobResponse<string>.Ok(null, $"处理完成，mppicrID：{task.MPPutInCouponRuleID}，一共解禁了 {count} 条任务");
        }
        #endregion

        #region 后台发券 - 用户发券成功后发消息任务
        /// <summary>
        /// 后台发券 - 用户发券成功后发消息任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> SendUserMsgTask()
        {
            //获取一批待处理任务
            List<MpSendUserMsgTask> taskList = await mpSendUserMsgTaskRepAsync.GetWaitList(SENDUSERMSGTASK_MAX_COUNT, SENDUSERMSGTASK_LIMIT);
            if (taskList.Count == 0)
            {
                return JobResponse<string>.Ok(null, "未获取到任何需处理任务");
            }

            var mppicrIds = taskList.Select(x => x.MPPutInCouponRuleID).Distinct();
            List<MPPutInCouponRule> mppicrList = await mppicrRepAsync.GetListByIds(mppicrIds);

            int successCount = 0;
            foreach (MpSendUserMsgTask task in taskList)
            {
                MPPutInCouponRule mppicr = mppicrList.First(x => x.ID == task.MPPutInCouponRuleID);
                JobResponse<string> taskResult = await HandleMpSendUserMsgTask(task, mppicr);
                //成功
                if (taskResult.Code == (int)Code.Success)
                {
                    successCount++;
                    await mpSendUserMsgTaskRepAsync.Finish(task.ID, taskResult.Message, TaskStatusEnum.Success, null);
                }
                else
                {
                    //失败
                    await mpSendUserMsgTaskRepAsync.Finish(task.ID, taskResult.Message, TaskStatusEnum.Fail, DateTime.Now.AddMinutes(1));
                }
            }

            return JobResponse<string>.Ok(null, $"恭喜，执行完成，本次共获取到 {taskList.Count} 条任务，实际执行成功 {successCount} 条");
        }

        /// <summary>
        /// 处理一条发送消息任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="mppicr"></param>
        /// <returns></returns>
        private async Task<JobResponse<string>> HandleMpSendUserMsgTask(MpSendUserMsgTask task, MPPutInCouponRule mppicr)
        {
            Mc.MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = GetMsgRequest(task, mppicr);
            var msgResponse = await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
            return JobResponse.Create("", msgResponse.Code, msgResponse.Message);
        }

        /// <summary>
        /// 获取消息发送接口入参对象
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="baseRule"></param>
        /// <returns></returns>
        private static Mc.MessageCenter2.Client.Std.contract.SendMessageRequest GetMsgRequest(MpSendUserMsgTask task, MPPutInCouponRule mppicr)
        {
            DateTime sendTime = DateTime.Parse(mppicr.PutInTimeEnd.ToString("yyyy-MM-dd HH:mm:ss"));
            Dictionary<string, string> pars = new Dictionary<string, string>(4);
            pars.Add("mallId", task.MallID.ToString());
            pars.Add("puttitle", mppicr.Title);
            pars.Add("sendtime", sendTime.ToString("yyyy-MM-dd HH:mm:ss"));
            pars.Add("successcount", task.SuccessCount.ToString());


            var msgRequest = new Mc.MessageCenter2.Client.Std.contract.SendMessageRequest()
            {
                Module = MODULE_ID,
                Event = NODE_ID,
                MallId = task.MallID,
                UserAuth = new Mc.MessageCenter2.Client.Std.contract.UserAuth() { UserId = task.UserID },
                Parameters = pars,
                //ExtConfig = new Mc.MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = DateTime.Now },
                Order = new Mc.MessageCenter2.Client.Std.contract.OrderCollection() { BusinessId = task.ID.ToString() }
            };
            return msgRequest;
        }
        #endregion
    }
}
