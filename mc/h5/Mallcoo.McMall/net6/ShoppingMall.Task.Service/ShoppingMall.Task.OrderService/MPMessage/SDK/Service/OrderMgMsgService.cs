using ShoppingMall.Entity.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message.Mg;
using ShoppingMall.Task.Repository;
using ShoppingMall.Repository;
using System.Configuration;
using ShoppingMall.Task.OrderService.MPMessage.SDK.request;
using ShoppingMall.Enum;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity;

namespace ShoppingMall.Task.OrderService.MPMessage.SDK.Service
{
    public class OrderMgMsgService : IServiceBase
    {
        #region 仓储
        private MPMessageTaskRepository mPMessageTaskRep => RepositoryContainer.Resolve<MPMessageTaskRepository>();

        private OrderPrePickUpRecordRepository orderPrePickUpRecordRep => RepositoryContainer.Resolve<OrderPrePickUpRecordRepository>();

        #endregion
        private MPMessageTask _task;
        private MgMessageRequest request = new MgMessageRequest();
        private bool needSend = true;
        public void GetParam(MPMessageTask task, List<long> userIds)
        {
            _task = task;
            request = new MgMessageRequest();
            request.UserIds = userIds;
            needSend = true;
            if (userIds == null || userIds.Count == 0)
            {
                TaskFinish("没有配置");
                needSend = false;
                return;
            }
            var obj = JsonConvert.DeserializeObject<OrderMessageMv>(task.JsonStr);
            obj.Title = ConfigurationManager.AppSettings["OrderMessageTitle"];
            obj.PayStatus = GetPayStatusDesc(obj);
            request.Parameters = SendMgMessageHepler.OrderMessageMvToDic(obj);
            request.TemplateMsgType = MPMessageTemplateType.NewOrderNotify.ToString();
        }

        /// <summary>
        /// 获取支付状态描述
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private string GetPayStatusDesc(OrderMessageMv obj)
        {
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == obj.OrderId);
            }
            if (order == null || (order.DeliverType != DeliverType.StorePickup && order.DeliverType != DeliverType.Logistics))
            {

                return obj.PayStatus;
            }
            if (order.OrderType != OrderType.TakeOut || order.DeliverType != DeliverType.StorePickup)
            {
                obj.PayStatus += (order.DeliverType == DeliverType.StorePickup ? "（到店自提）" : "（物流）");
                return obj.PayStatus;
            }
            //餐饮订单所有商品都选择相同的
            var prePickUpRecord = orderPrePickUpRecordRep.GetRecords(order.MallID, order.OrderTradeID).FirstOrDefault();
            if (prePickUpRecord == null) { return obj.PayStatus; }
            if (prePickUpRecord.TransportForm == TransportFormType.DineIn)
            {
                obj.PayStatus += "（堂食）";

            }
            else if (prePickUpRecord.TransportForm == TransportFormType.JustInTime)
            {
                obj.PayStatus += "（及时送）";
            }
            else
            {
                obj.PayStatus += "（到店自提）";
            }
            return obj.PayStatus;
        }

        public void Send()
        {
            try
            {
                if (!needSend)
                {
                    return;
                }
                var res = SendMgMessageHepler.SendMgMessage(request);
                TaskFinish(res);
            }
            catch (Exception ex)
            {

                TaskFinish(ex.Message);
            }
        }

        public void TaskFinish(string msg)
        {
            mPMessageTaskRep.TaskFinish(_task.ID, msg, request.UserIds);
        }


    }
}
