using Newtonsoft.Json;
using ShoppingMall.ContractModel.ShoppingService.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service
{
    /// <summary>
    /// 自提订单备货消息通知
    /// </summary>
    public class PickUpOrderMessageService : IServiceBase
    {
        #region 仓储
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        /// <summary>
        /// 订单自提明细
        /// </summary>
        private static OrderDetailPickUpRepository orderDetailPickUpRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        /// <summary>
        ///自提点配置
        /// </summary>
        private static StorePickUpConfigRepository storePickUpConfigRep => RepositoryContainer.Resolve<StorePickUpConfigRepository>();

        /// <summary>
        /// 省市区
        /// </summary>
        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();


        private static MsgAuthApplyRecordRepository msgAuthApplyRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        #endregion

        private ClientMessageTask _task = null;
        private PickUpOrderMessageRequest request = null;

        /// <summary>
        /// 订阅消息授权Id
        /// </summary>
        private string authApplyId = "";

        /// <summary>
        /// 获取接口参数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public void GetParam(ClientMessageTask task)
        {
            _task = task;
            request = new PickUpOrderMessageRequest();

            if (task != null && !string.IsNullOrEmpty(task.JsonStr))
            {
                var m = JsonConvert.DeserializeObject<PickUpOrderMessageMv>(task.JsonStr);
                if (m == null || string.IsNullOrEmpty(m.OrderNo))
                {
                    throw new Exception("任务数据有问题");
                }
                var order = new Order();
                IEnumerable<OrderDetail> orderDetails = new List<OrderDetail>();
                using (EFContext context = new EFContext())
                {
                    order = context.Orders.FirstOrDefault(o => o.OrderNo == m.OrderNo);
                    orderDetails = context.OrderDetails.Where(o => o.OrderID == order.ID && o.OrderMode == Enum.OrderMode.Order).ToList();
                }
                //取时间最接近的一条
                var pickUpDetail = orderDetailPickUpRep.Get(o => o.OrderID == order.ID && o.StorePickUpConfigID != 0, sortExp: x => x.PickUpExpire, sortType: MongoDB.Repository.SortType.Ascending);

                request.MallId = request.mallid = order.MallID;
                request.orderid = order.ID;
                request.orderno = order.OrderNo;
                request.ordertime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                request.UserId = order.UID;
                //超过3个省略加'等'字
                request.productname = orderDetails.Count() > 3 ? string.Join(";", orderDetails.Select(o => o.ProductName + "(" + o.PropertyValueNames + ")").Take(3)) + "等" : string.Join(";", orderDetails.Select(o => o.ProductName + "(" + o.PropertyValueNames + ")"));
                request.pickupexptime = pickUpDetail?.PickUpExpire?.ToString("yyyy-MM-dd HH:mm:ss") ?? "无";
                if (pickUpDetail != null)
                {
                    //var query = storePickUpConfigRep.Get(o => o.ID == pickUpDetail.StorePickUpConfigID);
                    //if (query != null)
                    //{
                    //    var regionList = regionRep.GetList(o => o.ID == (int)query.ProvinceID || o.ID == (int)query.CityID || o.ID == (int)query.DistrictID);
                    //    var region = regionList.ToDictionary(o => o.ID);
                    //    if (region.ContainsKey((int)query.ProvinceID))
                    //    {
                    //        request.pickupaddress += region[(int)query.ProvinceID].Name;
                    //    }
                    //    if (region.ContainsKey((int)query.CityID))
                    //    {
                    //        request.pickupaddress += region[(int)query.CityID].Name;
                    //    }
                    //    if (region.ContainsKey((int)query.DistrictID))
                    //    {
                    //        request.pickupaddress += region[(int)query.DistrictID].Name;
                    //    }
                    //}
                    request.pickupaddress = pickUpDetail.ProvinceName + pickUpDetail.CityName + pickUpDetail.DistrictName + pickUpDetail.Address;
                    var orderDetail = orderDetails.FirstOrDefault(o => o.ID == pickUpDetail.OrderDetailID);
                    if (orderDetail != null)
                        request.productname = orderDetail.ProductName + "(" + orderDetail.PropertyValueNames + ")";
                }
                if (string.IsNullOrEmpty(request.pickupaddress))
                {
                    request.pickupaddress = "无";
                }

                long orderTradeId = order.OrderTradeID;

                authApplyId = msgAuthApplyRecordRep.GetOne(x => x.MallId == order.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal
                && x.UID == order.UID && x.TargetId == orderTradeId && x.SubscribeMsgNode == Enum.SubscribeMsgNodeType.Order_Pay)?.AuthApplyId ?? "";
            }

        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public void SendClientMessage()
        {
            try
            {
                var res = SendMessageHelper<PickUpOrderMessageRequest>.Send(request, authApplyId);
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
            clientMessageTaskRep.TaskFinish(_task.ID, msg);
        }
    }
}
