using Mallcoo.Incentive.Entity.Taskz;
using Mallcoo.Incentive.Task.Repository.Taskz;
using Mc.HF.ContractModels;
using Mc.Incentive.Entity;
using Mc.Incentive.Enum.Taskz;
using Mc.Incentive.Task.Code;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Repository.Rule;
using Mc.Incentive.Task.Service;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Incentive.Task.Service
{
    /// <summary>
    /// 奖励发放成功后通知用户任务service
    /// </summary>
    public class AwardSendMsgService
    {
        #region Init
        private static Lazy<AwardSendMsgService> lazy = new Lazy<AwardSendMsgService>(() => { return new AwardSendMsgService(); });
        public static AwardSendMsgService GetInstance => lazy.Value;
        private AwardSendMsgService() { }
        #endregion

        /// <summary>
        /// redis 前缀
        /// </summary>
        private readonly string LOCKKEY_PREFIX = "Award";

        #region 仓储
        /// <summary>
        /// 奖励全部发放成功发消息通知用户任务表 异步仓储实例
        /// </summary>
        private AwardSuccessMsgTaskRepositoryAsync awardSuccessMsgTaskRepAsync => RepositoryContainer.Resolve<AwardSuccessMsgTaskRepositoryAsync>();

        /// <summary>
        /// 满赠订单 异步仓储实例
        /// </summary>
        private IncentiveOrderRepositoryAsync orderRepAsync => RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();

        /// <summary>
        /// 满赠基础规则表 异步仓储实例
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync incentiveBaseRuleRepAsync => RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>();

        /// <summary>
        /// redis缓存
        /// </summary>
        private Incentive_Redis redisRep => RepositoryContainer.Resolve<Incentive_Redis>();
        #endregion

        #region 奖励全部发放成功后推送消息通知用户任务

        /// <summary>
        /// 满赠模块标识
        /// </summary>
        private const string MODULE_ID = "incentive";

        /// <summary>
        ///  奖励全部发放成功后推送消息通知用户节点标识
        /// </summary>
        private const string NODE_ID = "incentive_awardsuccess";

        /// <summary>
        /// 重试次数
        /// </summary>
        private const int AWARDSENDSUCCESSMSGTASK_EXECUTECOUNT = 2;

        /// <summary>
        /// 每批次获取的数据条数
        /// </summary>
        private const int AWARDSENDSUCCESSMSGTASK_LIMIT = 20;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string AWARDSENDSUCCESSMSGTASK_LOCKKEY = "AwardSendSuccessMsgTask";
        #endregion

        /// <summary>
        /// 奖励全部发放成功后推送消息通知用户任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> AwardSendSuccessMsgTask()
        {
            JobResponse result = new JobResponse();
            bool isLocked = redisRep.LockeTake(AWARDSENDSUCCESSMSGTASK_LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"奖励全部发放成功后推送消息通知用户任务[AwardSendSuccessMsgTask]:redis锁中");
                return result;
            }

            string tracId = Loger.GetInstance.GetTraceId();
            List<AwardSuccessMsgTask> taskList = await awardSuccessMsgTaskRepAsync.GetWaitList(AWARDSENDSUCCESSMSGTASK_LIMIT, AWARDSENDSUCCESSMSGTASK_EXECUTECOUNT);
            if (taskList.Count == 0)
            {
                redisRep.LockRelease(AWARDSENDSUCCESSMSGTASK_LOCKKEY, LOCKKEY_PREFIX);
                Loger.GetInstance.LogInfo($"奖励全部发放成功后推送消息通知用户任务[AwardSendSuccessMsgTask]:未获取到可执行数据", tracId);
                return result;
            }

            var orderIds = taskList.Select(x => x.OrderID);
            List<IncentiveOrder> orderList = await orderRepAsync.GetBaseListByIds(orderIds);
            var ibrIds = orderList.Select(x => x.IBRID);
            List<IncentiveBaseRule> baseRuleList = await incentiveBaseRuleRepAsync.GetBaseListByIds(ibrIds);

            int successCount = 0;
            foreach (var task in taskList)
            {
                IncentiveOrder order = orderList.FirstOrDefault(x => x.ID == task.OrderID);
                IncentiveBaseRule baseRule = baseRuleList.FirstOrDefault(x => x.ID == order.IBRID);

                JobResponse<string> taskResult = await HandleTask(task, order, baseRule);
                //成功
                if (taskResult.Code == (int)TaskCode.Success)
                {
                    successCount++;
                    await awardSuccessMsgTaskRepAsync.Finish(task.ID, task.Request, task.Response, taskResult.Message, TaskStatusEnum.Success, null);
                }
                else
                {
                    //失败
                    Loger.GetInstance.LogInfo($"奖励全部发放成功后推送消息通知用户任务[AwardSendSuccessMsgTask]:调用消息中心2.0发消息接口失败，错误信息：" + taskResult.Message, tracId);
                    await awardSuccessMsgTaskRepAsync.Finish(task.ID, task.Request, task.Response, taskResult.Message, TaskStatusEnum.Fail, DateTime.Now.AddMinutes(1));
                }
            }

            result.Message = $"恭喜，执行完成，本次共获取到 {taskList.Count} 条任务，实际执行成功 {successCount} 条";
            return result;
        }

        /// <summary>
        /// 处理任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="baseRule"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task<JobResponse<string>> HandleTask(AwardSuccessMsgTask task, IncentiveOrder order, IncentiveBaseRule baseRule)
        {
            Mc.MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = GetMsgRequest(task, order, baseRule);
            var msgResponse = await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);

            task.Request = Newtonsoft.Json.JsonConvert.SerializeObject(msgRequest);
            task.Response = Newtonsoft.Json.JsonConvert.SerializeObject(msgResponse);

            return JobResponse.Create("", msgResponse.Code, msgResponse.Message);
        }

        /// <summary>
        /// 获取消息发送接口入参对象
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="baseRule"></param>
        /// <returns></returns>
        private static Mc.MessageCenter2.Client.Std.contract.SendMessageRequest GetMsgRequest(AwardSuccessMsgTask task, IncentiveOrder order, IncentiveBaseRule baseRule)
        {
            DateTime sendTime = DateTime.Parse(task.AwardSendTime.ToString("yyyy-MM-dd HH:mm:ss"));
            Dictionary<string, string> pars = new Dictionary<string, string>(4);
            pars.Add("mallId", task.MallID.ToString());
            pars.Add("orderId", task.OrderID.ToString());
            pars.Add("sendTime", sendTime.ToString("yyyy-MM-dd HH:mm:ss"));
            pars.Add("ibrName", baseRule.Name);


            var msgRequest = new Mc.MessageCenter2.Client.Std.contract.SendMessageRequest()
            {
                Module = MODULE_ID,
                Event = NODE_ID,
                MallId = task.MallID,
                UserAuth = new Mc.MessageCenter2.Client.Std.contract.UserAuth() { UserId = order.UserID },
                Parameters = pars,
                //ExtConfig = new Mc.MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sendTime },
                Order = new Mc.MessageCenter2.Client.Std.contract.OrderCollection() { BusinessId = task.ID }
            };
            return msgRequest;
        }
    }
}
