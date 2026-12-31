using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Entity.Other;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    /// <summary>
    /// 获取补充定时消息推送的执行时间
    /// </summary>
    public class ClientMsgService
    {
        #region 仓储
        /// <summary>
        /// 提货到期提醒
        /// </summary>
        private static ClientPickUpRemindMsgTaskRepository rep => RepositoryContainer.Resolve<ClientPickUpRemindMsgTaskRepository>();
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
        private static RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();

        /// <summary>
        /// 提货开始提醒
        /// </summary>
        private static ClientPickUpStartRemindMsgRepository pickUpStartRemindMsgRep => RepositoryContainer.Resolve<ClientPickUpStartRemindMsgRepository>();
        #endregion
        /// <summary>
        /// 消息业务模块
        /// </summary>
        private static string BUSINESS_MODULE_ID = "shoppingmall";

        /// <summary>
        /// 消息业务节点 提货提醒
        /// </summary>
        private static string BUSINESS_NODE_PICKUPREMINDER = "pickupreminder";

        /// <summary>
        /// 消息业务节点 提货开始提醒
        /// </summary>
        private static string BUSINESS_NODE_PICKUPSTARTREMINDER = "pickupstartremind";

        /// <summary>
        /// C端发送消息任务
        /// </summary>
        public static void Job()
        {

            ClientPickUpRemindMsgTask task = GetTask();
            if (task == null)
            {
                return;
            }
            //补充任务数据数据
            ReplenishTaskData(task);
        }
        /// <summary>
        /// 获取发送数据
        /// </summary>
        /// <returns></returns>
        private static ClientPickUpRemindMsgTask GetTask()
        {
            return rep.Get(o => o.Status == Mallcoo.Lib.Enum.Status.Normal && (o.Items == null || o.Items.Count == 0));
        }

        /// <summary>
        /// 补充任务数据
        /// </summary>
        private static void ReplenishTaskData(ClientPickUpRemindMsgTask task)
        {
            var order = new Order();
            Dictionary<long, OrderDetail> orderDetails = new Dictionary<long, OrderDetail>();
            using (EFContext context = new EFContext())
            {
                //查找订单没有交易完成与自动关闭的订单
                order = context.Orders.FirstOrDefault(o => o.MallID == task.MallID && o.ID == task.OrderID && o.OrderStatus != Enum.OrderStatus.Accomplished && o.OrderStatus != Enum.OrderStatus.SystemClose);
                orderDetails = context.OrderDetails.Where(o => o.OrderID == task.OrderID && o.OrderMode == Enum.OrderMode.Order && o.Status == Mallcoo.Lib.Enum.Status.Normal && o.OrderDetailStatus != Enum.OrderDetailStatus.SystemClose && o.OrderDetailStatus != Enum.OrderDetailStatus.Refunded && o.OrderDetailStatus != Enum.OrderDetailStatus.RefundAudited).ToDictionary(x => x.ID);
            }

            var msgConfigs = MessageConfigService.GetInstance.GetConfigs(new List<long> { task.MallID });

            SetPickUpRemindData(task, order, orderDetails, msgConfigs);

            SetPickUpStartRemindData(task, order, orderDetails, msgConfigs);

        }
        #region 提货到期提醒
        /// <summary>
        /// 获取提货到期提醒
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        private static void SetPickUpRemindData(ClientPickUpRemindMsgTask task, Order order, Dictionary<long, OrderDetail> orderDetails, List<Entity.Other.MessageConfig> msgConfigs)
        {

            if (order == null)
            {
                TaskFinlish(task, "没有找到订单信息");
                return;
            }
            try
            {
                bool haveLocalConfig = GetLocalConfig(task, order, orderDetails, msgConfigs);
                if (!haveLocalConfig)
                {
                    //获取消息模板配置
                    var configDict = SDK.SendMessageHelper.GetMessageTemplate(task.MallID, BUSINESS_MODULE_ID, BUSINESS_NODE_PICKUPREMINDER);
                    if (configDict.Count == 0)
                    {
                        TaskFinlish(task, "没有找到推送配置");
                        return;
                    }
                    GetTaskItem(task, order, orderDetails, configDict);
                }

                if (task.Items.Count == 0)
                {
                    TaskFinlish(task, "无可待提货商品");
                    return;
                }

                //推送时间直接过期的不推送
                if (task.Items.Where(o => o.Status != Mallcoo.Lib.Enum.Status.Deleted).Count() == 0)
                {
                    TaskFinlish(task, "推送时间过期");
                    return;
                }
                TaskUpdate(task);
            }
            catch (Exception e)
            {
                TaskFinlish(task, e.Message);
            }
        }

        private static bool GetLocalConfig(ClientPickUpRemindMsgTask task, Order order, Dictionary<long, OrderDetail> orderDetails, List<MessageConfig> msgConfigs)
        {
            var config = msgConfigs.FirstOrDefault(x => x.MallId == task.MallID)?.Configs?.FirstOrDefault(x => x.MessageType == Enum.ClientMessageType.PickUpExpire) ?? null;
            if (config == null)
            {
                return false;
            }
            task.UserID = order.UID;
            task.Items = new List<Item>();
            var orderDetailIds = new List<long>();
            orderDetailIds = orderDetails.Select(o => o.Key).ToList();
            var pickUpDetails = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID && orderDetailIds.Contains(o.OrderDetailID) && o.PickUpStatus != Enum.PickUpStatusEnum.NoUse && o.PickUpStatus != Enum.PickUpStatusEnum.Used && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefounding && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefound && o.StorePickUpConfigID != 0 && o.PickUpExpire.HasValue);
            Dictionary<long, string> pickUpAddressDict = new Dictionary<long, string>();
            foreach (var item in pickUpDetails)
            {
                var address = pickUpAddressDict.ContainsKey(item.StorePickUpConfigID) ? pickUpAddressDict[item.StorePickUpConfigID] : GetPickUpAddress(item);
                var executTime = ClientMessage.SDK.SendMessageHelper.GetExecuteTime(config, item.PickUpExpire.Value);
                if (!executTime.HasValue) { continue; }
                var orderDeatil = orderDetails.ContainsKey(item.OrderDetailID) ? orderDetails[item.OrderDetailID] : null;
                if (orderDeatil == null)
                {
                    continue;
                }
                task.Items.Add(new Item
                {
                    OrderDetailID = item.OrderDetailID,
                    PickUpAddress = address,
                    PickUpExpire = item.PickUpExpire.Value,
                    ProductName = orderDetails[item.OrderDetailID].ProductName + "(" + orderDetails[item.OrderDetailID].PropertyValueNames + ")",
                    ExecutTime = executTime.Value,
                    //过了推送时间的就不推送了; 超过自提过期时间也不推送
                    Status = (executTime < DateTime.Now.AddMinutes(-5) || executTime > item.PickUpExpire.Value) ? Mallcoo.Lib.Enum.Status.Deleted : (orderDeatil.OrderDetailStatus == Enum.OrderDetailStatus.Refunding ? Mallcoo.Lib.Enum.Status.Freezed : Mallcoo.Lib.Enum.Status.Normal)
                });
            }
            return true;
        }

        /// <summary>
        /// 获取task的Item
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <param name="configDict"></param>
        private static void GetTaskItem(ClientPickUpRemindMsgTask task, Order order, Dictionary<long, OrderDetail> orderDetails, Dictionary<string, string> configDict)
        {
            task.UserID = order.UID;
            task.Items = new List<Item>();
            var orderDetailIds = new List<long>();
            orderDetailIds = orderDetails.Select(o => o.Key).ToList();
            var pickUpDetails = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID && orderDetailIds.Contains(o.OrderDetailID) && o.PickUpStatus != Enum.PickUpStatusEnum.NoUse && o.PickUpStatus != Enum.PickUpStatusEnum.Used && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefounding && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefound && o.StorePickUpConfigID != 0 && o.PickUpExpire.HasValue);
            Dictionary<long, string> pickUpAddressDict = new Dictionary<long, string>();
            foreach (var item in pickUpDetails)
            {
                var address = pickUpAddressDict.ContainsKey(item.StorePickUpConfigID) ? pickUpAddressDict[item.StorePickUpConfigID] : GetPickUpAddress(item);
                var executTime = ClientMessage.SDK.SendMessageHelper.GetExecuteTime(configDict, item.PickUpExpire.Value);
                if (!executTime.HasValue) { continue; }
                var orderDeatil = orderDetails.ContainsKey(item.OrderDetailID) ? orderDetails[item.OrderDetailID] : null;
                if (orderDeatil == null)
                {
                    continue;
                }
                task.Items.Add(new Item
                {
                    OrderDetailID = item.OrderDetailID,
                    PickUpAddress = address,
                    PickUpExpire = item.PickUpExpire.Value,
                    ProductName = orderDetails[item.OrderDetailID].ProductName + "(" + orderDetails[item.OrderDetailID].PropertyValueNames + ")",
                    ExecutTime = executTime.Value,
                    //过了推送时间的就不推送了; 超过自提过期时间也不推送
                    Status = (executTime < DateTime.Now.AddMinutes(-5) || executTime > item.PickUpExpire.Value) ? Mallcoo.Lib.Enum.Status.Deleted : (orderDeatil.OrderDetailStatus == Enum.OrderDetailStatus.Refunding ? Mallcoo.Lib.Enum.Status.Freezed : Mallcoo.Lib.Enum.Status.Normal)
                });
            }
        }

        /// <summary>
        /// 任务失败
        /// </summary>
        /// <param name="task"></param>
        /// <param name="msg"></param>
        /// <param name="count"></param>
        private static void TaskFinlish(ClientPickUpRemindMsgTask task, string msg)
        {
            rep.UpdateOne(o => o.ID == task.ID, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.Items, task.Items).Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="task"></param>
        private static void TaskUpdate(ClientPickUpRemindMsgTask task)
        {
            rep.UpdateOne(o => o.ID == task.ID, x => x.Set(t => t.Items, task.Items)
                  .Set(t => t.UserID, task.UserID)
                  .Set(t => t.UpdateTime, DateTime.Now));
        }
        #endregion

        #region 提货开始提醒
        /// <summary>
        /// 获取提货到期提醒
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        private static void SetPickUpStartRemindData(ClientPickUpRemindMsgTask task, Order order, Dictionary<long, OrderDetail> orderDetails, List<MessageConfig> msgConfigs)
        {

            if (order == null)
            {
                return;
            }
            var _task = new ClientPickUpStartRemindMsgTask();
            try
            {
                _task.MallID = task.MallID;
                _task.OrderID = task.OrderID;
                _task.OrderNO = task.OrderNO;
                _task.UserID = task.UserID;
                _task.CreateTime = _task.UpdateTime = DateTime.Now;

                //先获取本地消息推送配置 
                bool haveLocalConfig = GetLocalConfigPickUpStart(_task, order, orderDetails, msgConfigs);
                if (!haveLocalConfig)
                {
                    //获取消息模板配置
                    var configDict = SDK.SendMessageHelper.GetMessageTemplate(task.MallID, BUSINESS_MODULE_ID, BUSINESS_NODE_PICKUPSTARTREMINDER);
                    if (configDict.Count == 0)
                    {
                        _task.Status = Mallcoo.Lib.Enum.Status.Deleted;
                        _task.Msg = "没有找到推送配置";
                        pickUpStartRemindMsgRep.Insert(_task);
                        return;
                    }
                    GetTaskItem(_task, order, orderDetails, configDict);
                }

                if (_task.Items.Count == 0)
                {
                    _task.Status = Mallcoo.Lib.Enum.Status.Deleted;
                    _task.Msg = "无可待提货商品";
                    pickUpStartRemindMsgRep.Insert(_task);
                    return;
                }

                //推送时间直接过期的不推送
                if (_task.Items.Where(o => o.Status != Mallcoo.Lib.Enum.Status.Deleted).Count() == 0)
                {
                    _task.Status = Mallcoo.Lib.Enum.Status.Deleted;
                    _task.Msg = "推送时间过期";
                    pickUpStartRemindMsgRep.Insert(_task);
                    return;
                }
                pickUpStartRemindMsgRep.Insert(_task);
            }
            catch (Exception e)
            {
                _task.Status = Mallcoo.Lib.Enum.Status.Deleted;
                _task.Msg = e.Message;
                pickUpStartRemindMsgRep.Insert(_task);
                return;
            }
        }

        private static bool GetLocalConfigPickUpStart(ClientPickUpStartRemindMsgTask task, Order order, Dictionary<long, OrderDetail> orderDetails, List<MessageConfig> msgConfigs)
        {
            var config = msgConfigs.FirstOrDefault(x => x.MallId == task.MallID)?.Configs?.FirstOrDefault(x => x.MessageType == Enum.ClientMessageType.PickUpRemind) ?? null;
            if (config == null)
            {
                return false;
            }
            task.UserID = order.UID;
            task.Items = new List<PickUpItem>();
            var orderDetailIds = new List<long>();
            orderDetailIds = orderDetails.Select(o => o.Key).ToList();
            var pickUpDetails = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID && orderDetailIds.Contains(o.OrderDetailID) && o.PickUpStatus != Enum.PickUpStatusEnum.NoUse && o.PickUpStatus != Enum.PickUpStatusEnum.Used && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefounding && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefound && o.StorePickUpConfigID != 0 && o.PickUpExpire.HasValue);
            Dictionary<long, string> pickUpAddressDict = new Dictionary<long, string>();
            foreach (var item in pickUpDetails)
            {
                var address = pickUpAddressDict.ContainsKey(item.StorePickUpConfigID) ? pickUpAddressDict[item.StorePickUpConfigID] : GetPickUpAddress(item);
                var executTime = ClientMessage.SDK.SendMessageHelper.GetExecuteTime(config, item.PickUpStartDate);
                if (!executTime.HasValue) { continue; }
                var orderDeatil = orderDetails.ContainsKey(item.OrderDetailID) ? orderDetails[item.OrderDetailID] : null;
                if (orderDeatil == null)
                {
                    continue;
                }
                task.Items.Add(new PickUpItem
                {
                    OrderDetailID = item.OrderDetailID,
                    PickUpAddress = address,
                    PickUpExpire = item.PickUpExpire.Value,
                    ProductName = orderDetails[item.OrderDetailID].ProductName + "(" + orderDetails[item.OrderDetailID].PropertyValueNames + ")",
                    ExecutTime = executTime.Value,
                    PickUpStartTime = item.PickUpStartDate,
                    //过了推送时间的就不推送了; 超过自提过期时间也不推送
                    Status = (executTime < DateTime.Now.AddMinutes(-5) || executTime > item.PickUpExpire.Value) ? Mallcoo.Lib.Enum.Status.Deleted : (orderDeatil.OrderDetailStatus == Enum.OrderDetailStatus.Refunding ? Mallcoo.Lib.Enum.Status.Freezed : Mallcoo.Lib.Enum.Status.Normal)
                });
            }

            return true;

        }

        /// <summary>
        /// 获取task的Item
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <param name="configDict"></param>
        private static void GetTaskItem(ClientPickUpStartRemindMsgTask task, Order order, Dictionary<long, OrderDetail> orderDetails, Dictionary<string, string> configDict)
        {
            task.UserID = order.UID;
            task.Items = new List<PickUpItem>();
            var orderDetailIds = new List<long>();
            orderDetailIds = orderDetails.Select(o => o.Key).ToList();
            var pickUpDetails = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID && orderDetailIds.Contains(o.OrderDetailID) && o.PickUpStatus != Enum.PickUpStatusEnum.NoUse && o.PickUpStatus != Enum.PickUpStatusEnum.Used && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefounding && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefound && o.StorePickUpConfigID != 0 && o.PickUpExpire.HasValue);
            Dictionary<long, string> pickUpAddressDict = new Dictionary<long, string>();
            foreach (var item in pickUpDetails)
            {
                var address = pickUpAddressDict.ContainsKey(item.StorePickUpConfigID) ? pickUpAddressDict[item.StorePickUpConfigID] : GetPickUpAddress(item);
                var executTime = GetTaskExecuteTime(configDict, item.PickUpStartDate);
                var orderDeatil = orderDetails.ContainsKey(item.OrderDetailID) ? orderDetails[item.OrderDetailID] : null;
                if (orderDeatil == null)
                {
                    continue;
                }
                task.Items.Add(new PickUpItem
                {
                    OrderDetailID = item.OrderDetailID,
                    PickUpAddress = address,
                    PickUpExpire = item.PickUpExpire.Value,
                    ProductName = orderDetails[item.OrderDetailID].ProductName + "(" + orderDetails[item.OrderDetailID].PropertyValueNames + ")",
                    ExecutTime = executTime,
                    PickUpStartTime = item.PickUpStartDate,
                    //过了推送时间的就不推送了; 超过自提过期时间也不推送
                    Status = (executTime < DateTime.Now.AddMinutes(-5) || executTime > item.PickUpExpire.Value) ? Mallcoo.Lib.Enum.Status.Deleted : (orderDeatil.OrderDetailStatus == Enum.OrderDetailStatus.Refunding ? Mallcoo.Lib.Enum.Status.Freezed : Mallcoo.Lib.Enum.Status.Normal)
                });
            }
        }

        #endregion

        /// <summary>
        /// 获取定时任务的执行时间
        /// </summary>
        /// <param name="configDict"></param>
        /// <param name="PickUpExpire"></param>
        /// <returns></returns>
        private static DateTime GetTaskExecuteTime(Dictionary<string, string> configDict, DateTime PickUpExpire)
        {
            if (configDict.ContainsKey(SDK.SendMessageHelper.PushHours))
            {
                return PickUpExpire.AddHours(-Convert.ToInt32(configDict[SDK.SendMessageHelper.PushHours]));
            }
            else
            {
                var timeStr = PickUpExpire.AddDays(-Convert.ToInt32(configDict[SDK.SendMessageHelper.PushDays])).ToString("yyyy-MM-dd " + configDict[SDK.SendMessageHelper.PushTime]);
                return Convert.ToDateTime(timeStr);
            }
        }

        /// <summary>
        /// 获取自提点信息
        /// </summary>
        /// <param name="pickUpDetail"></param>
        /// <returns></returns>
        private static string GetPickUpAddress(OrderDetailPickUp pickUpDetail)
        {
            return pickUpDetail.ProvinceName + pickUpDetail.CityName + pickUpDetail.DistrictName + pickUpDetail.Address;
            //var pickupaddress = "";
            //var query = storePickUpConfigRep.Get(o => o.ID == pickUpDetail.StorePickUpConfigID);
            //if (query != null)
            //{
            //    var regionList = regionRep.GetList(o => o.ID == (int)query.ProvinceID || o.ID == (int)query.CityID || o.ID == (int)query.DistrictID);
            //    var region = regionList.ToDictionary(o => o.ID);
            //    if (region.ContainsKey((int)query.ProvinceID))
            //    {
            //        pickupaddress += region[(int)query.ProvinceID].Name;
            //    }
            //    if (region.ContainsKey((int)query.CityID))
            //    {
            //        pickupaddress += region[(int)query.CityID].Name;
            //    }
            //    if (region.ContainsKey((int)query.DistrictID))
            //    {
            //        pickupaddress += region[(int)query.DistrictID].Name;
            //    }
            //    pickupaddress += query.Address;
            //}

            //return pickupaddress;
        }


    }
}
