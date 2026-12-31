using Mc.HF.ContractModels;
using MongoDB.Repository;
using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Task.OrderService.Model;
using ShoppingMall.Task.Repository.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 酉无忌三五好友组局活动 service
    /// </summary>
    public class TastingActivityService
    {
        #region GetInstance
        private static Lazy<TastingActivityService> _instance = new Lazy<TastingActivityService>(() => new TastingActivityService());
        public static TastingActivityService GetInstance => _instance.Value;
        #endregion

        #region 仓储
        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// 酒局活动合成后消息通知任务表 仓储实例
        /// </summary>
        private TastingActComposedInformTaskRepository tastingActComposedInformTaskRep => RepositoryContainer.Resolve<TastingActComposedInformTaskRepository>();

        /// <summary>
        /// 酒局活动 仓储实例
        /// </summary>
        private TastingActivityRepository tastingActivityRep => RepositoryContainer.Resolve<TastingActivityRepository>();
        #endregion

        /// <summary>
        /// 获取的待处理任务的数量
        /// </summary>
        private const int GET_BATCH_WAIT_LIMIT = 100;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int HANDLE_MAX_COUNT = 3;

        /// <summary>
        /// 消息通知
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public JobResponse<string> Notify()
        {
            //获取一批待处理任务
            List<TastingActComposedInformTask> tastingActInformTaskList = tastingActComposedInformTaskRep.GetBatchWait(GET_BATCH_WAIT_LIMIT, HANDLE_MAX_COUNT);
            if (tastingActInformTaskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }

            //获取其对应的酒局活动
            List<TastingActivity> tastingActList = tastingActivityRep.GetListByIDs(tastingActInformTaskList.Select(x => x.TaID));

            //循环处理任务
            foreach (TastingActComposedInformTask task in tastingActInformTaskList)
            {
                TastingActivity tastingAct = tastingActList.FirstOrDefault(x => x.ID == task.TaID);

                //发送到MQ
                JobResponse<bool> response = SendMQ(task, tastingAct);

                //结束任务
                tastingActComposedInformTaskRep.Finish(task.ID, response.Data, response.Message);
            }

            return JobResponse.Ok(null, $"处理完成，本次共获取 {tastingActInformTaskList.Count} 条任务");
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="tastingAct"></param>
        /// <returns></returns>
        private JobResponse<bool> SendMQ(TastingActComposedInformTask task, TastingActivity tastingAct)
        {
            if (tastingAct == null)
            {
                return JobResponse<bool>.Ok(false, "未找到对应酒局活动");
            }

            //生成消息体Model
            TastingActComposedInformModel model = new TastingActComposedInformModel()
            {
                MallID = task.MallID,
                UID = task.UID,
                TaID = task.TaID,
                ComposedTime = tastingAct.ComposedTime
            };

            bool publishResult = rabbitClient.Publish<TastingActComposedInformModel>(model, WebConfig.RabbitMq_ShoppingMall_YOS_TastingActivity, WebConfig.RabbitMq_ShoppingMall_Exchange);
            return JobResponse<bool>.Ok(publishResult, "推送消息");
        }
    }
}
