using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service
{
    public class GroupFailMessageService : IServiceBase
    {
        #region 仓储
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        /// <summary>
        /// 拼团订单仓储
        /// </summary>
        static GroupOrderRepository gOrderRep => ShoppingMall.Repository.RepositoryContainer.Resolve<GroupOrderRepository>();

        /// <summary>
        /// 拼团参与者仓储
        /// </summary>
        static GroupJoinRepository gJoinRep => ShoppingMall.Repository.RepositoryContainer.Resolve<GroupJoinRepository>();

        private static MsgAuthApplyRecordRepository msgAuthApplyRecordRepo => MongoDB.Repository.RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        #endregion

        private ClientMessageTask _task = null;
        private List<GroupFailMessageRequest> requests = new List<GroupFailMessageRequest>();

        /// <summary>
        /// 订阅消息授权Id
        /// </summary>
        private List<Tuple<long, string>> authApplyIdList = null;
        public void GetParam(ClientMessageTask task)
        {
            _task = task;
            if (task != null && !string.IsNullOrEmpty(task.JsonStr))
            {
                authApplyIdList = new List<Tuple<long, string>>();
                var m = JsonConvert.DeserializeObject<GroupMessageMv>(task.JsonStr);
                if (m == null || m.GOrderID==0)
                {
                    throw new Exception("任务数据有问题");
                }
                #region 基础数据获取和校验

                var gOrder = gOrderRep.Get(m.GOrderID);
                if (gOrder == null)
                {
                    throw new Exception("未找到状态为拼团成功的拼团订单数据");
                }

                var gJoins = gJoinRep.GetList(x => x.GroupOrderNo == gOrder.GroupOrderNo && x.JoinStatus == Enum.JoinStatus.Success);

                var orderDetails = new List<OrderDetail>();
                var orderNos = gJoins.Select(x => x.OrderNo).ToList();
                using (EFContext context = new EFContext())
                {
                    orderDetails = context.OrderDetails.Where(o => orderNos.Contains(o.OrderNo) && o.OrderMode == Enum.OrderMode.Order).ToList();
                }

                #endregion
                List<long> orderTradeIds = orderDetails.Select(x => x.OrderTradeID).ToList();
                List<long> uids = requests.Select(x => x.UserId).ToList();
                var msgRecords = msgAuthApplyRecordRepo.GetList(x => x.MallId == task.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && uids.Contains(x.UID) && orderTradeIds.Contains(x.TargetId) && x.SubscribeMsgNode == Enum.SubscribeMsgNodeType.GroupOrder_Pay);
                foreach (var orderDetail in orderDetails)
                {
                    var pricedesc = ProductHelper.GetPriceDesc(orderDetail.SubTotalPrice, orderDetail.SubTotalPoints);

                    #region 拼团消息模板参数

                    GroupFailMessageRequest request = new GroupFailMessageRequest()
                    {
                        mallid = orderDetail.MallID,
                        MallId = orderDetail.MallID,
                        orderid = orderDetail.OrderID,
                        pricedesc = pricedesc,
                        refundpricedesc= pricedesc,
                        productname = orderDetail.ProductName,
                        UserId = orderDetail.UID
                    };

                    #endregion

                    requests.Add(request);

                    var authApplyId = msgRecords.FirstOrDefault(x => x.TargetId == orderDetail.OrderTradeID && x.UID == orderDetail.UID)?.AuthApplyId ?? "";
                    authApplyIdList.Add(new Tuple<long, string>(orderDetail.UID,authApplyId));

                }

               
            }
        }


        public void SendClientMessage()
        {
            try
            {
                foreach (var request in requests)
                {
                    var res = SendMessageHelper<GroupFailMessageRequest>.Send(request, authApplyIdList.FirstOrDefault(x=>x.Item1==request.UserId)?.Item2??"");
                    
                }

                TaskFinish("");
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
