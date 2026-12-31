using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SmsHelper;
using ShoppingMall.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.ThirdParty.Service.Impl.BI;
using ShoppingMall.ThirdParty.Service.Model.BI;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;

namespace ShoppingMall.Task.OrderService
{
    public class PostReturnSaleToMQTaskService
    {
        #region 仓储
        private static PostReturnSaleToMQTaskRepository PostReturnSaleToMQTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PostReturnSaleToMQTaskRepository>();
            }
        }
        #endregion

        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int _limit = 20;

        /// <summary>
        /// 任务失败时的重新执行次数
        /// </summary>
        private const int _excuteCount = 2;

        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// 积分退还任务表
        /// </summary>
        private static BonusReturnTaskRepository BonusReturnTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<BonusReturnTaskRepository>();
            }
        }

        /// <summary>
        /// 推送退单消息到MQ，并收回已经发放的奖励
        /// </summary>
        public static void PostReturnOrdersToMQ()
        {
            var taskList = PostReturnSaleToMQTaskRep.GetTaskList(_limit, _excuteCount);
            if (taskList == null || taskList.Count == 0) { return; }
            var returnOrderIDs = taskList.Select(x => x.ReturnOrderID).Distinct().ToList();
            var returnOrderList = GetReturnOrders(returnOrderIDs);
            var nowTime = DateTime.Now;
            foreach (var item in taskList)
            {
                bool publishResult = false;
                PostReturnSaleToMQTaskModel PostReturnSaleToMQTaskModel = null;
                try
                {
                    var returnOrder = returnOrderList.Item1.Where(x => x.ID == item.ReturnOrderID).FirstOrDefault();
                    var returnOrderDetail = returnOrderList.Item2.Where(x => x.ID == returnOrder.ReturnOrderDetailID).FirstOrDefault();
                    var orderDetail = returnOrderList.Item3.FirstOrDefault(x => x.ID == returnOrder.OrderDetailID);

                    #region 推送退款单到MQ 

                    PostReturnSaleToMQTaskModel = new PostReturnSaleToMQTaskModel()
                    {
                        MallID = returnOrder.MallID,
                        ShopID = returnOrder.ShopID,
                        OrderID = returnOrder.OrderID,
                        UserID = returnOrder.UID,
                        ReturnOrderID = returnOrder.ID,
                        ReturnedTime = returnOrder.ReturnedTime,
                        ProductID = returnOrderDetail.ProductID,
                        ProductName = returnOrderDetail.ProductName,
                        BackPrice = returnOrderDetail.BackPrice,//因为returnOrder中的returnAmount包含了运费，所以此处使用orderDetail上的backPrice
                        BackPoints = returnOrderDetail.BackPoints,
                        BackQuantity = returnOrderDetail.BackQuantity,
                        DistributionNo = orderDetail?.DistributionNo, //加?是以防万一，按理来说肯定能对应
                        SubTotalPrice2 = orderDetail != null ? orderDetail.SubTotalPrice2 : 0 //判null是以防万一，按理来说肯定能对应
                    };

                    #endregion

                    publishResult = rabbitClient.Publish<PostReturnSaleToMQTaskModel>(PostReturnSaleToMQTaskModel, WebConfig.RabbitMq_ShoppingMall_PostSaleReturn_RouteKey, WebConfig.RabbitMq_ShoppingMall_Exchange);
                    item.Response = publishResult ? "成功" : "失败";

                    #region 推送成功后，需要取消订单获取到的奖励

                    if (publishResult)
                    {
                        GetECommerceTrackRecordsRequest request = new GetECommerceTrackRecordsRequest()
                        {
                            MallID = returnOrder.MallID,
                            OrderID = returnOrder.OrderID.ToString(),
                        };

                        var response = BIService.GetInstance.InvokeBIAPI<GetECommerceTrackRecordsResponse>(request, "/api/TrackApi/GetECommerceTrackRecords");

                        if (response.Success && response.Data.Count > 0)
                        {
                            foreach (var ECommerceTrackRecord in response.Data)
                            {
                                #region 退还促销奖励积分
                                //原则：如果有一笔退款，则我们会退掉所有促销奖励的积分
                                if (ECommerceTrackRecord.Bonus > 0)
                                {
                                    ReturnBonus(returnOrder.UID, returnOrder.MallID, ECommerceTrackRecord.Bonus, ECommerceTrackRecord.BonusBatch);
                                }
                                #endregion

                                #region 作废券

                                CancelCoupon(ECommerceTrackRecord.Coupons, returnOrder.MallID, returnOrder.UID);

                                #endregion
                            }
                        }
                        else
                        {
                            item.Response += "," + "调用BI接口查询奖励失败 或 未发放任何奖励";
                        }
                    }

                    #endregion

                }
                catch (Exception ex)
                {
                    item.Response = ex.ToString();
                }

                #region 处理任务执行结果
                item.Request = Newtonsoft.Json.JsonConvert.SerializeObject(PostReturnSaleToMQTaskModel);
                item.IsSuccess = publishResult;
                item.UpdateTime = nowTime;
                item.ExcuteCount += 1;
                PostReturnSaleToMQTaskRep.FinishTask(item);
                #endregion  
            }

            //#region 开始执行下一批
            //if (taskList.Count >= _limit)
            //{
            //    System.Threading.Thread.Sleep(20);
            //    PostReturnOrdersToMQ();
            //}
            //#endregion
        }

        /// <summary>
        /// 获取退款单数据
        /// </summary>
        /// <param name="orderIDs"></param>
        /// <returns>Item1：退单订单集合、item2：退单订单对应明细集合，item3：退单订单对应的下单订单明细集合</returns>
        private static Tuple<List<ReturnOrder>, List<OrderDetail>, List<OrderDetail>> GetReturnOrders(List<long> returnOrderIDs)
        {
            List<ReturnOrder> returnOrders = new List<ReturnOrder>();
            List<OrderDetail> returnOrderDetailList = new List<OrderDetail>();
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                returnOrders = work.ReturnOrders.Where(x => returnOrderIDs.Contains(x.ID)).ToList();

                var returnOrderDetailIDs = returnOrders.Select(x => x.ReturnOrderDetailID).ToList();
                //退单详情集合
                returnOrderDetailList = work.OrderDetails.Where(x => returnOrderDetailIDs.Contains(x.ID) && x.OrderMode == OrderMode.ReplenishOrder).ToList();

                //退单对应的下单详情集合
                var orderDetailIdss = returnOrders.Select(x => x.OrderDetailID).ToList();
                orderDetailList = work.OrderDetails.Where(x => orderDetailIdss.Contains(x.ID) && x.OrderMode == OrderMode.Order).ToList();
            }

            return new Tuple<List<ReturnOrder>, List<OrderDetail>, List<OrderDetail>>(returnOrders, returnOrderDetailList, orderDetailList);
        }


        #region 券作废

        /// <summary>
        /// 券作废
        /// </summary>
        /// <param name="Coupons"></param>
        /// <param name="mallID"></param>
        /// <param name="uID"></param>
        private static void CancelCoupon(List<ECommerceCouponTrack> Coupons, long mallID, long uID)
        {
            foreach (var coupon in Coupons)
            {
                var res = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessIDSync(new CancelByBusinessIDParam()
                {
                    BussinessID = coupon.BatchID,
                    MallID = mallID,
                    UID = uID,
                    ChangePeople = "积分商城商场任务",
                    ChangePeopleID = 1,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MarketingAutomationRealTime,
                    ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                    IsAllSuccess = false
                });

            }
        }

        #endregion

        #region 促销奖励积分退还

        /// <summary>
        /// 将退还积分任务添加到定时任务中
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="bonus"></param>
        private static void ReturnBonus(long uid, long mallId, double bonus, string refID)
        {
            var userBonus = GetUserBonus_Real(uid, mallId);

            bonus = userBonus < bonus ? userBonus : bonus;

            #region 将退还积分任务添加到定时任务中
            BonusReturnTask brTask = new BonusReturnTask()
            {
                Bonus = -bonus,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.PromotionReward_Return,
                BonusTime = DateTime.Now,
                IdentityID = refID,
                MallID = mallId,
                UserID = uid,
                Reason = "用户申请退款退还促销奖励积分"
            };
            BonusReturnTaskRep.Insert(brTask);
            #endregion

        }

        /// <summary>
        /// 获取用户当前积分（实时）
        /// </summary>
        /// <param name="uid">UID</param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        private static double GetUserBonus_Real(long uid, long mallId)
        {
            var response = GetMallCard(uid, mallId, true);
            double bonus = 0;
            if (response.Code == 1)
            {
                bonus = response.Data.Bonus;
            }
            return bonus;
        }

        /// <summary>
        /// 获取用户会员信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="iSRealBonus">是否获取实时积分（默认False：不获取实时积分）</param>
        /// <returns></returns>
        public static Mc.ClientUser.Service.ContractModel.MallCardGetResponse GetMallCard(long uid, long mallId, bool iSRealBonus = false)
        {
            var request = new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                UserID = uid,
                MallID = mallId,
                ISRealBonus = iSRealBonus
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(request);
            return response;
        }

        #endregion

        /// <summary>
        /// 退款推送MQ模板
        /// </summary>
        public class PostReturnSaleToMQTaskModel
        {
            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get; set; }

            /// <summary>
            /// 商户ID
            /// </summary>
            public long ShopID { get; set; }

            /// <summary>
            /// 用户ID
            /// </summary>
            public long UserID { get; set; }

            /// <summary>
            /// 订单ID
            /// </summary>
            public long OrderID { get; set; }

            /// <summary>
            /// 退单号
            /// </summary>
            public long ReturnOrderID { get; set; }

            /// <summary>
            /// 退款完成时间（事件发生时间）
            /// </summary>
            public DateTime? ReturnedTime { get; set; }

            /// <summary>
            /// 退款编码
            /// </summary>
            public long ProductID { get; set; }

            /// <summary>
            /// 商品名称
            /// </summary>
            public string ProductName { get; set; }

            /// <summary>
            ///  退款金额
            /// </summary>
            public double BackPrice { get; set; }

            /// <summary>
            /// 退还积分
            /// </summary>
            public double BackPoints { get; set; }

            /// <summary>
            /// 退款数量
            /// </summary>
            public int BackQuantity { get; set; }

            /// <summary>
            /// 分销人编码 - 用于新版分销，会存入分销人信息表中生成的唯一码
            /// 每个mp用户只有一个唯一码，用于不直接将mp用户ID暴露在接口中
            /// </summary>
            public string DistributionNo { get; set; }

            /// <summary>
            /// 小计2；SubTotalPrice(小计) - BackPrice(退款金额)
            /// </summary>
            public double SubTotalPrice2 { get; set; }

        }

    }
}
