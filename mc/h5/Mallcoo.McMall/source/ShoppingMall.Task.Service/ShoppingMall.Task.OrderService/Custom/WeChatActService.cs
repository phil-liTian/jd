using Mc.HF.ContractModels;
using Mc.PayCenter.Enum.Common;
using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.JDAct;
using ShoppingMall.Entity.Custom.WeChat;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Task.OrderService.Model.Custom;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.LaXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 加企微送券活动
    /// </summary>
    public class WeChatActService
    {
        #region GetInstance

        private static Lazy<WeChatActService> _instance = new Lazy<WeChatActService>(() => new WeChatActService());
        public static WeChatActService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private WeChatActService() { }

        #endregion


        #region 仓储
        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// 送券任务表 仓储实例
        /// </summary>
        private WCActAddedInformTaskRepository wcActAddedInformTaskRep => RepositoryContainer.Resolve<WCActAddedInformTaskRepository>();
        private JDActAddedInformTaskRepository jDActAddedInformTaskRep => RepositoryContainer.Resolve<JDActAddedInformTaskRepository>();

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
        /// 推送消息通知
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> SendNotify() {

            //获取一批待处理任务
            List<WeChatActAddedInformTask> taskList = wcActAddedInformTaskRep.GetBatchWait(GET_BATCH_WAIT_LIMIT, HANDLE_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            //循环处理任务
            foreach (WeChatActAddedInformTask task in taskList)
            {
                //发送到MQ
                JobResponse<bool> response = SendMQ(task);

                //结束任务
                wcActAddedInformTaskRep.Finish(task.ID, response.Data?Enum.Custom.ExecuteStatusEnum.ExecuteSuccess:Enum.Custom.ExecuteStatusEnum.WaitExecute, response.Message);
            }

            return JobResponse.Ok(null, $"处理完成，本次共获取 {taskList.Count} 条任务");
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="wineAct"></param>
        /// <returns></returns>
        private JobResponse<bool> SendMQ(WeChatActAddedInformTask task)
        {
            //生成消息体Model
            WeChatActNotifyModel model = new WeChatActNotifyModel()
            {
                MallID = task.MallID,
                UID = task.UID,
                NickName = task.NickName,
                NotifyTime = task.CreateTime
            };

            bool publishResult = rabbitClient.Publish<WeChatActNotifyModel>(model, WebConfig.RabbitMq_ShoppingMall_YOS_WeChatActivity, WebConfig.RabbitMq_ShoppingMall_Exchange);
            return JobResponse<bool>.Ok(publishResult, "推送消息");
        }


        /// <summary>
        /// 推送消息通知(京东)
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> SendNotifyForJD()
        {

            //获取一批待处理任务
            List<JDActAddedInformTask> taskList = jDActAddedInformTaskRep.GetBatchWait(GET_BATCH_WAIT_LIMIT, HANDLE_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            //循环处理任务
            foreach (JDActAddedInformTask task in taskList)
            {
                //发送到MQ
                JobResponse<bool> response = SendMQForJD(task);

                //结束任务
                jDActAddedInformTaskRep.Finish(task.ID, response.Data ? Enum.Custom.ExecuteStatusEnum.ExecuteSuccess : Enum.Custom.ExecuteStatusEnum.WaitExecute, response.Message);
            }

            return JobResponse.Ok(null, $"处理完成，本次共获取 {taskList.Count} 条任务");
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="wineAct"></param>
        /// <returns></returns>
        private JobResponse<bool> SendMQForJD(JDActAddedInformTask task)
        {
            //生成消息体Model
            WeChatActNotifyModel model = new WeChatActNotifyModel()
            {
                MallID = task.MallID,
                UID = task.UID,
                NickName = task.NickName,
                NotifyTime = task.CreateTime
            };

            bool publishResult = rabbitClient.Publish<WeChatActNotifyModel>(model, WebConfig.RabbitMq_ShoppingMall_YOS_WeChatJDActivity, WebConfig.RabbitMq_ShoppingMall_Exchange);
            return JobResponse<bool>.Ok(publishResult, "推送消息");
        }
    }
}
