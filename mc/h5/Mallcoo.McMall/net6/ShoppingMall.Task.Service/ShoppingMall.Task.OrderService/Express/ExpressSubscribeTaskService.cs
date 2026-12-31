using MallCoo.Framework.MongoDB;
using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 快递100订阅任务
    /// </summary>
    public class ExpressSubscribeTaskService
    {
        #region GetInstance
        private static Lazy<ExpressSubscribeTaskService> _instance = new Lazy<ExpressSubscribeTaskService>(() => new ExpressSubscribeTaskService());
        public static ExpressSubscribeTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        /// <summary>
        /// 快递100 订阅任务
        /// </summary>
        private ExpressSubscribeTaskRepository expressSubscribeTaskRep => RepositoryContainer.Resolve<ExpressSubscribeTaskRepository>();

        /// <summary>
        /// 物流信息
        /// </summary>
        private ExpressRepository expressRep => RepositoryContainer.Resolve<ExpressRepository>();
        #endregion

        private int MAX_EXECUTECOUNT = 10;

        /// <summary>
        /// 快递100 订阅任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> Job()
        {
            var result = new JobResponse();
            DateTime startTime = DateTime.Now.AddDays(-1);
            var tasks = await expressSubscribeTaskRep.GetListAsync(x => x.ExecuteTime < DateTime.Now && x.ExecuteCount < MAX_EXECUTECOUNT && x.ExecuteTime > startTime && x.ExecuteStatus == ExecuteStatusEnum.WaitExecute, sortExp: x => x.ExecuteTime, sortType: SortType.Ascending, limit: 10);
            if (tasks.Count == 0)
            {
                result.Message = "暂无可执行任务";
                return result;
            }
            var expressIds = tasks.Select(x => x.ExpressID).ToList();
            var expressList = expressRep.GetList(x => expressIds.Contains(x.ID));
            foreach (var task in tasks)
            {
                var express = expressList.FirstOrDefault(x => x.ID == task.ExpressID);

                if (express == null)
                {
                    result.Code = -1;
                    result.Message += "未查询到express数据;";
                    await UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "未查询到express数据");
                    return result;
                }
                try
                {
                    Helper.SubscribeKuaidi100(express, task.Mobile);
                    await UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "成功");
                    await WxUploadOrderInfoTaskService.GetInstance.SaveTask(express);
                }
                catch (Exception ex)
                {
                    result.Code = -1;
                    result.Message += ex.Message + ";";
                    await UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, ex.Message);
                }
            }
            return result;
        }

        /// <summary>
        /// 更新任务状态
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="executeStatus"></param>
        /// <param name="msg"></param>
        public async System.Threading.Tasks.Task UpdateTask(long taskId, ExecuteStatusEnum executeStatus, string msg)
        {
            await expressSubscribeTaskRep.UpdateOneAsync(x => x.ID == taskId, x => x.Set(t => t.ExecuteStatus, executeStatus)
            .Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, 1).Set(t => t.ExecuteTime, DateTime.Now));
        }
    }
}
