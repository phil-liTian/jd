using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    public class UserAddressChangeService : IServiceBase
    {
        #region 仓储
        ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep=> RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();
        #endregion

        public string _routKey = WebConfig.RabbitMq_ShoppingMall_UserAddressChange_RouteKey;

        public string _exchange = WebConfig.RabbitMq_ShoppingMall_Exchange;

        ImsPickUpMessageTask _task;

        UserAddressChangeRequest request;

        public void GetParam(ImsPickUpMessageTask task)
        {
            _task = task;
            request = JsonConvert.DeserializeObject<UserAddressChangeRequest>(task.JsonStr);
        }

        public void PublishMqMessage()
        {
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
