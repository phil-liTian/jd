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
using MongoDB.Repository;
using ShoppingMall.Open.Repository.Mongo;
using Mallcoo.Transfer.Protocol;
using MongoDB.Driver;
using Mallcoo.Transfer.Enum;
using Mallcoo.Transfer;
using ShoppingMall.Web.Util;
using Mc.ClientUser.Service.ContractModel;

namespace ShoppingMall.Task.OrderService
{
    public class DistributionService
    {

        #region GetInstance
        private static Lazy<DistributionService> _instance = new Lazy<DistributionService>(() => new DistributionService());
        public static DistributionService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 分销生成任务表 仓储
        /// </summary>
        private static DistributionCreateTaskRepository DisCreateTaskRepo { get { return RepositoryContainer.Resolve<DistributionCreateTaskRepository>(); } }

        /// <summary>
        /// 佣金调整任务 仓储
        /// </summary>
        private static DistributionAdjustTaskRepository DisAdjustTaskRepo { get { return RepositoryContainer.Resolve<DistributionAdjustTaskRepository>(); } }

        /// <summary>
        /// 佣金解冻任务 仓储
        /// </summary>
        private static DistributionReleaseTaskRepository DisReleaseTaskRepo { get { return RepositoryContainer.Resolve<DistributionReleaseTaskRepository>(); } }

        /// <summary>
        /// 分销活动 仓储
        /// </summary>
        private static DistributionActivityRepository DisActivityRepo { get { return RepositoryContainer.Resolve<DistributionActivityRepository>(); } }

        /// <summary>
        /// 分销活动内容 仓储
        /// </summary>
        private static DistributionItemRepository DisItemRepo { get { return RepositoryContainer.Resolve<DistributionItemRepository>(); } }

        /// <summary> 
        /// 分销员 仓储 
        /// </summary>
        private static DistributerRepository DistributerRepo { get { return RepositoryContainer.Resolve<DistributerRepository>(); } }

        /// <summary>
        /// 分销订单 仓储 
        /// </summary>
        private static DistributionOrderRepository DisOrderRepo { get { return RepositoryContainer.Resolve<DistributionOrderRepository>(); } }

        /// <summary>
        /// 分销交易单 仓储
        /// </summary>
        private static DistributionTradeRepository DisTradeRepo { get { return RepositoryContainer.Resolve<DistributionTradeRepository>(); } }

        /// <summary>
        /// 分销订单明细 仓储
        /// </summary>
        private static DistributionOrderDetailRepository DisOrderDetailRepo { get { return RepositoryContainer.Resolve<DistributionOrderDetailRepository>(); } }

        /// <summary>
        /// 单人分销奖励补贴上限记录表 仓储
        /// </summary>
        private static UserCapLimitRepository UCLimitRep { get { return RepositoryContainer.Resolve<UserCapLimitRepository>(); } }

        /// <summary>
        /// 分销商品统计表
        /// </summary>
        private static DistributionSkuRepository DisSkuRepo { get { return RepositoryContainer.Resolve<DistributionSkuRepository>(); } }

        /// <summary>
        /// 分销客户统计表
        /// </summary>
        private static DistributionCustomerRepository DisCustomerRepo { get { return RepositoryContainer.Resolve<DistributionCustomerRepository>(); } }

        /// <summary>
        /// 自增编号
        /// </summary>
        private static AutoIncrementedRepository AutoIncrementedRep { get { return RepositoryContainer.Resolve<AutoIncrementedRepository>(); } }

        /// <summary>
        /// 分销releaseTask 数据补偿任务
        /// </summary>
        private static DistributionMakeUpTaskRepository disMakeUpTaskRep { get { return RepositoryContainer.Resolve<DistributionMakeUpTaskRepository>(); } }
        /// <summary>
        /// 分销订单
        /// </summary>
        private static DistributionOrderRepository disOrderRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 分销交易解冻任务 仓储
        /// </summary>
        private static DistributionReleaseTaskRepository disReleaseTaskRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();
        /// <summary>
        /// 分销交易单
        /// </summary>
        private static DistributionTradeRepository disTradeRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionTradeRepository>();


        private static CouponOrderDetailRepository couponOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        #endregion

        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int _limit = 20;

        /// <summary>
        /// 任务失败时的重新执行次数
        /// </summary>
        private const int _excuteCount = 2;

        #region 任务1：生成分销数据任务 None - UnRelease

        /// <summary>
        /// 生成分销数据
        /// </summary>
        public  void DisCreate()
        {
            var taskList = DisCreateTaskRepo.GetTaskList(_limit, _excuteCount);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }
            var orderIds = taskList.Select(x => x.OrderID).Distinct().ToList();
            var disInitData = GetDisInitData(orderIds);//获取分销相关数据，此方法会剔除掉无效活动下的部分数据

            var nowTime = DateTime.Now;
            foreach (var item in taskList)
            {
                try
                {
                    var order = disInitData.OrderList.Where(x => x.ID == item.OrderID).FirstOrDefault();

                    var orderDetailList = disInitData.OrderDetailList.Where(x => x.OrderID == item.OrderID).ToList();
                    if (orderDetailList.Count <= 0)
                    {
                        //剔除掉已经下线和过期的分销商品订单明细后，可能order下已经没有分销商品了
                        item.Response = "该订单下所有分销活动已经过期或下线";
                        item.IsSuccess = true;
                        item.ExcuteCount += 1;
                        DisCreateTaskRepo.FinishTask(item);
                        continue;
                    }

                    #region 生成一笔分销订单数据DistributionOrder

                    DistributionOrder DisOrder = new DistributionOrder()
                    {
                        DOrderNo = AutoIncrementedRep.GetDOrderNo(order.MallID), //分销订单编号
                        MallID = order.MallID,
                        ShopID = order.ShopID,
                        OrderID = order.ID,
                    };

                    #endregion

                    #region 生成分销交易单和分销订单明细数据

                    //通过分销员分组OrderDetails
                    var orderDetailDic = orderDetailList.GroupBy(x => x.DistributionNo).ToDictionary(x => x.Key);

                    List<DistributionTrade> DisTradeList = new List<DistributionTrade>();
                    List<DistributionOrderDetail> DisOrderDetailList = new List<DistributionOrderDetail>();
                    List<Distributer> ToUpdateDistributer = new List<Distributer>();
                    foreach (var orderDetails in orderDetailDic)
                    {
                        var distributer = disInitData.DistributerList.FirstOrDefault(x => x.DistributerNo == orderDetails.Key);
                        if (distributer == null)
                        {
                            continue;//根据分销人编号未找到有效的分销人信息
                        }

                        string dTrderNo = AutoIncrementedRep.GetDTradeNo(order.MallID);
                        List<DistributionOrderDetail> _disOrderDetailList = new List<DistributionOrderDetail>();
                        foreach (var orderDetail in orderDetails.Value)
                        {
                            #region 基础数据获取和校验

                            var dActivity = disInitData.DActivityList.FirstOrDefault(x => x.ID == orderDetail.DAID);
                            if (dActivity == null)
                            {
                                continue;//根据分销活动ID未找到有效的分销活动信息
                            }

                            var dItem = disInitData.DItemList.FirstOrDefault(x => x.PropertyValueIds == orderDetail.PropertyValueIds && x.DAID == dActivity.ID);
                            if (dItem == null)
                            {
                                continue;//根据分销活动ID和规格属性IDs未找到有效的分销活动内容信息
                            }

                            //现在有分销员自购得佣金、以及自己跟自己绑定，所以此逻辑被注释
                            ////用户端分销 不能分销自己的商品
                            //if (dActivity.DisActivityType == DisActivityType.Client && order.UID == distributer.DistributerID)
                            //{
                            //    continue;
                            //}

                            #endregion

                            #region 计算单个sku的佣金

                            var disAmount_Per = dItem.DItemAmount;//单个商品的佣金
                            if (dActivity.CommissionType == CommissionType.ByRate)
                            {
                                //按比例计算后向下取整，保留两位小数;
                                disAmount_Per = Math.Floor(Convert.ToDecimal(orderDetail.Price * Convert.ToDecimal(dItem.DItemRate))) / 100;
                            }

                            #endregion

                            #region 生成一条分销订单明细数据

                            DistributionOrderDetail disOrderDetail = new DistributionOrderDetail()
                            {
                                OrderID = order.ID,
                                OrderDetailID = orderDetail.ID,
                                DOrderDetailType = DOrderDetailType.Order,
                                DistributerNo = distributer.DistributerNo,
                                UID = order.UID,
                                DOrderNo = DisOrder.DOrderNo,
                                DTradeNo = dTrderNo,
                                DAID = orderDetail.DAID,
                                DItemID = dItem.ID,
                                CommissionType = dActivity.CommissionType,
                                DItemRate = dItem.DItemRate,
                                DItemAmount = dItem.DItemAmount,
                                PerDisAmount = disAmount_Per,
                                TotalDisAmount = disAmount_Per * orderDetail.Quantity,
                                SubDisAmount = disAmount_Per * orderDetail.Quantity,
                                BackDisAmount = 0,
                                DOrderDetailStatus = DOrderDetailStatus.UnRelease,
                                Comment = "",
                            };
                            _disOrderDetailList.Add(disOrderDetail);

                            #endregion

                            #region 生成一条分销商品统计数据
                            var disSku = disInitData.DisSkuList.FirstOrDefault(x => x.DistributerNo == distributer.DistributerNo && x.PropertyValueIds == orderDetail.PropertyValueIds);
                            if (disSku == null)
                            {
                                disSku = new DistributionSku()
                                {
                                    DistributerNo = distributer.DistributerNo,
                                    ProductID = orderDetail.ProductID,
                                    PropertyValueIds = orderDetail.PropertyValueIds,
                                    BuyQuantity = orderDetail.Quantity
                                };
                                disInitData.DisSkuList.Add(disSku);
                                distributer.TotalDisProducts += 1;//分销商品数量+1
                            }
                            else
                            {
                                disSku.BuyQuantity += orderDetail.Quantity;
                            }

                            #endregion

                            #region 佣金为0时，自动取消
                            if (disOrderDetail.SubDisAmount <= 0)
                            {
                                disOrderDetail.DOrderDetailStatus = DOrderDetailStatus.Canceled;
                                disOrderDetail.Comment = "佣金总计为0";
                                disOrderDetail.IsValid = false;
                                continue;
                            }

                            #endregion

                            #region 活动补贴上限判断

                            var updateRemainTotalCap = DisActivityRepo.OperatingTotalIncome(disOrderDetail.DAID, disOrderDetail.TotalDisAmount, dActivity.TotalCap);
                            if (updateRemainTotalCap == null || updateRemainTotalCap.TotalIncome > dActivity.TotalCap)
                            {
                                disOrderDetail.DOrderDetailStatus = DOrderDetailStatus.Canceled;
                                disOrderDetail.Comment = "已达活动补贴总上限";
                                disOrderDetail.IsValid = false;
                                disOrderDetail.TotalDisAmount = 0;
                                disOrderDetail.SubDisAmount = 0;
                                continue;
                            }

                            #endregion

                            #region 单人补贴上限判断,UserCap大于0表示开启了单人补贴上限

                            if (dActivity.UserCap > 0)
                            {
                                disOrderDetail.IsOpenUserCap = true;
                                var updateTotalIncome = UCLimitRep.OperatingTotalIncome(disOrderDetail.DAID, distributer.DistributerNo, disOrderDetail.TotalDisAmount, dActivity.UserCap);

                                if (updateTotalIncome == null || updateTotalIncome.TotalIncome > dActivity.UserCap)
                                {
                                    //归还分销活动表的TotalIncome
                                    DisActivityRepo.OperatingTotalIncome(disOrderDetail.DAID, -disOrderDetail.TotalDisAmount, dActivity.TotalCap);

                                    disOrderDetail.DOrderDetailStatus = DOrderDetailStatus.Canceled;
                                    disOrderDetail.Comment = "已达单人补贴上限";
                                    disOrderDetail.IsValid = false;
                                    disOrderDetail.TotalDisAmount = 0;
                                    disOrderDetail.SubDisAmount = 0;


                                }
                            }

                            #endregion

                        }

                        if (_disOrderDetailList.Count > 0)
                        {
                            //分销交易单总金额
                            var totalDisAmount = _disOrderDetailList.Where(x => x.IsValid && x.DOrderDetailStatus == DOrderDetailStatus.UnRelease).Sum(x => x.TotalDisAmount);

                            #region 根据分销人No ,生成一笔分销交易单数据

                            DistributionTrade distributionTrade = new DistributionTrade()
                            {
                                DTradeNo = dTrderNo,
                                MallID = order.MallID,
                                DistributerID = distributer.DistributerID,
                                DistributerNo = orderDetails.Key,
                                DistributerType = distributer.DistributerType,
                                DOrderNo = DisOrder.DOrderNo,
                                UID = order.UID,
                                DTradeStatus = totalDisAmount <= 0 ? DTradeStatus.Canceled : DTradeStatus.UnRelease,//如果总金额为0，则自动置为取消状态
                                Version = 1,
                                TotalDisAmount = totalDisAmount,
                                SubDisAmount = totalDisAmount,
                                BackDisAmount = 0,
                            };

                            #endregion

                            distributer.UnSettledIncome += totalDisAmount;//待结算收入统计
                            distributer.TotalDisOrders += 1;//累计订单数
                            distributer.TotalIncome += totalDisAmount;//佣金总计
                            ToUpdateDistributer.Add(distributer);

                            #region 分销员客户统计
                            var disCumstomer = disInitData.DisCustomerList.FirstOrDefault(x => x.UID == order.UID && x.DistributerNo == distributer.DistributerNo);
                            if (disCumstomer == null)
                            {
                                disCumstomer = new DistributionCustomer()
                                {
                                    DistributerNo = distributer.DistributerNo,
                                    UID = order.UID,
                                    BindingStartTime = DateTime.Now,
                                    BindingStatus = Enum.Distribution.DisBindingStatus.NotBinding,
                                    UserName = order.UserName,
                                    Mobile = order.Mobile,
                                    DataSource = DataDict.GetDisCustomerSource(order.DataSource),
                                    PayTime = order.PayTime
                                };
                                disInitData.DisCustomerList.Add(disCumstomer);
                                distributer.TotalCustomer += 1;//分销客户数量+1
                            }
                            else
                            {
                                disCumstomer.UserName = order.UserName;
                                disCumstomer.Mobile = order.Mobile;
                                disCumstomer.DataSource = DataDict.GetDisCustomerSource(order.DataSource);
                                disCumstomer.PayTime = order.PayTime;
                            }

                            #endregion

                            DisTradeList.Add(distributionTrade);
                            DisOrderDetailList.AddRange(_disOrderDetailList);
                        }
                    }

                    #endregion

                    if (DisTradeList.Count > 0 && DisOrderDetailList.Count > 0)
                    {
                        #region 调用TransferCreateOrder接口 

                        foreach (var disTrade in DisTradeList)
                        {
                            if (disTrade.TotalDisAmount > 0)
                            {
                                try
                                {
                                    var createRes = CreateTransferOrder(disTrade);
                                    if (createRes.Code == ResponseCode.Success)
                                    {
                                        disTrade.IsCreateTransferOrder = true;
                                        disTrade.TransferOrderId = createRes.Data.TransferOrderId;
                                    }
                                    else
                                    {
                                        disTrade.IsCreateTransferOrder = false;//如果失败，不会重试，会在退款时或者解冻佣金时，重新创建
                                        disTrade.CreateFailReason = createRes.Message.ToString();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    disTrade.IsCreateTransferOrder = false;//如果失败，不会重试，会在退款时或者解冻佣金时，重新创建
                                    disTrade.CreateFailReason = ex.Message.ToString();
                                }
                            }
                        }

                        #endregion

                        #region 数据入库

                        DisOrderRepo.Insert(DisOrder);//插入分销订单数据
                        DisTradeRepo.InsertBatch(DisTradeList);//插入分销交易单数据
                        DisOrderDetailRepo.InsertBatch(DisOrderDetailList);//插入分销订单明细数据

                        #region 更新分销员表上统计字段

                        foreach (var distributer in ToUpdateDistributer)
                        {
                            DistributerRepo.FindOneAndUpdate(x => x.ID == distributer.ID, u => u
                               .Set(x => x.UnSettledIncome, distributer.UnSettledIncome)
                               .Set(x => x.TotalDisOrders, distributer.TotalDisOrders)
                               .Set(x => x.TotalIncome, distributer.TotalIncome)
                               .Set(x => x.TotalCustomer, distributer.TotalCustomer)
                               .Set(x => x.TotalDisProducts, distributer.TotalDisProducts)
                               .Set(x => x.UpdateTime, DateTime.Now));
                        }

                        #endregion

                        #region 更新或插入分销商品统计表

                        var toUpdateDisSkus = disInitData.DisSkuList.Where(x => x.ID > 0).ToList();
                        var toInsertDisSkus = disInitData.DisSkuList.Where(x => x.ID <= 0).ToList();
                        if (toInsertDisSkus.Count > 0)
                        {
                            DisSkuRepo.InsertBatch(toInsertDisSkus);
                        }
                        foreach (var disSku in toUpdateDisSkus)
                        {
                            DisSkuRepo.FindOneAndUpdate(x => x.ID == disSku.ID, u => u
                                .Set(x => x.BuyQuantity, disSku.BuyQuantity)
                                .Set(x => x.UpdateTime, DateTime.Now));
                        }

                        #endregion

                        #region 更新或插入分销客户统计表

                        var toUpdateDisCustomers = disInitData.DisCustomerList.Where(x => x.ID > 0).ToList();
                        var toInsertDisCustomers = disInitData.DisCustomerList.Where(x => x.ID <= 0).ToList();
                        if (toInsertDisCustomers.Count > 0)
                        {
                            DisCustomerRepo.InsertBatch(toInsertDisCustomers);
                        }
                        foreach (var disCustomer in toUpdateDisCustomers)
                        {
                            DisCustomerRepo.UpdateOne(x => x.ID == disCustomer.ID, disCustomer);
                        }

                        #endregion

                        #endregion
                    }

                    item.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    item.IsSuccess = false;
                    item.Response = ex.Message.ToString();
                }

                #region 处理任务执行结果

                item.ExcuteCount += 1;
                DisCreateTaskRepo.FinishTask(item);

                #endregion  
            }
        }

        /// <summary>
        ///  获取分销的订单和分销的订单明细
        /// </summary>
        /// <param name="orderIDs"></param>
        /// <returns></returns>
        private  DisInitData GetDisInitData(List<long> orderIDs)
        {
            #region 根据订单ID集合获取分销的订单明细数据

            List<Order> orders = new List<Order>();
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orders = work.Orders.Where(x => orderIDs.Contains(x.ID)).ToList();

                orderDetailList = work.OrderDetails.Where(x => orderIDs.Contains(x.OrderID) && x.OrderMode == OrderMode.Order
                && !string.IsNullOrEmpty(x.DistributionNo) && x.DAID > 0
                ).ToList();
            }

            #endregion

            #region 获取活动有效期内，且上线中的分销内容和分销活动

            var daids = orderDetailList.Select(x => x.DAID).Distinct().ToList();
            var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).Distinct().ToList();

            var dItems = DisItemRepo.GetList(x => propertyValueIds.Contains(x.PropertyValueIds) && daids.Contains(x.DAID) &&
                    x.IsOnLine && x.STime < DateTime.Now && x.ETime > DateTime.Now
            );
            var dActivities = DisActivityRepo.GetList(x => daids.Contains(x.ID) && x.IsOnLine && x.STime < DateTime.Now && x.ETime > DateTime.Now);

            #endregion

            #region  获取分销人信息

            var distributionNos = orderDetailList.Select(x => x.DistributionNo).Distinct().ToList();
            var distributers = DistributerRepo.GetDistributerByNo(distributionNos);

            #endregion

            #region 获取分销商品统计、分销客户统计数据
            var uids = orders.Select(x => x.UID).Distinct().ToList();
            var disSkus = DisSkuRepo.GetDistributionSkus(distributionNos, propertyValueIds);
            var disCustomers = DisCustomerRepo.GetDistributionCustomers(distributionNos, uids);
            #endregion

            #region 剔除掉活动已经下线或者过期的分销商品订单明细

            List<OrderDetail> _orderDetailList = new List<OrderDetail>();
            foreach (var item in dItems)
            {
                var dActivity = dActivities.FirstOrDefault(x => x.ID == item.DAID);
                if (dActivity == null)
                {
                    continue;
                }
                var orderDetails = orderDetailList.Where(x => x.PropertyValueIds == item.PropertyValueIds && x.DAID == item.DAID).ToList();
                if (orderDetails == null || orderDetails.Count <= 0)
                {
                    continue;
                }

                _orderDetailList.AddRange(orderDetails);
            }

            #endregion

            DisInitData res = new DisInitData()
            {
                OrderList = orders,
                OrderDetailList = _orderDetailList,
                DActivityList = dActivities,
                DItemList = dItems,
                DistributerList = distributers,
                DisSkuList = disSkus,
                DisCustomerList = disCustomers
            };

            return res;
        }

        #endregion

        #region 任务2：佣金调整，用于退款退佣金
        /// <summary>
        /// 佣金调整任务，用于退款退佣金
        /// </summary>
        public  void DisAdjust()
        {
            var taskList = DisAdjustTaskRepo.GetTaskList(_limit, _excuteCount);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }

            var dTradeIds = taskList.Select(x => x.DTradeID).Distinct().ToList();

            //获取分销交易单数据
            var dTradeList = DisTradeRepo.GetList(x => dTradeIds.Contains(x.ID));

            //退款的分销订单明细 - 仅计算IsValid==true的退款佣金
            var dTradeNos = dTradeList.Select(x => x.DTradeNo).Distinct().ToList();
            var refundDOrderDetaillist = DisOrderDetailRepo.GetList(x => dTradeNos.Contains(x.DTradeNo) && x.IsValid && x.DOrderDetailType == DOrderDetailType.Refund);

            foreach (var task in taskList)
            {
                try
                {
                    #region 基础数据获取和校验

                    var dTrade = dTradeList.FirstOrDefault(x => x.ID == task.DTradeID);
                    if (dTrade == null)
                    {
                        task.IsSuccess = true;
                        task.Response = "未找到有效的分销交易单";
                        DisAdjustTaskRepo.FinishTask(task);
                        continue;
                    }

                    #endregion

                    //分佣退还金额总和
                    var refundDOrderDetails = refundDOrderDetaillist.Where(x => x.DTradeNo == dTrade.DTradeNo);
                    var totalBackDisAmount = refundDOrderDetails.Sum(x => x.BackDisAmount);

                    #region 分销交易更新

                    //根据下单的分销订单明细和退单的分销订单明细，重新计算分佣金额和退款分佣金额
                    dTrade.SubDisAmount = dTrade.TotalDisAmount - totalBackDisAmount;
                    dTrade.BackDisAmount = totalBackDisAmount;
                    dTrade.Version += 1;
                    bool needCancelOrder = false;
                    if (dTrade.SubDisAmount <= 0)
                    {
                        dTrade.DTradeStatus = DTradeStatus.Canceled;
                        needCancelOrder = true;
                    }
                    #endregion

                    if (dTrade.IsCreateTransferOrder)
                    {
                        #region 调整佣金

                        var adjustRes = AdjustTransferOrder(dTrade, dTrade.SubDisAmount, null, needCancelOrder);
                        if (adjustRes.Code == ResponseCode.Success)
                        {
                            task.IsSuccess = true;
                        }
                        else
                        {
                            task.IsSuccess = false;
                            task.Response = adjustRes.Message.ToString();
                        }

                        #endregion
                    }
                    else
                    {
                        #region 未在Transfer生成过佣金记录，此时来生成，一般是因为DisCreate调transfer接口失败

                        //1.先用dTrade.TotalDisAmount去创建transfer Order
                        var createRes = CreateTransferOrder(dTrade);
                        if (createRes.Code == ResponseCode.Success)
                        {
                            dTrade.IsCreateTransferOrder = true;
                            dTrade.TransferOrderId = createRes.Data.TransferOrderId;

                            #region 2. 然后再用先用dTrade.SubDisAmount调用修改金额接口

                            var adjustRes = AdjustTransferOrder(dTrade, dTrade.SubDisAmount, null, needCancelOrder);
                            if (adjustRes.Code == ResponseCode.Success)
                            {
                                task.IsSuccess = true;
                            }
                            else
                            {
                                task.IsSuccess = false;
                                task.Response = adjustRes.Message.ToString();
                            }

                            #endregion
                        }
                        else
                        {
                            task.IsSuccess = false;
                            dTrade.IsCreateTransferOrder = false;
                            dTrade.CreateFailReason = createRes.Message.ToString();
                        }

                        #endregion
                    }

                    DisTradeRepo.UpdateOne(x => x.ID == dTrade.ID, dTrade);
                }
                catch (Exception ex)
                {
                    task.IsSuccess = false;
                    task.Response = ex.Message.ToString();
                }

                #region 处理任务执行结果
                DisAdjustTaskRepo.FinishTask(task);
                #endregion  
            }

            #region 开始执行下一批 
            if (taskList.Count >= _limit)
            {
                System.Threading.Thread.Sleep(20);
                DisAdjust();
            }
            #endregion
        }

        #endregion

        #region 任务3：分销佣金解冻任务，用于分销佣金解冻 UnRelease ->Released
        /// <summary>
        /// 分销佣金解冻任务
        /// </summary>
        public void DisRelase()
        {
            var taskList = DisReleaseTaskRepo.GetTaskList(_limit, _excuteCount);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }
            #region 基础数据获取

            //分销交易单
            var dTradeIds = taskList.Select(x => x.DTradeID).Distinct().ToList();
            var dTradeList = DisTradeRepo.GetList(x => dTradeIds.Contains(x.ID) && (x.DTradeStatus == DTradeStatus.UnRelease || x.DTradeStatus == DTradeStatus.ReleaseFail));

            //分销交易订单明细(下单、退款的)
            var disTradeNos = dTradeList.Select(x => x.DTradeNo).ToList();
            var allDisOrderDetailList = DisOrderDetailRepo.GetList(x => disTradeNos.Contains(x.DTradeNo) && x.IsValid);
            var orlDisOrderDetailList = allDisOrderDetailList.Where(x => x.DOrderDetailType == DOrderDetailType.Order);
            var refundDisOrderDetailList = allDisOrderDetailList.Where(x => x.DOrderDetailType == DOrderDetailType.Refund);

            //获取正在退款中的订单明细、正在调整佣金中的任务
            var orderDetailIds = orlDisOrderDetailList.Select(x => x.OrderDetailID).ToList();
            var refundingOrderDetails = IsRefundingOrderDetail(orderDetailIds);
            var adjustingTasks = AdjustingTask(dTradeIds);

            //分销员信息表
            var distributerNos = dTradeList.Select(x => x.DistributerNo).Distinct().ToList();
            var distributerList = DistributerRepo.GetList(x => distributerNos.Contains(x.DistributerNo));

            #endregion

            foreach (var task in taskList)
            {
                #region 基础数据验证

                var dTrade = dTradeList.FirstOrDefault(x => x.ID == task.DTradeID);
                if (dTrade == null)
                {
                    task.IsSuccess = true;
                    task.Response = "未找到有效的分销交易单";
                    DisReleaseTaskRepo.FinishTask(task);
                    continue;
                }

                var dOrderDetails = orlDisOrderDetailList.Where(x => x.DTradeNo == dTrade.DTradeNo).ToList();
                if (dOrderDetails == null || dOrderDetails.Count <= 0)
                {
                    task.IsSuccess = true;
                    task.Response = "未找到有效的分销订单明细";
                    DisReleaseTaskRepo.FinishTask(task);
                    continue;
                }

                var distributer = distributerList.FirstOrDefault(x => x.DistributerNo == dTrade.DistributerNo);

                #endregion

                try
                {
                    #region 存在正在退款的商品

                    //1.判断分销交易下的所有分销订单明细对应的原始订单明细是否有正在退款的商品
                    //1.1 如果存在，则FreeTime+1天， ExcuteCount重置为0, IsSuccess重置为false
                    var _orderDetailIds = dOrderDetails.Select(x => x.OrderDetailID);
                    var exsitRefundingOrderDetail = refundingOrderDetails.Exists(x => _orderDetailIds.Contains(x.ID));
                    if (exsitRefundingOrderDetail)
                    {
                        task.IsSuccess = false;
                        task.ExcuteCount = 0;
                        task.FreeTime = task.FreeTime.AddDays(1);//一天后重试
                        task.Response = "存在正在退款中的订单，请尽快审核退款";
                        DisReleaseTaskRepo.FinishTask(task);
                        continue;
                    }

                    #endregion

                    #region 存在正在调整佣金的任务

                    //如果存在该分销交易下存在未执行完成的分销佣金调整任务DistributionAdjustTask，则FreeTime+30分钟，ExcuteCount重置为0，IsSuccess重置为false
                    var exsitAdjustingTask = adjustingTasks.Exists(x => x.DTradeID == dTrade.ID);
                    if (exsitAdjustingTask)
                    {
                        task.IsSuccess = false;
                        task.ExcuteCount = 0;
                        task.FreeTime = task.FreeTime.AddMinutes(30);//30分钟后重试
                        task.Response = "存在正在处理中的佣金调整任务，30分钟后重试";
                        DisReleaseTaskRepo.FinishTask(task);
                        continue;
                    }

                    #endregion

                    #region 重新统计SubDisAmount,并更新DisTrade分销交易

                    //根据下单的分销订单明细和退单的分销订单明细，重新计算分佣金额和退款分佣金额
                    var refundDOrderDetails = refundDisOrderDetailList.Where(x => x.DTradeNo == dTrade.DTradeNo);
                    var totalBackDisAmount = refundDOrderDetails.Sum(x => x.BackDisAmount);
                    dTrade.SubDisAmount = dTrade.TotalDisAmount - totalBackDisAmount;
                    dTrade.BackDisAmount = totalBackDisAmount;
                    dTrade.Version += 1;
                    bool needCancelOrder = false;
                    if (dTrade.SubDisAmount <= 0)
                    {
                        dTrade.DTradeStatus = DTradeStatus.Canceled;
                        needCancelOrder = true;
                    }
                    #endregion

                    #region 解冻分佣佣金,也就是修改transfer订单的支付时间

                    if (dTrade.IsCreateTransferOrder)
                    {
                        #region 解冻分佣佣金

                        var adjustRes = AdjustTransferOrder(dTrade, dTrade.SubDisAmount, task.FreeTime, needCancelOrder);

                        if (adjustRes.Code == ResponseCode.Success)
                        {
                            task.IsSuccess = true;
                            dTrade.DTradeStatus = DTradeStatus.Released;
                        }
                        else
                        {
                            dTrade.DTradeStatus = DTradeStatus.ReleaseFail;
                            task.IsSuccess = false;
                            task.Response = adjustRes.Message.ToString();
                        }

                        #endregion
                    }
                    else
                    {
                        #region 未在Transfer生成过佣金记录，此时来生成，一般是因为DisCreate调transfer接口失败

                        //1.先用dTrade.TotalDisAmount去创建transfer Order
                        var createRes = CreateTransferOrder(dTrade);
                        if (createRes.Code == ResponseCode.Success)
                        {
                            dTrade.IsCreateTransferOrder = true;
                            dTrade.TransferOrderId = createRes.Data.TransferOrderId;

                            #region 2. 然后再用调用dTrade.SubDisAmount 和 task.FreeTime 调用修改金额接口来解冻佣金

                            var adjustRes = AdjustTransferOrder(dTrade, dTrade.SubDisAmount, task.FreeTime, needCancelOrder);

                            if (adjustRes.Code == ResponseCode.Success)
                            {
                                task.IsSuccess = true;
                                dTrade.DTradeStatus = DTradeStatus.Released;
                            }
                            else
                            {
                                dTrade.DTradeStatus = DTradeStatus.ReleaseFail;
                                task.IsSuccess = false;
                                task.Response = adjustRes.Message.ToString();
                            }

                            #endregion
                        }
                        else
                        {
                            task.IsSuccess = false;
                            dTrade.IsCreateTransferOrder = false;
                            dTrade.CreateFailReason = createRes.Message.ToString();
                        }

                        #endregion
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    task.IsSuccess = false;
                    task.Response = ex.Message.ToString();
                }

                #region 更新分销订单明细的状态为Released已发放 | ReleaseFail 发放失败，版本号+1

                dTrade.Version += 1; //每次都需要更新一次
                dTrade.UpdateTime = DateTime.Now;
                dTrade.ReleaseTime = DateTime.Now;
                DisTradeRepo.UpdateOne(x => x.ID == dTrade.ID, dTrade);

                #endregion

                #region 更新分销订单明细的状态为Released已发放，发放失败的不做更新

                if (task.IsSuccess && dTrade.DTradeStatus == DTradeStatus.Released)
                {
                    foreach (var dOrderDetail in dOrderDetails)
                    {
                        dOrderDetail.DOrderDetailStatus = DOrderDetailStatus.Released;
                        dOrderDetail.UpdateTime = DateTime.Now;
                        DisOrderDetailRepo.UpdateOne(x => x.ID == dOrderDetail.ID, dOrderDetail);
                    }

                    #region 解冻成功后，修改分销明细上的统计信息

                    distributer.RealIncome += dTrade.SubDisAmount;
                    distributer.UnSettledIncome -= dTrade.SubDisAmount;
                    DistributerRepo.FindOneAndUpdate(x => x.ID == distributer.ID, u => u
                               .Set(x => x.RealIncome, distributer.RealIncome)
                               .Set(x => x.UnSettledIncome, distributer.UnSettledIncome)
                               .Set(x => x.UpdateTime, DateTime.Now));

                    #endregion
                }

                #endregion

                #region 处理任务执行结果
                DisReleaseTaskRepo.FinishTask(task);
                #endregion  
            }

            //#region 开始执行下一批 
            //if (taskList.Count >= _limit)
            //{
            //    System.Threading.Thread.Sleep(20);
            //    DisRelase();
            //}
            //#endregion
        }

        /// <summary>
        /// 获取正在退款的订单明细
        /// </summary>
        /// <param name="orderDetailids"></param>
        /// <returns></returns>
        public static List<OrderDetail> IsRefundingOrderDetail(List<long> orderDetailids)
        {
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orderDetailList = work.OrderDetails.Where(x => orderDetailids.Contains(x.ID) && x.OrderMode == OrderMode.Order
                && x.IsRefunding
                ).ToList();
            }

            return orderDetailList;
        }

        /// <summary>
        /// 获取正在处理中的分佣佣金退还任务
        /// </summary>
        /// <param name="orderDetailids"></param>
        /// <returns></returns>
        public static List<DistributionAdjustTask> AdjustingTask(List<long> dTradeIDs)
        {
            return DisAdjustTaskRepo.GetList(x => x.IsSuccess == false && x.ExcuteCount < _excuteCount && dTradeIDs.Contains(x.DTradeID));
        }

        #endregion

        #region 任务4：分销Relase 数据没有生成 进行补偿

        /// <summary>
        /// 分销Relase 数据补偿
        /// </summary>
        /// <param name="ExcuteCountLimt"></param>
        public  void DisMakeUp(int ExcuteCountLimt)
        {
            var tasks = disMakeUpTaskRep.GetList(x => !x.IsSuccess && x.ExcuteCount < ExcuteCountLimt, limit: 10);
            if (tasks != null && tasks.Count > 0)
            {
                //如果券 未开启自动退或随意退 则立马解冻分销资金
                //判断订单是否为全电子券
                var orderIds = tasks.Select(x => x.OrderID).ToList();
                //含有普通商品的订单号
                var productOrderIds = new List<long>();

                //查找电子券订单明细
                using (UnitOfWork work = new UnitOfWork())
                {
                    productOrderIds = work.OrderDetailRep.GetList(x => x.OrderMode == OrderMode.Order && orderIds.Contains(x.OrderID) && x.ProductPrepaidType != ProductPrepaidType.Coupon).Select(x => x.OrderID).ToList();
                }



                #region 查找分销订单明细 以及券明细
                var couponOrderDetails = couponOrderDetailRep.GetCanRefundOrderIds(x => orderIds.Contains(x.OrderID));
                var orderDetailIds = couponOrderDetails.Select(x => x.OrderDetailID).ToList();
                var disOrderDetails = DisOrderDetailRepo.GetDTradeNos(t => orderIds.Contains(t.OrderID) && t.IsValid && orderDetailIds.Contains(t.OrderDetailID) && t.DOrderDetailType == DOrderDetailType.Order);
                #endregion

                foreach (var item in tasks)
                {
                    //获取该订单下，待发放的分销订单
                    var dOrder = disOrderRepo.Get(x => x.OrderID == item.OrderID);
                    if (dOrder == null)
                    {
                        disMakeUpTaskRep.UpdateOne(x => x.ID == item.ID, t => t.Inc(o => o.ExcuteCount, 1).Set(o => o.UpdateTime, DateTime.Now));
                        return;//不存在，则说明无须解冻
                    }

                    var dTradeList = disTradeRepo.GetList(x => x.DOrderNo == dOrder.DOrderNo && x.DTradeStatus == Enum.DTradeStatus.UnRelease);
                    if (dTradeList.Count == 0)
                    {
                        disMakeUpTaskRep.UpdateOne(x => x.ID == item.ID, t => t.Inc(o => o.ExcuteCount, 1).Set(o => o.UpdateTime, DateTime.Now));
                        return;//不存在，则说明无须解冻
                    }

                    foreach (var dTrade in dTradeList)
                    {
                        //判断订单是否为电子券以及未自动退与随意退  如果电子券订单 未开启自动退或随意退 则立马解冻分销资金
                        var disOrderDetail = disOrderDetails.FirstOrDefault(x => x.DTradeNo == dTrade.DTradeNo);
                        bool releaseNow = disOrderDetail != null;
                        if (releaseNow)
                        {
                            var couponOrderDetail = couponOrderDetails.FirstOrDefault(x => x.OrderDetailID == disOrderDetail.OrderDetailID);
                            releaseNow = couponOrderDetail != null && !couponOrderDetail.AnyRefund && !couponOrderDetail.ExpireAutoRefund;
                        }
                        var freeTime = releaseNow ? DateTime.Now.AddDays(-15) : DateTime.Now;
                        disReleaseTaskRepo.AddTask(dTrade.ID, freeTime);
                    }

                    disMakeUpTaskRep.UpdateOne(x => x.ID == item.ID, t => t.Inc(o => o.ExcuteCount, 1).Set(o => o.UpdateTime, DateTime.Now).Set(o => o.IsSuccess, true));
                }

            }


        }
        #endregion

        #region 任务5：分销客户用户信息补全
        /// <summary>
        /// 分销客户用户信息补全
        /// </summary>
        public static void DisUserInfoMakeUp()
        {
            var customers = DisCustomerRepo.GetList(t => t.Mobile == null, limit: 50);
            if (customers != null && customers.Count > 0)
            {
                //批量查询商场ID
                var distributerNos = customers.Select(t => t.DistributerNo).Distinct().ToList();
                var distributers = DistributerRepo.GetDistributerByNo(distributerNos);
                if (distributers == null || distributers.Count == 0)
                {
                    return;
                }

                //组装GetUserBatch请求参数
                GetUserBatchRequest request = new GetUserBatchRequest();
                var models = new List<GetUserBatchModel>();
                foreach (var item in customers)
                {
                    var distributer = distributers.Where(t => t.DistributerNo == item.DistributerNo).FirstOrDefault();
                    if (distributer == null)
                    {
                        continue;
                    }
                    models.Add(new GetUserBatchModel
                    {
                        MallID = distributer.MallID,
                        ParaType = 1,
                        ParaValue = item.UID.ToString(),
                        RefID = item.UID.ToString()
                    });
                }
                request.GetList = models;

                var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatch(request);
                if (res.Code != 1)
                {
                    return;
                }

                //更新分销客户表的手机号和用户名
                var userDic = res.Data.UserBatchDic;
                if (userDic == null)
                {
                    return;
                }

                foreach (var item in customers)
                {
                    string key = item.UID.ToString();
                    if (userDic.ContainsKey(key))
                    {
                        var mobile = "";
                        var userName = "";

                        var userInfo = userDic[key];
                        if (userInfo != null)
                        {
                            mobile = userInfo.Mobile == null ? "" : userInfo.Mobile;
                            userName = userInfo.NickName;
                        }

                        DisCustomerRepo.UpdateOne(t => t.ID == item.ID, o => o
                        .Set(t => t.Mobile, mobile)
                        .Set(t => t.UserName, userName)
                        .Set(t => t.UpdateTime, DateTime.Now)
                        );
                    }
                }
            }
        }
        #endregion

        #region Common Private Methods
        /// <summary>
        /// 创建佣金
        /// </summary>
        /// <param name="dTrade"></param>
        /// <returns></returns>
        private  TransferResponse<TransferOrderCreateResponse> CreateTransferOrder(DistributionTrade dTrade)
        {
            #region 初始化调用入参
            TransferOrderCreateRequest transferRequest = new TransferOrderCreateRequest()
            {
                MallId = dTrade.MallID,
                OrderNo = dTrade.DTradeNo,
                TransferOrderDate = dTrade.CreateTime.AddYears(1),//默认为1年，待解冻佣金时，再传入具体时间
                Amount = Convert.ToInt64(dTrade.TotalDisAmount * 100)
            };

            //小程序端 用户分销
            if (dTrade.DistributerType == DistributerType.User)
            {
                transferRequest.SystemTransferBusiness = 2;
                transferRequest.SystemBusinessNode = 4;
                transferRequest.UserType = UserType.LiteUser;
                transferRequest.MpUserId = 0;
                transferRequest.LiteUserId = dTrade.DistributerID;

            }
            //猫管家端 店员分销
            else
            {
                transferRequest.SystemTransferBusiness = 2;
                transferRequest.SystemBusinessNode = 131;
                transferRequest.UserType = UserType.InnerUser;
                transferRequest.MpUserId = dTrade.DistributerID;
                transferRequest.LiteUserId = 0;
            }

            #endregion
            //var res = System.Threading.Tasks.Task.Run(async () =>
            //{
            //    return await Mallcoo.Transfer.Service.Client.TransferAsyncClient.Instance.CreateTransferOrder(transferRequest);
            //}).Result;

            return Mallcoo.Transfer.Service.Client.TransferAsyncClient.Instance.CreateTransferOrder(transferRequest).Result;
        }

        /// <summary>
        /// 佣金调整任务
        /// 1. 调整佣金（退款） 2. 调整支付时间（解冻）
        /// </summary>
        /// <param name="dTrade"></param>
        /// <returns></returns>
        private  TransferResponse<TransferOrderAdjustResponse> AdjustTransferOrder(DistributionTrade dTrade, decimal? amount, DateTime? transferDate, bool needCancelOrder = false)
        {
            #region 初始化调用入参

            TransferOrderAdjustRequest transferAdjustRequest = new TransferOrderAdjustRequest()
            {
                MallId = dTrade.MallID,
                OrderNo = dTrade.DTradeNo,
                SystemTransferBusiness = 2,
                Version = dTrade.Version,
                NeedCancelOrder = needCancelOrder
            };

            if (amount.HasValue)
            {
                //修改金额（退款）
                transferAdjustRequest.Amount = Convert.ToInt64(amount.Value * 100);
            }
            if (transferDate.HasValue)
            {
                //修改时间（解冻）
                transferAdjustRequest.TransferDate = transferDate.Value;
            }

            #endregion

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(transferAdjustRequest);

            return Mallcoo.Transfer.Service.Client.TransferAsyncClient.Instance.TransferOrderAdjust(transferAdjustRequest).Result;
        }

        #endregion  
    }

    /// <summary>
    /// 分销数据生成任务中，用于聚合获取相关数据
    /// </summary>
    public class DisInitData
    {
        /// <summary>
        /// 订单列表
        /// </summary>
        public List<Order> OrderList { get; set; }

        /// <summary>
        /// 订单明细列表
        /// </summary>
        public List<OrderDetail> OrderDetailList { get; set; }

        /// <summary>
        /// 分销活动列表
        /// </summary>
        public List<DistributionActivity> DActivityList { get; set; }

        /// <summary>
        /// 分销内容列表
        /// </summary>
        public List<DistributionItem> DItemList { get; set; }

        /// <summary>
        /// 分销人列表
        /// </summary>
        public List<Distributer> DistributerList { get; set; }

        /// <summary>
        /// 分销商品统计数据
        /// </summary>
        public List<DistributionSku> DisSkuList { get; set; }

        /// <summary>
        /// 分销客户统计数据
        /// </summary>
        public List<DistributionCustomer> DisCustomerList { get; set; }

        public DisInitData()
        {
            OrderList = new List<Order>();
            OrderDetailList = new List<OrderDetail>();
            DActivityList = new List<DistributionActivity>();
            DItemList = new List<DistributionItem>();
            DistributerList = new List<Distributer>();
            DisSkuList = new List<DistributionSku>();
            DisCustomerList = new List<DistributionCustomer>();
        }

    }
}
