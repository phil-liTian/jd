using Dop.Api.AfterSaleDetail.Data;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    public abstract class IMSMessageAbstractService
    {
        ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        public string EXCHANGE = WebConfig.RabbitMq_ShoppingMall_Exchange;

        public abstract string GetRouteKey();


        public JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };


        public void PublishMessage(ImsPickUpMessageTask task, RequestBase request)
        {
            var result = PublishHelper.Publish(request, GetRouteKey(), EXCHANGE);
            if (result)
            {
                TaskFinish(task.ID);
            }
            else
            {
                TaskUpdate(task.ID, "推送失败");
            }
        }


        public void TaskFinish(string taskId)
        {
            imsPickUpMessageTaskRep.TaskFinish(taskId);
        }

        public void TaskUpdate(string taskId, string msg)
        {
            imsPickUpMessageTaskRep.TaskUpdate(taskId, msg);
        }
    }
}
