using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.Entity.Task;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service
{
    /// <summary>
    /// 售后订单审核消息通知
    /// </summary>
    public class AfterSaleApproveMessageService : IServiceBase
    {
        #region 仓储
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        private static MsgAuthApplyRecordRepository msgAuthApplyRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();
        #endregion
        private ClientMessageTask _task = null;
        private AfterSaleApproveMessageRequest request = null;

        /// <summary>
        /// 订阅消息授权Id
        /// </summary>
        private string authApplyId = "";

        public void GetParam(ClientMessageTask task)
        {
            _task = task;
            request = new AfterSaleApproveMessageRequest();

            if (task != null && !string.IsNullOrEmpty(task.JsonStr))
            {
                var m = JsonConvert.DeserializeObject<AfterSaleApproveMessageMv>(task.JsonStr);
                if (m == null || m.OrderID == 0)
                {
                    throw new Exception("任务数据有问题");
                }
               

                request.MallId = request.mallid = m.MallID;
                request.orderid = m.OrderID;
                request.orderno = m.OrderNo;
                request.applytime = m.Time;
                request.UserId = m.UID;
                request.productname = m.ProductName;
                request.price = Web.Util.ProductHelper.GetPriceDesc(m.Price,m.Point);

                authApplyId = msgAuthApplyRecordRep.GetOne(x => x.MallId == m.MallID&&x.UID==m.UID&&x.TargetId== m.ReturnOrderID&&x.SubscribeMsgNode==Enum.SubscribeMsgNodeType.Apply_Refund && x.Status == Mallcoo.Lib.Enum.Status.Normal)?.AuthApplyId ?? "";
            }
        }

        public void SendClientMessage()
        {
            try
            {
                var res = SendMessageHelper<AfterSaleApproveMessageRequest>.Send(request,authApplyId: authApplyId);
                TaskFinish(res);
            }
            catch (Exception ex)
            {
                TaskFinish(ex.Message);
            }
        }

        public void TaskFinish(string msg)
        {
            clientMessageTaskRep.TaskFinish(_task.ID, msg);
        }

    }
}
