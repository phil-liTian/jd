using Mc.HF.ContractModels;
using MongoDB.Driver;
using RabbitMQ.Client.Framing.Impl;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.LaXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 订单来源
    /// </summary>
    public class CustomUserSourceService
    {
        #region GetInstance
        private static Lazy<CustomUserSourceService> _instance = new Lazy<CustomUserSourceService>(() => new CustomUserSourceService());
        public static CustomUserSourceService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        /// <summary>
        /// 用户来源任务
        /// </summary>
        private CustomUserSourceRepository customUserSourceRep => RepositoryContainer.Resolve<CustomUserSourceRepository>();

        /// <summary>
        /// 订单来源任务
        /// </summary>
        private CustomOrderSourceTaskRepository customOrderSourceTaskRep => RepositoryContainer.Resolve<CustomOrderSourceTaskRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        private CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        private CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();
        #endregion

        /// <summary>
        /// 每次获取数量
        /// </summary>
        private int _LIMIT = 10;
        /// <summary>
        /// 最大执行次数
        /// </summary>
        private int _MAX_COUNT = 4;

        /// <summary>
        /// 获取订单来源
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job()
        {
            var tasks = customOrderSourceTaskRep.GetBatchWait(_LIMIT, _MAX_COUNT);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var startTime = DateTime.Now.AddDays(-7);
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    var customOrders = customOrderRep.GetList(x => x.OrderTradeID == task.OrderTradeID && x.UID == task.UID);
                    if (customOrders.Count == 0)
                    {
                        customOrderSourceTaskRep.Finish(task.ID, ExecuteStatusEnum.WaitExecute, "未查到订单信息");
                        continue;
                    }
                    var userSource = customUserSourceRep.Get(x => x.MallID == task.MallID && x.UserID == task.UID && x.CreateTime >= startTime, sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
                    var tup = GetBindUserID(work, task.UID);
                    var pDrpUser = tup.Item2 ?? new DrpUser();
                    var bindUserId = tup.Item1;
                    var sourceType = CustomSourceType.Other;
                    var drpUser = work.DrpUserRep.Get(x => x.UID == task.UID && x.Status == 1) ?? new DrpUser();
                    string name = string.IsNullOrWhiteSpace(pDrpUser.RealName) ? pDrpUser.Name : pDrpUser.RealName;
                    DrpUserType bindDistrType = 0;
                    if (pDrpUser.Type == DrpUserType.Distributor)
                    {
                        sourceType = CustomSourceType.Distribution;
                        if (pDrpUser.ExportType == 1)
                        {
                            bindDistrType = DrpUserType.Distributor;
                        }
                    }
                    else if (pDrpUser.Type == DrpUserType.Agency)
                    {
                        sourceType = CustomSourceType.Agent;
                        if (pDrpUser.ExportType == 1)
                        {
                            bindDistrType = DrpUserType.Agency;
                        }
                    }
                    if (userSource != null && userSource.SourceType != CustomSourceType.Other && userSource.SourceType != CustomSourceType.None)
                    {
                        sourceType = userSource.SourceType;
                    }
                    string parentDistributorName = "";
                    string parentDistributorMobile = "";
                    //上级已经是一级分享官直接导出
                    if ((pDrpUser.Type == DrpUserType.Distributor || pDrpUser.SecType == DrpUserType.Distributor) && pDrpUser.Level == 1)
                    {
                        parentDistributorName = string.IsNullOrWhiteSpace(pDrpUser.RealName) ? pDrpUser.Name : pDrpUser.RealName;
                        parentDistributorMobile = pDrpUser.Mobile;
                    }
                    //上级是二级分享官，需要找一级分享官
                    else if ((pDrpUser.Type == DrpUserType.Distributor || pDrpUser.SecType == DrpUserType.Distributor) && pDrpUser.Level == 2)
                    {
                        var pDUser = work.DrpUserRep.Get(x => x.UID == pDrpUser.PID && x.Status == 1) ?? new DrpUser();
                        parentDistributorName = string.IsNullOrWhiteSpace(pDUser.RealName) ? pDUser.Name : pDUser.RealName;
                        parentDistributorMobile = pDUser.Mobile;
                    }
                    DrpUser platUser = GetPlatUser(work, pDrpUser, 5);
                    string platformUserName = string.IsNullOrWhiteSpace(platUser.RealName) ? platUser.Name : platUser.RealName;
                    customOrderRep.UpdateMany(x => x.OrderTradeID == task.OrderTradeID, x => x
                     .Set(t => t.SourceType, sourceType)
                     .Set(t => t.UserType, drpUser.Type)
                     .Set(t => t.BindUserName, name)
                     .Set(t => t.BindUserMobile, pDrpUser.Mobile)
                     .Set(t => t.BindUserType, pDrpUser.Type)
                     .Set(t => t.BindUserLevel, pDrpUser.Level)
                     .Set(t => t.BindDistrType, bindDistrType)
                     .Set(t => t.BindUserID, bindUserId)
                     .Set(t => t.PlatformUserName, platformUserName)
                     .Set(t => t.PlatformUserMobile, platUser.Mobile)
                     .Set(t => t.ParentDistributorName, parentDistributorName)
                     .Set(t => t.ParentDistributorMobile, parentDistributorMobile)
                     );

                    customOrderSourceTaskRep.Finish(task.ID, ExecuteStatusEnum.ExecuteSuccess, "执行成功");

                }
            }
            return JobResponse<string>.Ok($"执行成功-共执行{tasks.Count}条任务");
        }

        /// <summary>
        /// 获取最上级绑定平台账号
        /// </summary>
        /// <param name="work"></param>
        /// <param name="pDrpUser"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private DrpUser GetPlatUser(UnitOfWork work, DrpUser pDrpUser, int count)
        {
            if (pDrpUser.PID == 0)
            {
                if (pDrpUser.Type == DrpUserType.Platform || pDrpUser.Type == DrpUserType.Manufacturer)
                {
                    return pDrpUser;
                }
                return new DrpUser();
            }
            if (count == 0)
            {
                return new DrpUser();
            }
            var drpUser = work.DrpUserRep.Get(x => x.UID == pDrpUser.PID && x.Status == 1);

            return GetPlatUser(work, drpUser, --count);
        }

        /// <summary>
        /// 查找用户绑定上级
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Tuple<long, DrpUser> GetBindUserID(UnitOfWork work, long uid)
        {
            var drpUser = work.DrpUserRep.Get(x => x.UID == uid && x.Status == 1);
            DrpCustomerBind bindUser = null;
            if (drpUser != null)
            {
                var pid = drpUser.PID;
                var pDrpUser = work.DrpUserRep.Get(x => x.UID == pid && x.Status == 1);
                if (pDrpUser == null)
                {
                    bindUser = work.DrpCustomerBindRep.Get(x => x.CustomerID == uid && x.UserID != uid && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                    if (bindUser != null)
                    {
                        pDrpUser = work.DrpUserRep.Get(x => x.UID == bindUser.UserID && x.Status == 1) ?? new DrpUser();
                        return new Tuple<long, DrpUser>(pDrpUser.UID, pDrpUser);
                    }
                }
                return new Tuple<long, DrpUser>(pid, pDrpUser);
            }
            bindUser = work.DrpCustomerBindRep.Get(x => x.CustomerID == uid && x.UserID != uid && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (bindUser != null)
            {
                var pDrpUser = work.DrpUserRep.Get(x => x.UID == bindUser.UserID && x.Status == 1) ?? new DrpUser();
                return new Tuple<long, DrpUser>(pDrpUser.UID, pDrpUser);
            }
            return new Tuple<long, DrpUser>(0, new DrpUser());
        }

        #region 获取订单占用经销商库存数量

        /// <summary>
        /// 获取订单占用经销商库存
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> GetAgentStock()
        {
            var startTime = DateTime.Now.AddHours(-49);
            var customOrders = customOrderRep.GetList(x => x.CreateTime > startTime && x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.COrderStatus != COrderStatus.None && x.COrderStatus != COrderStatus.UnPay
            && x.COrderStatus != COrderStatus.UserClose && x.COrderStatus != COrderStatus.SystemClose);
            if (customOrders.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行数据");
            }
            var cOrderIds = customOrders.Select(x => x.ID).ToList();
            var customOrderItems = customOrderDetailRep.GetList(x => cOrderIds.Contains(x.COrderID));
            var orderIds = customOrders.Select(x => x.OrderID).ToList();
            var orderItemIds = customOrderItems.Select(x => x.OrderDetailID).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpOrderItems = work.DrpOrderItemRep.GetList(x => orderIds.Contains(x.RefOrderID) && orderItemIds.Contains(x.RefOrderItemID) && (x.StockItemID > 0 || x.RsStatus == 4)).ToList();
                if (drpOrderItems.Count == 0)
                {
                    return JobResponse<string>.Ok("无经销商相关订单");
                }
                foreach (var item in customOrderItems)
                {
                    var items = drpOrderItems.Where(x => x.RefOrderItemID == item.OrderDetailID).ToList();
                    if (items.Count == 0) { continue; }
                    var agentStock = items.Where(x => x.StockItemID > 0).Sum(x => x.Quantity) + items.Where(x => x.RsStatus == 4).Sum(x => x.RsQuantity);
                    customOrderDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.AgentStock, agentStock));
                }

            }
            return JobResponse<string>.Ok("成功");

        }
        #endregion
    }
}
