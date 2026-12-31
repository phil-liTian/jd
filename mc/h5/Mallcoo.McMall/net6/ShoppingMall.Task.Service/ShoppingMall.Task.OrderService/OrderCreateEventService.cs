using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.ThirdParty.Service.Model.RMIS;
using ShoppingMall.Web.Util;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 订单生成成功事件
    /// </summary>
    public class OrderCreateEventService
    {
        #region GetInstance
        private static Lazy<OrderCreateEventService> _lazy = new Lazy<OrderCreateEventService>(() => { return new OrderCreateEventService(); });
        public static OrderCreateEventService GetInstance => _lazy.Value;
        private OrderCreateEventService() { }
        #endregion

        #region 仓储

        /// <summary>
        /// 订单生成成功任务
        /// </summary>
        private OrderCreateEventTaskRepository orderCreateEventTaskRep => RepositoryContainer.Resolve<OrderCreateEventTaskRepository>();

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        private OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        private CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        private ThirdPartyOrderBuyTaskRepository thirdPartyOrderBuyTaskRep=> RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        #endregion

        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private int LIMIT = 10;

        /// <summary>
        /// 最大执行次数
        /// </summary>
        private int MAXTIMES = 3;

        private List<Enum.OrderType> OrderTypeList = new List<Enum.OrderType> {
            Enum.OrderType.Custom,
            Enum.OrderType.CustomCreation,
            Enum.OrderType.CustomTastWineBox,
            Enum.OrderType.CustomTasteWine,
            Enum.OrderType.CustomTastWineBoxDeposit,
        };

        /// <summary>
        /// 订单优惠类型
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Job()
        {
            var tasks = orderCreateEventTaskRep.GetList(LIMIT, MAXTIMES);
            if (tasks.Count == 0)
            {
                return JobResponse.Ok("暂无可操作任务");
            }
            var orderTradeIds = tasks.Select(x => x.OrderTradeID).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var orders = work.OrderRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID)).Select(x => new
                {
                    x.ID,
                    x.UID,
                    x.OrderType,
                    x.MallID,
                    x.ProductSource3TP,
                    x.OrderNo,
                    x.ShopID
                }).ToList();
                var orderIds = orders.Select(x => x.ID).ToList();
                var promotionList = orderPromotionDetailRep.GetListByOrderIds(orderIds);
                var orderPromotionTypeList = work.OrderPromotionTypeRep.GetList(x => orderIds.Contains(x.OrderID)).ToList(); ;
                foreach (var order in orders)
                {
                    var orderId = order.ID;
                    var promotionItems = promotionList.Where(x => x.OrderID == orderId && x.PromotionItems != null).SelectMany(x => x.PromotionItems).ToList();
                    if (promotionItems.Count == 0)
                    {
                        continue;
                    }
                    var promotionTypeList = promotionItems.Select(x => x.Type).Distinct().ToList();
                    foreach (var promotionType in promotionTypeList)
                    {
                        var promotionCatetory = ProductHelper.GetPromotionType(promotionType);
                        if (promotionCatetory == Enum.PromotionCatetory.None) { continue; }
                        if (orderPromotionTypeList.Exists(x => x.PromotionType == promotionCatetory
                        && x.OrderID == orderId))
                        {
                            continue;
                        }
                        var entity = new OrderPromotionType();
                        entity.OrderID = orderId;
                        entity.PromotionType = promotionCatetory;
                        entity.CreateTime = DateTime.Now;
                        work.OrderPromotionTypeRep.Insert(entity);
                    }
                }

                work.Save();
                var users = orders.Where(x => OrderTypeList.Contains(x.OrderType)).Select(x => new { x.UID, x.MallID }).Distinct().ToList();
                if (users.Count > 0)
                {
                    var userDict = users.GroupBy(x => x.UID).ToDictionary(x => x.Key, x => x.FirstOrDefault().MallID);
                    await SaveOrderChannel(orderIds, userDict);
                }
                var taskIds = tasks.Select(x => x.ID).ToList();
                UpdateTasks(taskIds);
            }

            return JobResponse.Ok("操作成功");
        }


        private async System.Threading.Tasks.Task SaveOrderChannel(List<long> orderIds, Dictionary<long, long> userDict)
        {
            foreach (var user in userDict)
            {
                var res = await GetChannelService.GetInstance.Execute(new GetChannelRequest
                {
                    CustomerID = user.Key,
                    ProjectID = user.Value,
                }, user.Value, user.Key.ToString());
                if (res.BizCode != 1 || res.Data == null)
                {
                    throw new Exception("获取用户所属渠道接口报错");
                }
                string channelDesc = GetChannel(res.Data.ChannelCode);
                customOrderRep.UpdateMany(x => orderIds.Contains(x.OrderID) && x.UID == user.Key,
                    x => x.Set(t => t.Channel, res.Data.ChannelCode).Set(t => t.ChannelDesc, channelDesc));
            }
        }

        public string GetChannel(int channel)
        {
            switch (channel)
            {

                case 0:
                case 1:
                    return "酉无忌自拓";
                case 2:
                    return "酒鬼酒（厂家）";
                case 3:
                    return "服务商（名庄荟）";
                default:
                    return "无";
            }
        }

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="taskIds"></param>
        private void UpdateTasks(List<long> taskIds)
        {
            orderCreateEventTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x =>
            x.Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess)
            .Set(t => t.ExecuteTime, DateTime.Now)
            .Inc(t => t.ExecuteCount, 1));
        }
    }
}
