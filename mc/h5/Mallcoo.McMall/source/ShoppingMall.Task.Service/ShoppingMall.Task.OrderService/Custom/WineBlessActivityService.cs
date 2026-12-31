
using Mc.HF.ContractModels;
using MongoDB.Driver;
using MongoDB.Repository;
using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Task.OrderService.Model;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 酉无忌送祝福活动 service
    /// </summary>
    public class WineBlessActivityService
    {
        #region GetInstance
        private static Lazy<WineBlessActivityService> _instance = new Lazy<WineBlessActivityService>(() => new WineBlessActivityService());
        public static WineBlessActivityService GetInstance => _instance.Value;
        #endregion

        #region 仓储
        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// 送券任务表 仓储实例
        /// </summary>
        private WineBlessCouponTaskRepository wineBlessCouponTaskRep => RepositoryContainer.Resolve<WineBlessCouponTaskRepository>();
        /// <summary>
        /// 祝福接受任务表 仓储实例
        /// </summary>
        private WineBlessAcceptTaskRepository wineBlessAcceptTaskRepository => RepositoryContainer.Resolve<WineBlessAcceptTaskRepository>();
        /// <summary>
        /// 祝福活动表 仓储实例
        /// </summary>
        private WineBlessActivityRepository wineBlessActivityRepository => RepositoryContainer.Resolve<WineBlessActivityRepository>();

        #endregion

        private WineBlessRepository_Redis wineBlessRepository_Redis => RepositoryContainer.Resolve<WineBlessRepository_Redis>();
        /// <summary>
        /// 获取的待处理任务的数量
        /// </summary>
        private const int GET_BATCH_WAIT_LIMIT = 100;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int HANDLE_MAX_COUNT = 3;

        /// <summary>
        /// 发券消息通知
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public JobResponse<string> SendCouponNotify()
        {
            //获取一批待处理任务
            List<WineBlessCouponTask> wineActInformTaskList = wineBlessCouponTaskRep.GetBatchWait(GET_BATCH_WAIT_LIMIT, HANDLE_MAX_COUNT);
            if (wineActInformTaskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            //循环处理任务
            foreach (WineBlessCouponTask task in wineActInformTaskList)
            {
                //发送到MQ
                JobResponse<bool> response = SendMQ(task);

                //结束任务
                wineBlessCouponTaskRep.Finish(task.ID, response.Data, response.Message);
            }

            return JobResponse.Ok(null, $"处理完成，本次共获取 {wineActInformTaskList.Count} 条任务");
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="wineAct"></param>
        /// <returns></returns>
        private JobResponse<bool> SendMQ(WineBlessCouponTask task)
        {
            //生成消息体Model
            WineBlessCouponModel model = new WineBlessCouponModel()
            {
                MallID = task.MallID,
                UID = task.UID,
                WaBlessActDetailID = task.WaBlessActDetailID,
                FirstAcceptTime = task.FirstAcceptTime,
                RefID = task.WaBlessActDetailID.ToString() + task.UID
            };

            bool publishResult = rabbitClient.Publish<WineBlessCouponModel>(model, WebConfig.RabbitMq_ShoppingMall_YOS_WineBlessActivity, WebConfig.RabbitMq_ShoppingMall_Exchange);
            return JobResponse<bool>.Ok(publishResult, "推送消息");
        }

        /// <summary>
        /// 更新送祝福实时排名
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public JobResponse<string> UpdateBlessRank()
        {
            //获取一批待处理任务
            List<WineBlessAcceptTask> wineBlessAcceptTaskList = wineBlessAcceptTaskRepository.GetBatchWait(GET_BATCH_WAIT_LIMIT, HANDLE_MAX_COUNT);
            if (wineBlessAcceptTaskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            //循环处理任务
            foreach (WineBlessAcceptTask task in wineBlessAcceptTaskList)
            {
                var winbact = wineBlessActivityRepository.Get(t => t.MallID == task.MallID && t.UID == task.UID && t.ActConfigID == task.ActConfigID && t.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (winbact != null && winbact.LastAcceptTime.HasValue)
                {
                    //更新排名
                    var rang = wineBlessRepository_Redis.UpdateBlessSortedSetRank(winbact.ActConfigID, winbact.UID, winbact.AcceptSum, winbact.LastAcceptTime.Value);
                    if (rang != 0)
                    {
                        wineBlessActivityRepository.FindOneAndUpdate(t => t.ID == winbact.ID, WineBlessActivityRepository.Update.Set(nameof(WineBlessActivity.BlessSortNum), rang));

                        string msg = String.Format("活动配置：{0}，UID:{1}本次更新排名为{2}", winbact.ActConfigID, winbact.UID, rang);
                        wineBlessAcceptTaskRepository.Finish(task.ID, true, "UID:" + rang);
                    }
                    else
                    {
                        wineBlessAcceptTaskRepository.FailueUpdate(task.ID, "获取排名失败");
                    }
                }
                else
                {
                    wineBlessAcceptTaskRepository.FailueUpdate(task.ID, "用户当期活动不存在");
                }
            }

            return JobResponse.Ok(null, $"处理完成，本次共获取 {wineBlessAcceptTaskList.Count} 条任务");
        }

        public JobResponse ResetBlessRank()
        {
            wineBlessAcceptTaskRepository.DeleteMany(t => t.CreateTime <DateTime.Now);
            var wineblessactList = wineBlessActivityRepository.GetList(t => t.LastAcceptTime != null);
            if (wineblessactList != null)
            {

                foreach (var act in wineblessactList)
                {

                    var wineBlessAcceptTask = new WineBlessAcceptTask()
                    {
                        ActConfigID = act.ActConfigID,
                        UID = act.UID,
                        MallID = act.MallID,
                        CreateTime = DateTime.Now,
                        Count = 0,
                        IsSuccess = false
                    };
                    wineBlessAcceptTaskRepository.Insert(wineBlessAcceptTask);
                }
            }

            return new JobResponse();
        }
    }
}
