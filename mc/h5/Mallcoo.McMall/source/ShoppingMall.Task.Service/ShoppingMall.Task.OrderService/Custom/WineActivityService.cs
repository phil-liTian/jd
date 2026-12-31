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
    public class WineActivityService
    {
        #region GetInstance
        private static Lazy<WineActivityService> _instance = new Lazy<WineActivityService>(() => new WineActivityService());
        public static WineActivityService GetInstance => _instance.Value;
        #endregion

        #region 仓储
        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// 酒局活动合成后消息通知任务表 仓储实例
        /// </summary>
        private WineActComposedInformTaskRepository winActComposedInformTaskRep => RepositoryContainer.Resolve<WineActComposedInformTaskRepository>();

        /// <summary>
        /// 酒局活动 仓储实例
        /// </summary>
        private WineActivityRepository wineActivityRep => RepositoryContainer.Resolve<WineActivityRepository>();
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
            List<WineActComposedInformTask> wineActInformTaskList = winActComposedInformTaskRep.GetBatchWait(GET_BATCH_WAIT_LIMIT, HANDLE_MAX_COUNT);
            if (wineActInformTaskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }

            //获取其对应的酒局活动
            List<WineActivity> wineActList = wineActivityRep.GetListByIDs(wineActInformTaskList.Select(x => x.WaID));

            //循环处理任务
            foreach (WineActComposedInformTask task in wineActInformTaskList)
            {
                WineActivity wineAct = wineActList.FirstOrDefault(x => x.ID == task.WaID);

                //发送到MQ
                JobResponse<bool> response = SendMQ(task, wineAct);

                //结束任务
                winActComposedInformTaskRep.Finish(task.ID, response.Data, response.Message);
            }

            return JobResponse.Ok(null, $"处理完成，本次共获取 {wineActInformTaskList.Count} 条任务");
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="wineAct"></param>
        /// <returns></returns>
        private JobResponse<bool> SendMQ(WineActComposedInformTask task, WineActivity wineAct)
        {
            if (wineAct == null)
            {
                return JobResponse<bool>.Ok(false, "未找到对应酒局活动");
            }

            //生成消息体Model
            WineActComposedInformModel model = new WineActComposedInformModel()
            {
                MallID = task.MallID,
                UID = task.UID,
                WaID = task.WaID,
                ComposedTime = wineAct.ComposedTime
            };

            bool publishResult = rabbitClient.Publish<WineActComposedInformModel>(model, WebConfig.RabbitMq_ShoppingMall_YOS_WineActivity, WebConfig.RabbitMq_ShoppingMall_Exchange);
            return JobResponse<bool>.Ok(publishResult, "推送消息");
        }
    }
}
