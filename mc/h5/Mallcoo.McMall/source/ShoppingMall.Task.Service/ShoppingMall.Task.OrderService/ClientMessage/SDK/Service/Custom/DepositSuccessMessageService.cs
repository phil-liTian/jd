using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message.Custom;
using ShoppingMall.Entity.Task;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request.Custom;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service.Custom
{
    public class DepositSuccessMessageService : IServiceBase
    {
        #region 仓储
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        private static MsgAuthApplyRecordRepository msgAuthApplyRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();
        #endregion


        private ClientMessageTask _task = null;

        private DepositSuccessMessageRequest request = null;

        /// <summary>
        /// 订阅消息授权Id
        /// </summary>
        private string authApplyId = "";

        public void GetParam(ClientMessageTask task)
        {
            _task = task;
            request = new DepositSuccessMessageRequest();

            if (task != null && !string.IsNullOrEmpty(task.JsonStr))
            {
                var m = JsonConvert.DeserializeObject<DepositSuccessMessageMv>(task.JsonStr);
                if (m == null || string.IsNullOrWhiteSpace(m.OrderNo))
                {
                    throw new Exception("任务数据有问题");
                }


                request.MallId = request.mallid = m.MallID;
                request.orderno = m.OrderNo;
                request.depositdate = m.DepositDate.ToString("yyyy-MM-dd HH:mm:ss");
                request.UserId = m.UID;
                request.productname = m.ProductName;
                request.depositname = m.DepositName;

                authApplyId = msgAuthApplyRecordRep.GetOne(x => x.MallId == m.MallID && x.UID == m.UID && x.TargetId == m.OrderID && x.SubscribeMsgNode == Enum.SubscribeMsgNodeType.Custom_Pay && x.Status == Mallcoo.Lib.Enum.Status.Normal)?.AuthApplyId ?? "";
            }
        }

        public void SendClientMessage()
        {
            try
            {
                var res = SendMessageHelper<DepositSuccessMessageRequest>.Send(request, authApplyId: authApplyId);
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
