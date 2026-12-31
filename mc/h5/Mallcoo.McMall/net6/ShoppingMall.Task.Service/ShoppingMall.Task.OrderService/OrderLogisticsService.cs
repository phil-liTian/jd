using MallCoo.Framework.MongoDB;
using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.OP.Service;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Service;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 订单发货相关
    /// </summary>
    public class OrderLogisticsService
    {
        #region GetInstance
        private static Lazy<OrderLogisticsService> _instance = new Lazy<OrderLogisticsService>(() => new OrderLogisticsService());
        public static OrderLogisticsService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 订单获取运费轨迹
        /// </summary>
        private OrderLogisticsTaskRepository orderLogisticsTaskRepo => RepositoryContainer.Resolve<OrderLogisticsTaskRepository>();

        /// <summary>
        /// 订单线上发货信息
        /// </summary>
        private OrderOnlineDeliveryRepository orderOnlineDeliveryRepo => RepositoryContainer.Resolve<OrderOnlineDeliveryRepository>();

        private ExpressRepository expressRepo => RepositoryContainer.Resolve<ExpressRepository>();

        private ExpressFollowRepository expressFollowRepo => RepositoryContainer.Resolve<ExpressFollowRepository>();
        /// <summary>
        /// ims 消息 任务
        /// </summary>
        private static ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();


        private WxMiniDeliveryCompanyRepository wxMiniDeliveryCompanyRepo => RepositoryContainer.Resolve<WxMiniDeliveryCompanyRepository>();

        private MallConfigRepository mallConfigRepo => RepositoryContainer.Resolve<MallConfigRepository>();


        #endregion

        /// <summary>
        /// 获取物流轨迹任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job(int limit)
        {
            var tasks = orderLogisticsTaskRepo.GetList(limit);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var appID = WebConfig.TSPAppID;
            var traceId = Loger.GetInstance.GetTraceId();
            var taskIds = tasks.Select(x => x.ID).ToList();
            orderLogisticsTaskRepo.UpdateMany(x => taskIds.Contains(x.ID), x => x
            .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.Executing)
            .Inc(t => t.ExecuteCount, 1)
            .Set(t => t.ExecuteTime, DateTime.Now));
            try
            {
                var request = tasks.Select(x => new StagingRequestInt64
                {
                    AppID = appID,
                    MallID = x.MallID,
                    Data = x.ID,
                    RouteUrl = "/order/logistics/get",
                    Suffix = "orderlogistics",
                    TraceID = traceId,
                }).ToList();
                var result = StagingServiceFactory.Instance.SendBatch(request);
                if (!result.IsSuccess)
                {
                    orderLogisticsTaskRepo.UpdateMany(x => taskIds.Contains(x.ID), x => x
                .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                .Inc(t => t.ExecuteCount, -1)
                .Set(t => t.ExecuteTime, DateTime.Now));
                    return JobResponse<string>.Bad($"执行错误");
                }
            }
            catch (Exception ex)
            {
                orderLogisticsTaskRepo.UpdateMany(x => taskIds.Contains(x.ID), x => x
                .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                .Inc(t => t.ExecuteCount, -1)
                .Set(t => t.ExecuteTime, DateTime.Now));
                return JobResponse<string>.Bad($"执行错误:{ex.Message}");
            }


            return JobResponse<string>.Ok("执行成功");
        }


        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> GetOrderLogistics(JobRequestInt64 request)
        {
            var task = orderLogisticsTaskRepo.Get(x => x.ID == request.Data && x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing);
            if (task == null)
            {
                return JobResponse<string>.Bad($"未获取到指定任务");
            }
            bool locked = RedisService.GetInstance.LockTake($"get_{task.OrderID}_Logistics", "shopping-task", 1);
            if (!locked)
            {
                orderLogisticsTaskRepo.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteStatus
                  , Enum.Custom.ExecuteStatusEnum.WaitExecute).Set(t => t.ExecuteTime, DateTime.Now));
                return JobResponse<string>.Ok("正在处理");
            }

            var orderOnlineDelivery = orderOnlineDeliveryRepo.Get(x => x.OrderID == task.OrderID && x.Status == Status.Normal, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            if (orderOnlineDelivery == null)
            {
                return JobResponse<string>.Bad($"未获取到订单线上发货信息");
            }
            if (orderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.Cancel || orderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.HandCancel)
            {
                orderLogisticsTaskRepo.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteStatus
                  , Enum.Custom.ExecuteStatusEnum.ExecuteSuccess).Set(t => t.ExecuteTime, DateTime.Now).Set(t => t.Msg, $"已取消"));
                return JobResponse<string>.Ok("执行完成");
            }
            var accessTokenRes = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest
            { AppID = orderOnlineDelivery.WxMiniAppID }
            , orderOnlineDelivery.MallID);

            if (accessTokenRes.Code != 1)
            {
                orderLogisticsTaskRepo.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteStatus
                , Enum.Custom.ExecuteStatusEnum.WaitExecute).Set(t => t.ExecuteTime, DateTime.Now).Set(t => t.Msg, $"获取token失败:" + accessTokenRes.Msg));
                return JobResponse<string>.Bad($"获取token失败:" + accessTokenRes.Msg);
            }
            var res = await ExpressPathGetService.GetInstance.Execute(new ThirdParty.Service.Impl.WxMini.Request.ExpressPathGetRequest
            {
                delivery_id = orderOnlineDelivery.DeliveryID,
                waybill_id = orderOnlineDelivery.WaybillID,
            }, orderOnlineDelivery.MallID, accessTokenRes.Data, orderOnlineDelivery.WaybillID);
            if (!res.IsSuccess())
            {
                orderLogisticsTaskRepo.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteStatus
                    , Enum.Custom.ExecuteStatusEnum.WaitExecute).Set(t => t.ExecuteTime, DateTime.Now).Set(t => t.Msg, $"获取物流信息失败:" + res.errmsg));
                return JobResponse<string>.Bad($"获取物流信息失败:" + res.errmsg);
            };
            var trackList = res.path_item_list;


            // 处理物流信息
            HandleExpressTrack(orderOnlineDelivery, trackList);

            //处理订单发货状态
            HandleOrderStatus(orderOnlineDelivery, trackList);

            //更新任务状态
            if (trackList.Exists(x => x.action_type == 300003) || trackList.Exists(x => x.action_type == 100002))
            {
                orderLogisticsTaskRepo.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteStatus
                      , Enum.Custom.ExecuteStatusEnum.ExecuteSuccess).Set(t => t.ExecuteTime, DateTime.Now));
            }
            else
            {
                orderLogisticsTaskRepo.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteStatus
                        , Enum.Custom.ExecuteStatusEnum.WaitExecute).Set(t => t.ExecuteTime, DateTime.Now));
            }

            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 处理物流信息
        /// </summary>
        /// <param name="orderOnlineDelivery"></param>
        /// <param name="trackList"></param>
        private void HandleExpressTrack(OrderOnlineDelivery orderOnlineDelivery, List<PathItem> trackList)
        {
            var express = expressRepo.Get(x => x.OrderID == orderOnlineDelivery.OrderID && x.SourceType == Enum.Express.SourceType.Shopping);
            if (express == null)
            {
                return;
            }
            var expressFollow = expressFollowRepo.Get(x => x.ExpressID == express.ID, sortExp: x => x.FollowTime, sortType: SortType.Descending);
            List<ExpressFollow> follows = new List<ExpressFollow>();
            trackList = trackList.OrderBy(x => x.action_time).ToList();
            foreach (var track in trackList)
            {
                var trackTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(track.action_time.ToString()));
                if (expressFollow != null && expressFollow.FollowTime >= trackTime)
                {
                    continue;
                }
                var follow = new ExpressFollow();
                follow.ExpressContext = track.action_msg;
                follow.Desc = track.action_type.ToString();
                follow.CompanyCode = orderOnlineDelivery.DeliveryID;
                follow.CompanyName = orderOnlineDelivery.DeliveryCompany;
                follow.ExpressNumber = orderOnlineDelivery.WaybillID;
                follow.ExpressID = express.ID;
                follow.FollowTime = trackTime;
                follows.Add(follow);
            }
            if (follows.Count > 0)
            {
                expressFollowRepo.InsertBatch(follows);
            }
        }

        /// <summary>
        /// 订单状态处理
        /// </summary>
        /// <param name="orderOnlineDelivery"></param>
        /// <param name="lastTrack"></param>
        private void HandleOrderStatus(OrderOnlineDelivery orderOnlineDelivery, List<PathItem> trackList)
        {
            var lastTrack = trackList.LastOrDefault();
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(orderOnlineDelivery.OrderID);

                //判断发货
                if (trackList.Select(x => x.action_type).Contains(100001))
                {
                    if (order.OrderStatus == OrderStatus.Accepted)
                    {
                        var trackItem = trackList.FirstOrDefault(x => x.action_type == 100001);
                        order.OrderStatus = Enum.OrderStatus.Send;
                        order.LogisticsStatus = LogisticsStatus.Sent;
                        order.ShipTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(trackItem.action_time.ToString()));
                        order.UpdateTime = DateTime.Now;
                        order.Updator = "消息任务";
                        order.UpdatorID = 0;
                        order.ExpressComCode = orderOnlineDelivery.DeliveryID;
                        order.ExpressComName = orderOnlineDelivery.DeliveryCompany;
                        order.ExpressNumber = orderOnlineDelivery.WaybillID;
                        //更新发货状态
                        work.OrderRep.OrderSend(order);
                        OrderSendToIMS(order);
                    }
                }
                if (trackList.Exists(x => x.action_type == 300003) && order.OrderStatus != OrderStatus.Accomplished)
                {
                    // 订单交易成功
                    OrderNewService.GetInstance.CompleteOrder(work, order);
                }
                var track = trackList.Where(x => x.action_type > 0).OrderByDescending(x => x.action_time).FirstOrDefault();
                if (track != null)
                {
                    var onlineDeliveryStatus = GetOnlineDeliveryStatus(track.action_type, orderOnlineDelivery.DeliveryStatus);
                    orderOnlineDeliveryRepo.UpdateOne(x => x.OrderID == orderOnlineDelivery.OrderID && x.Status == Status.Normal && x.DeliveryStatus != OnlineDeliveryStatus.Cancel && x.DeliveryStatus != OnlineDeliveryStatus.HandCancel, x => x.Set(t => t.DeliveryStatus, onlineDeliveryStatus));
                }
                // 异常取消
                if (trackList.Exists(x => x.action_type == 400001))
                {
                    orderOnlineDeliveryRepo.UpdateOne(x => x.OrderID == orderOnlineDelivery.OrderID && x.Status == Status.Normal && x.DeliveryStatus != OnlineDeliveryStatus.Cancel && x.DeliveryStatus != OnlineDeliveryStatus.HandCancel, x => x.Set(t => t.DeliveryStatus, OnlineDeliveryStatus.Cancel));
                }
            }
        }

        /// <summary>
        /// 物流状态转换
        /// </summary>
        /// <param name="action_type"></param>
        /// <param name="defDeliveryStatus"></param>
        /// <returns></returns>
        private OnlineDeliveryStatus GetOnlineDeliveryStatus(long action_type, OnlineDeliveryStatus defDeliveryStatus)
        {
            switch (action_type)
            {
                case 100001:
                    return OnlineDeliveryStatus.PickUpSuccess;
                case 100002:
                    return OnlineDeliveryStatus.PickUpFail;
                case 100003:
                    return OnlineDeliveryStatus.AllocationStaff;
                case 200001:
                    return OnlineDeliveryStatus.LogisticsTrack;
                case 300002:
                    return OnlineDeliveryStatus.Dispatch;
                case 300003:
                    return OnlineDeliveryStatus.ReceivedSuccess;
                case 300004:
                    return OnlineDeliveryStatus.ReceivedFail;
                case 400001:
                    return OnlineDeliveryStatus.Cancel;
                case 400002:
                    return OnlineDeliveryStatus.Detain;
                default:
                    return defDeliveryStatus;
            }
        }

        /// <summary>
        /// 推送IMS消息
        /// </summary>
        /// <param name="order"></param>
        private void OrderSendToIMS(Order order)
        {
            OrderSendSuccessMv model = new OrderSendSuccessMv
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                UserID = order.UID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                SendTime = order.ShipTime.HasValue ? order.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            ImsPickUpMessageTask task = new ImsPickUpMessageTask
            {
                IMSMessageType = IMSMessageType.OrderSendSuccess,
                CreateTime = DateTime.Now,
                JsonStr = JsonConvert.SerializeObject(model),
                MallID = order.MallID,
                UpdateTime = DateTime.Now,
                Status = Status.Normal
            };

            imsPickUpMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 获取微信物流助手 物流公司信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> GetDeliveryCompany(long mallId)
        {
            var mallConifg = mallConfigRepo.GetByMallID(mallId);
            if (string.IsNullOrWhiteSpace(mallConifg.WxMiniAppID))
            {
                return JobResponse<string>.Bad("未配置微信小程序AppID");
            }
            var res = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = mallConifg.WxMiniAppID }, mallId);
            if (res.Code != 1)
            {
                return JobResponse<string>.Bad("获取微信小程序token失败：" + res.Msg);
            }
            var wxRes = await ExpressDeliveryService.GetInstance.Execute(new object(), mallId, res.Data);
            if (!wxRes.IsSuccess())
            {
                return JobResponse<string>.Bad("获取微信物流公司失败：" + wxRes.errmsg);
            }
            var list = wxMiniDeliveryCompanyRepo.GetList(x => x.Status == Status.Normal);
            var newList = new List<WxMiniDeliveryCompany>();
            var existIds = new List<long>();
            foreach (var item in wxRes.data)
            {
                var info = list.FirstOrDefault(x => x.DeliveryID == item.delivery_id);
                var serviceTypeList = item.service_type.Select(x => new DeliveryServiceType
                {
                    ServiceType = x.service_type,
                    ServiceName = x.service_name,
                }).ToList();
                if (info == null)
                {
                    var entity = new WxMiniDeliveryCompany();
                    entity.DeliveryID = item.delivery_id;
                    entity.DeliveryName = item.delivery_name;
                    entity.ServiceTypes = serviceTypeList;
                    newList.Add(entity);
                }
                else
                {
                    existIds.Add(info.ID);
                    wxMiniDeliveryCompanyRepo.UpdateOne(x => x.ID == info.ID, x => x.Set(t => t.DeliveryName, item.delivery_name)
                    .Set(t => t.ServiceTypes, serviceTypeList)
                    .Set(t => t.UpdateTime, DateTime.Now));
                }
            }

            if (newList.Count > 0)
            {
                wxMiniDeliveryCompanyRepo.InsertBatch(newList);
            }
            var delIds = list.Where(x => !existIds.Contains(x.ID)).Select(x => x.ID).ToList();
            if (delIds.Count > 0)
            {
                wxMiniDeliveryCompanyRepo.UpdateMany(x => delIds.Contains(x.ID), x => x.Set(t => t.Status, Status.Deleted)
                      .Set(t => t.UpdateTime, DateTime.Now));
            }
            return JobResponse<string>.Ok("执行成功");
        }
    }


}
