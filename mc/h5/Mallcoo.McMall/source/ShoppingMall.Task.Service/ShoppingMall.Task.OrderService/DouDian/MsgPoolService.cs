using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.Task.OrderService.DouDian.MsgPool;
using ShoppingMall.Task.Repository.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian
{
    /// <summary>
    /// 抖店消息池service
    /// </summary>
    public class MsgPoolService
    {
        #region GetInstance
        private static Lazy<MsgPoolService> lazy = new Lazy<MsgPoolService>(() => { return new MsgPoolService(); });
        public static MsgPoolService GetInstance => lazy.Value;
        private MsgPoolService() { }
        #endregion

        #region Init
        /// <summary>
        /// 抖音消息池任务表 仓储
        /// </summary>
        private DouDianMsgPoolTaskRepository douDianMsgPoolTaskRep => RepositoryContainer.Resolve<DouDianMsgPoolTaskRepository>();
        #endregion

        /// <summary>
        /// 待处理任务获取数量
        /// </summary>
        private const int TASK_WAIT_LIMIT = 10;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int TASK_MAX_COUNT = 3;

        /// <summary>
        /// 消息消费任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> MsgConsume()
        {
            #region 获取一批待处理任务
            List<DouDianMsgPoolTask> taskList = douDianMsgPoolTaskRep.GetBatchWait(TASK_WAIT_LIMIT, TASK_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }
            #endregion

            //单条任务处理
            foreach (DouDianMsgPoolTask task in taskList)
            {
                await HandleMsgTask(task);
            }

            return JobResponse.Ok(null, $"处理完成，本次共处理 {taskList.Count} 条任务");
        }

        /// <summary>
        /// 处理消息任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task HandleMsgTask(DouDianMsgPoolTask task)
        {
            IMsgConsume msgHandle = MsgPoolFactory.Get(task.MsgTag);
            if (msgHandle == null)
            {
                douDianMsgPoolTaskRep.Finish(task.ID, true, "未找到对应处理程序，直接置为成功");
            }

            //处理任务
            try
            {
                JobResponse<string> jobResponse = await msgHandle.HandleMsg(task);

                //结束任务
                douDianMsgPoolTaskRep.Finish(task.ID, jobResponse.Code == (int)Code.CodeEnum.Success, jobResponse.Message);
            }
            catch (Exception ex)
            {
                douDianMsgPoolTaskRep.Finish(task.ID, false, ex.ToString());
            }


        }
    }
}
