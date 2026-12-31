using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    /// <summary>
    /// 订单受理
    /// </summary>
    public class OrderAcceptService : IServiceBase
    {
        #region 仓储
        /// <summary>
        /// ims 消息任务
        /// </summary>
        ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        /// <summary>
        /// 邀请记录
        /// </summary>
        InviteRecordRepository inviteRecordRep => RepositoryContainer.Resolve<InviteRecordRepository>();
        #endregion

        public string _routKey = "shoppingMall.orderAccept";

        public string _exchange = WebConfig.RabbitMq_ShoppingMall_Exchange;

        ImsPickUpMessageTask _task;

        OrderAcceptRequest request;

        public void GetParam(ImsPickUpMessageTask task)
        {
            _task = task;
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            request = JsonConvert.DeserializeObject<OrderAcceptRequest>(task.JsonStr, settings);
        }

        public void PublishMqMessage()
        {
            var record = inviteRecordRep.Get(x => x.UID == request.InviterID)??new Entity.Other.InviteRecord();
            //if (record == null || string.IsNullOrWhiteSpace(record.Name))
            //{
            //    imsPickUpMessageTaskRep.UpdateTime(_task.ID, "邀请人昵称不存在");
            //    return;
            //}
            request.InviterNickName = record?.Name??"";
            var result = PublishHelper.Publish(request, _routKey, _exchange);
            if (result)
            {
                TaskFinish();
            }
            else
            {
                TaskUpdate("");
            }
        }

        public void TaskFinish()
        {
            imsPickUpMessageTaskRep.TaskFinish(_task.ID);
        }

        public void TaskUpdate(string msg)
        {
            imsPickUpMessageTaskRep.TaskUpdate(_task.ID, msg);
        }
    }
}
