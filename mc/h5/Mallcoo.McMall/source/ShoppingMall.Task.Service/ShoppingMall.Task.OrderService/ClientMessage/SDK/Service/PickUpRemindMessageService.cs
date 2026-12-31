using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service
{
    /// <summary>
    /// 自提到期提醒
    /// </summary>
    public class PickUpRemindMessageService
    {
        #region 仓储
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientPickUpRemindMsgTaskRepository rep => MongoDB.Repository.RepositoryContainer.Resolve<ClientPickUpRemindMsgTaskRepository>();

        private static MsgAuthApplyRecordRepository msgAuthApplyRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        #endregion

        private ClientPickUpRemindMsgTask _task = null;
        private PickUpRemindMessageRequest request = null;
        //是否全部推送
        private bool isAllPush = false;
        //是否需要推送
        private bool needPush = true;

        /// <summary>
        /// 订阅消息授权Id
        /// </summary>
        private string authApplyId = "";

        /// <summary>
        /// 获取接口参数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public void GetParam(ClientPickUpRemindMsgTask task)
        {
            needPush = true;
            isAllPush = false;
            _task = task;
            request = new PickUpRemindMessageRequest();
            request.MallId = task.MallID;
            request.UserId = task.UserID;
            var items = task.Items.Where(o => o.Status != Mallcoo.Lib.Enum.Status.Deleted).OrderBy(o => o.ExecutTime).ToList();
            if (items.Count == 0)
            {
                isAllPush = true;
                TaskFinish("无可待提货商品");
                needPush = false;
                return;
            }
           //获取需要推送的订单商品数据
            var executItems = items.Where(o => o.ExecutTime <= DateTime.Now && o.Status == Mallcoo.Lib.Enum.Status.Normal).OrderBy(o => o.ExecutTime).ToList();
            isAllPush = items.Count == executItems.Count;
            if (executItems.Count == 0 && isAllPush) {
                TaskFinish("无可待提货商品");
                needPush = false;
                return;
            } else if (executItems.Count == 0) {
                needPush = false;
                return;
            }
            var productName = string.Join(";", executItems.Select(t => t.ProductName));
            var pickupAddress = string.Join(";", executItems.Select(t => t.PickUpAddress).Distinct());
            executItems.ForEach(x =>
            {
                x.Status = Mallcoo.Lib.Enum.Status.Deleted;
            });
            request.orderid = task.OrderID;
            request.orderno = task.OrderNO;
            request.productname = productName;
            request.pickupexptime = executItems.FirstOrDefault().PickUpExpire.ToString("yyyy-MM-dd HH:mm:ss");
            request.pickupaddress = pickupAddress;
            request.mallid = task.MallID;

            long orderTradeId = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTradeId = work.OrderRep.Get(x => x.ID == task.OrderID)?.OrderTradeID ?? 0;
            }
            authApplyId = msgAuthApplyRecordRep.GetOne(x => x.MallId == task.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.UID == task.UserID && x.TargetId == orderTradeId && x.SubscribeMsgNode == Enum.SubscribeMsgNodeType.Apply_Refund)?.AuthApplyId ?? "";
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public void SendClientMessage()
        {
            if (!needPush)
            {
                return;
            }
            try
            {
                var res = SendMessageHelper<PickUpRemindMessageRequest>.Send(request, authApplyId);
                TaskFinish(res);
            }
            catch (Exception ex)
            {
                TaskFinish(ex.Message);
            }
        }


        /// <summary>
        /// 任务结束
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="msg"></param>
        public void TaskFinish(string msg)
        {
            if (isAllPush)
            {
                rep.TaskAllFinish(_task, msg);
            }
            else
            {
                rep.TaskPartFinish(_task, msg);
            }
        }
    }
}
