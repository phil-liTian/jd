using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Taskz.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 付费会员延迟生效相关
    /// </summary>
    public class MemberPlusDelayService
    {
        #region 初始化
        private MemberDelayTakeEffectTaskRepositoryAsync MemberDelayTakeEffectTaskRepAsync;

        public MemberPlusDelayService(MemberDelayTakeEffectTaskRepositoryAsync memberDelayTakeEffectTaskRepositoryAsync)
        {
            this.MemberDelayTakeEffectTaskRepAsync = memberDelayTakeEffectTaskRepositoryAsync;
        }
        #endregion


        /// <summary>
        /// 获取一批待处理任务的数量
        /// </summary>
        private const int GET_WAIT_LIMIT = 30;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int TASK_HANDLE_MAX_COUNT = 5;

        /// <summary>
        /// 付费会员生效任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> TakeEffect()
        {
            #region 获取待处理任务
            List<MemberDelayTakeEffectTask> taskList = await MemberDelayTakeEffectTaskRepAsync.GetWaitList(GET_WAIT_LIMIT, TASK_HANDLE_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任务需处理任务");
            }
            #endregion

            //任务执行结果集合
            List<bool> handleResultList = new List<bool>(taskList.Count);

            //循环处理任务
            foreach (MemberDelayTakeEffectTask task in taskList)
            {
                handleResultList.Add(await HandleTask(task));
            }

            return JobResponse.Ok(null, $"执行结束，本次共处理 {taskList.Count} 条任务，成功 {handleResultList.Where(x => x).Count()} 条，失败 {handleResultList.Where(x => !x).Count()} 条");
        }

        /// <summary>
        /// 单条任务处理
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task<bool> HandleTask(MemberDelayTakeEffectTask task)
        {
            var request = new ContractModel.Service.V1.MemberPlus.MemberPlusTakeEffectRequest()
            {
                MallID = task.MallID,
                MemberPlusID = task.MemberPlusID,
                OrderID = task.OrderID,
                UserID = task.UserID,
                OperateType = task.OperateType
            };
            ResponseModel response = await Mc.MemberPro.Service.Client.APIClient.GetInstance.TakeEffectAsync(request);
            bool isSuccess = response.Code == CodeEnum.Success.GetValue();
            if (isSuccess)
            {
                await MemberDelayTakeEffectTaskRepAsync.Success(task.ID, "执行成功");
            }
            else
            {
                await MemberDelayTakeEffectTaskRepAsync.Fail(task.ID, $"执行失败：{response.Message}");
            }

            return isSuccess;
        }
    }
}
