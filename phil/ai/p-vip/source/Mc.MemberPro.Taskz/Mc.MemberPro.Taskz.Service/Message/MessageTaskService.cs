using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Taskz.Repository;
using Mc.MemberPro.Taskz.Service.Message.SDK;
using Mc.MemberPro.Taskz.Service.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 消息推送相关
    /// </summary>
    public class MessageTaskService
    {
        #region 仓储
        private readonly Redis_MemberProRepository redisRep;

        private readonly MemberPlusService memberPlusService;

        public MessageTaskService(Redis_MemberProRepository redis_MemberProRepository, MemberPlusService memberPlusService)
        {
            this.redisRep = redis_MemberProRepository;
            this.memberPlusService = memberPlusService;
        }

        #endregion
        /// <summary>
        /// redis 前缀
        /// </summary>
        private readonly string LOCKKEY_PREFIX = "Message";

        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int LIMIT = 1000;

        /// <summary>
        /// 每条任务最多执行次数
        /// </summary>
        private const int EXECUTE_COUNT = 1;

        /// <summary>
        /// 需要处理的模块功能集合
        /// </summary>
        private readonly static List<IMessageHandle> callList = ObjectFactory.GetInsByInterface<IMessageHandle>();

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string SENDMSG_LOCKKEY = "SendMsg";

        /// <summary>
        /// 消息推送
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> SendMsg()
        {
            var result = new JobResponse();
            try
            {
                bool isLocked = redisRep.LockeTake(SENDMSG_LOCKKEY, LOCKKEY_PREFIX, 60);
                if (!isLocked)
                {
                    result.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"消息推送[SendMsg]:redis锁中");
                    return result;
                }
                var traceId = LogUtil.GetInstance.GetTraceId();
                var mallIDs = await memberPlusService.GetAllMessageTaskMallID();
                if (mallIDs == null || mallIDs.Count == 0)
                {
                    redisRep.LockRelease(SENDMSG_LOCKKEY, LOCKKEY_PREFIX);
                    LogUtil.GetInstance.LogInfo($"消息推送[SendMsg]:未找到数据", traceId);
                    return result;
                }

                await PushHandle(mallIDs, traceId);
                redisRep.LockRelease(SENDMSG_LOCKKEY, LOCKKEY_PREFIX);
                return result;

            }
            catch (Exception ex)
            {
                redisRep.LockRelease(SENDMSG_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"消息推送[SendMsg]", ex);
                result.Code = (int)CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// 推送处理
        /// </summary>
        /// <param name="mallIDs"></param>
        /// <returns></returns>
        private async Task PushHandle(List<long> mallIDs, string traceId)
        {
            #region 基础数据获取
            var messageTasks = await memberPlusService.GetMessageListByWait(mallIDs, LIMIT, EXECUTE_COUNT);
            if (messageTasks == null || messageTasks.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"消息推送[SendMsg]:未找到任务数据", traceId);
                return;
            }
            LogUtil.GetInstance.LogInfo($"消息推送[SendMsg]:获取到所有处理的任务——{JsonConvert.SerializeObject(messageTasks)}", traceId);
            //获取消息对应的用户授权信息
            List<MsgAuthRecord> msgAuthList = await memberPlusService.ListMsgAuthRecordByRefIDs(messageTasks.Select(x => x.OrderID.ToString()));
            #endregion

            #region 并行执行任务
            foreach (var messageTask in messageTasks)
            {
                foreach (var call in callList)
                {
                    await call.HandleTask(messageTask, msgAuthList);
                }
            }


            #endregion

            //完成本批次任务
            await FinishTask(messageTasks);

            //#region 开始执行下一批
            //if (messageTasks.Count >= LIMIT)
            //{
            //    Thread.Sleep(20);
            //    await PushHandle(mallIDs);
            //}
            //#endregion
        }

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="messageTasks">等待完成的任务集合</param>
        /// <returns></returns>
        private async Task FinishTask(List<MemberPlusMessageTask> messageTasks)
        {
            var nowTime = DateTime.Now;
            foreach (var task in messageTasks)
            {
                task.UpdateTime = nowTime;
                task.ExcuteCount += 1;

                await memberPlusService.FinishMessageTask(task);
            }
        }
        #endregion
    }
}
