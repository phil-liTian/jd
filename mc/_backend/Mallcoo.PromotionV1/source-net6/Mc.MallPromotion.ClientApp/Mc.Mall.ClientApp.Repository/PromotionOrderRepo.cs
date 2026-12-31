using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromotionOrder = Mc.Mall.ClientApp.ActivityEntity.PromotionOrder;
namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动订单
    /// </summary>
    public class PromotionOrderRepo : MallSPBaseRepository_Mongo<PromotionOrder, long>
    {
        #region 活动订单修改时配置订单log
        /// <summary>
        /// 活动订单修改
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；6:修改发券状态以及订单状态)</param>
        /// <param name="bonusStatus">积分状态</param>
        /// <param name="payCenterOrderID">支付订单编号</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payStatus">支付状态</param>
        /// <param name="couponStatus">发券状态</param>
        /// <param name="orderStatus">订单状态</param>
        /// <param name="signStatus">报名状态</param>
        /// <param name="isMultiSession">是否多场次</param>
        /// <returns></returns>
        public async Task<Tuple<PromotionOrderLog, bool>> ModifyOrderStatus(long id, int type, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None,
            string payCenterOrderID = "", PayType payChannel = PayType.NoSelect, PromotionPayState payStatus = PromotionPayState.None,
            PromotionCouponStatus couponStatus = PromotionCouponStatus.None, PromotionOrderStatus orderStatus = PromotionOrderStatus.None,
            PromotionSignStatus signStatus = PromotionSignStatus.None, DateTime? refundTime = null, bool isMultiSession = false,bool isSupportRefund=false)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            var update = Update.Set(nameof(PromotionOrder.UpdateTime), DateTime.Now);
            switch (type)
            {
                case 1://积分
                    update = update.Set(nameof(PromotionOrder.BonusStatus), bonusStatus);
                    break;
                case 2://支付
                    update = update.Set(nameof(PromotionOrder.PayCenterOrderID), payCenterOrderID).Set(nameof(PromotionOrder.PayChannel), payChannel)
                                   .Set(nameof(PromotionOrder.PayStatus), payStatus);                    
                    if(payStatus== PromotionPayState.PaySuccess|| payStatus== PromotionPayState.PayFaile)
                    {
                        update= update.Set(nameof(PromotionOrder.PayTime), DateTime.Now);
                    }
                    if (payStatus == PromotionPayState.RefundFaile || payStatus == PromotionPayState.RefundSuccess)
                    {
                        update = update.Set(nameof(PromotionOrder.RefundTime), refundTime.Value);
                    }
                    if(payStatus == PromotionPayState.RefundSuccess)
                    {
                        if (isSupportRefund)
                        {
                            update = update.Set(x => x.RefundStatus, PromotionRefundStatus.Refunded);
                        }
                    }
                    break;
                case 3://发券
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus);
                    break;
                case 4://订单状态
                    update = update.Set(nameof(PromotionOrder.OrderStatus), orderStatus).Set(nameof(PromotionOrder.RunStatus), 0);
                    if(orderStatus== PromotionOrderStatus.AuditFaile)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile);
                    }
                    break;
                case 5://报名结果
                    break;
                case 6://发券状态与订单状态
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus);
                    if (orderStatus == PromotionOrderStatus.AuditSuccess)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignSuccess).Set(x => x.DealComplateTime, DateTime.Now).Set(x => x.IsSign,true);
                    }
                    break;
            }
            var orderEn = await base.GetAsync(id);
            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;
            try
            {
                if (orderEn == null || orderEn.ID < 1)
                {
                    orderEn = await base.GetAsync(id);
                }
                var logEn = GetData(order: orderEn, type: type, bonusStatus: bonusStatus, payCenterOrderID: payCenterOrderID, payChannel: payChannel, payStatus: payStatus, orderStatus: orderStatus, isMultiSession: isMultiSession);

                return new Tuple<PromotionOrderLog, bool>(logEn, isSuccess);
            }
            catch
            {
                return new Tuple<PromotionOrderLog, bool>(new PromotionOrderLog(), isSuccess);
            }
        }

        #endregion


        #region 实体转换
        /// <summary>
        /// 增加订单日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；</param>
        /// <returns></returns>
        private PromotionOrderLog GetData(PromotionOrder order, int type, PromotionBonusStatus bonusStatus,
            string payCenterOrderID, PayType payChannel, PromotionPayState payStatus,
            PromotionOrderStatus orderStatus, bool isMultiSession = false)
        {
            #region 
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = order.OrderNo,
                PayCenterOrderID = order.PayCenterOrderID,
                PromotionID = order.PromotionID,
                PromotionName = order.PromotionName,
                SessionID = order.SessionID,
                PayStateOld = order.PayStatus,
                UserID = order.UserID,
                OrderStatusOld = order.OrderStatus,
                BonusStatusOld = order.BonusStatus,
                CreateTime = DateTime.Now,
            };
            #endregion
            try
            {
                switch (type)
                {
                    case 1:
                        orderLog.BonusStatusNew = bonusStatus;
                        orderLog.OperateDesc = string.Format("系统任务-->积分状态更改为{0}", bonusStatus.Description());
                        break;
                    case 2:
                        orderLog.PayStateNew = payStatus;
                        orderLog.PayCenterOrderID = payCenterOrderID;
                        if (payStatus == PromotionPayState.PaySuccess)
                        {
                            if (isMultiSession)
                            {
                                var _strFormat = string.Format("系统任务-->合单单号为:{0}的订单金额支付成功", order.OrderNo);
                                orderLog.OperateDesc = _strFormat;
                            }
                            else
                            {
                                var _strFormat = string.Format("系统任务-->订单号为:{0}的订单金额支付成功", order.OrderNo);
                                orderLog.OperateDesc = _strFormat;
                            }
                        }
                        else
                        {
                            orderLog.OperateDesc = string.Format("系统任务-->订单号{0}的订单,支付状态更改为{1}", order.OrderNo, payStatus.Description());
                        }
                        break;
                    case 3:
                        orderLog.OperateDesc = "系统任务-->发券成功";
                        break;
                    case 4:
                        orderLog.OrderStatusNew = orderStatus;
                        orderLog.OperateDesc = string.Format("系统任务-->订单号{0}的订单,订单状态更改为{1}", order.OrderNo, orderStatus.Description());
                        break;
                    case 5:
                        break;
                    case 6:
                        orderLog.OrderStatusNew = orderStatus;
                        orderLog.OperateDesc = string.Format("系统任务-->订单号{0}的订单发券成功,订单状态更改为交易成功", order.OrderNo);
                        break;
                }
            }
            catch
            {

            }
            return orderLog;
        }
        #endregion


        #region 查询订单列表
        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="searchType">(0:全部；1:待审核；2:报名成功；3:报名失败；4:待支付)</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetOrderList(long mallId, long userId, int searchType, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.MallID), mallId) & Filter.Eq(nameof(PromotionOrder.UserID), userId);
            switch (searchType)
            {
                case 1:
                    filter = Filter.And(filter ,
                         Filter.Or(
                                Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.UnAudited),
                                Filter.Eq(nameof(PromotionOrder.RefundStatus), PromotionRefundStatus.RefundAudit
                                )
                             )
                         );
                    //待审核里面必须是已支付的
                    var filterOr = Filter.Or(Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed), Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.SubmitSuccess));
                    filter = Filter.And(filter,filterOr);                    
                    break;
                case 2:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignSuccess);
                    break;
                case 3:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile);
                    //报名记录报名失败的里面不包含订单关闭的
                    filter = filter & Filter.Ne(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Expired);
                    break;
                case 4:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                    break;
            }
            filter = Filter.And(filter, Filter.Ne(x => x.IsShow, 2));// 父类订单拆单后不展示
            var sort = Sort.Descending(nameof(PromotionOrder.UpdateTime));
            var _skip = (pageIndex - 1) * pageSize;
            if (searchType == 0)
            {
                #region 查询所有
                //首先查询出待支付
                var waittingFilter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                var waittingList = await base.GetListAsync(filter: waittingFilter, sort: sort, skip: _skip, limit: pageSize);
                if (waittingList==null || waittingList.Count < pageSize)
                {
                    //待支付记录数Count
                    var wattingCount = await base.CountAsync(filter: waittingFilter);
                    //查询非待支付数量
                    var limitCount = pageSize - (waittingList == null ? 0 : waittingList.Count);
                    int skipCount = (int)((pageIndex - 1) * pageSize - wattingCount);
                    if (skipCount < 0) { skipCount = 0; }
                    //再查询非待支付Filter
                    var notWaittingFilter = filter & Filter.Ne(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                    var notWaittingList = await base.GetListAsync(filter: notWaittingFilter, sort: sort, limit: limitCount, skip: skipCount);
                    if(notWaittingList!=null && notWaittingList.Count > 0)
                    {
                        waittingList.AddRange(notWaittingList);
                    }
                    return waittingList;
                }
                else
                {
                    return waittingList;
                }
                #endregion
            }
            else
            {
                return await base.GetListAsync(filter: filter, sort: sort, skip: _skip, limit: pageSize);
            }

        }

        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="searchType">(0:全部；1:待审核[报名待审核、退款待审核]；2:报名成功；3:报名失败；4:待支付)</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetOrderListV2(long mallId, long userId, int searchType, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.MallID), mallId) & Filter.Eq(nameof(PromotionOrder.UserID), userId);
            switch (searchType)
            {
                case 1:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.UnAudited);
                    //待审核里面必须是已支付的
                    var filterOr = Filter.Or(Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed), Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.SubmitSuccess));
                    filter = Filter.And(filter, filterOr);
                    // 增加退款待审核
                    var refundFilter = Filter.And(
                                              Filter.Eq(x => x.MallID, mallId),
                                              Filter.Eq(x => x.UserID, userId),
                                              Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                                              Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditSuccess),
                                              Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                        );
                    filter = Filter.Or(filter, refundFilter);
                    break;
                case 2:
                    filter = Filter.And(filter,
                                        Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                                        Filter.Ne(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                                       );
                    break;
                case 3:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile);
                    //报名记录报名失败的里面不包含订单关闭的
                    //filter = filter & Filter.Ne(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Expired);
                    break;
                case 4:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                    break;
            }
            filter = Filter.And(filter, Filter.Ne(x => x.IsShow, 2));// 父类订单拆单后不展示
            var sort = Sort.Descending(nameof(PromotionOrder.UpdateTime));
            var _skip = (pageIndex - 1) * pageSize;
            if (searchType == 0)
            {
                #region 查询所有
                //首先查询出待支付
                var waittingFilter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                var waittingList = await base.GetListAsync(filter: waittingFilter, sort: sort, skip: _skip, limit: pageSize);
                if (waittingList == null || waittingList.Count < pageSize)
                {
                    //待支付记录数Count
                    var wattingCount = await base.CountAsync(filter: waittingFilter);
                    //查询非待支付数量
                    var limitCount = pageSize - (waittingList == null ? 0 : waittingList.Count);
                    int skipCount = (int)((pageIndex - 1) * pageSize - wattingCount);
                    if (skipCount < 0) { skipCount = 0; }
                    //再查询非待支付Filter
                    var notWaittingFilter = filter & Filter.Ne(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                    var notWaittingList = await base.GetListAsync(filter: notWaittingFilter, sort: sort, limit: limitCount, skip: skipCount);
                    if (notWaittingList != null && notWaittingList.Count > 0)
                    {
                        waittingList.AddRange(notWaittingList);
                    }
                    return waittingList;
                }
                else
                {
                    return waittingList;
                }
                #endregion
            }
            else
            {
                return await base.GetListAsync(filter: filter, sort: sort, skip: _skip, limit: pageSize);
            }

        }

        /// <summary>
        /// 查询香港置地报名记录；活动记录只包含近三年的活动场次，即将开始包含未来场次
        /// </summary>
        public async Task<List<PromotionOrder>> GetXGZDOrderList(long mallId, long userId, int dataType,
            int searchType, int orderField, int pageIndex, int pageSize, DateTime nowTime,
            Func<List<PromotionOrder>, Task>? resolveMissingTime = null)
        {
            var threeYearsAgo = nowTime.AddYears(-3);
            var baseFilter = Filter.Eq(x => x.MallID, mallId)
                         & Filter.Eq(x => x.UserID, userId)
                         & Filter.Ne(x => x.IsShow, 2);

            var refundedFilter = Filter.Or(
                Filter.Eq(x => x.PayStatus, PromotionPayState.RefundSuccess),
                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.Refunded));
            var canceledFilter = Filter.Or(
                Filter.Eq(x => x.PayStatus, PromotionPayState.IsCancel),
                Filter.Eq(x => x.IsNotPayToCancel, true),
                Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.Expired),
                Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignFaile));
            var activeFilter = Filter.And(
                Filter.Ne(x => x.PayStatus, PromotionPayState.RefundSuccess),
                Filter.Ne(x => x.PayStatus, PromotionPayState.IsCancel),
                Filter.Ne(x => x.RefundStatus, PromotionRefundStatus.Refunded),
                Filter.Ne(x => x.OrderStatus, PromotionOrderStatus.Expired),
                Filter.Ne(x => x.SignStatus, PromotionSignStatus.SignFaile));

            var filter = dataType == 1
                ? Filter.And(activeFilter, Filter.Gte(x => x.ActivitySessionStartTime, nowTime))
                : Filter.Or(Filter.Lt(x => x.ActivitySessionStartTime, nowTime), canceledFilter, refundedFilter);
            var statusFilter = Filter.Empty;
            switch (searchType)
            {
                case 1:
                    statusFilter = Filter.And(statusFilter, Filter.Eq(x => x.PayStatus, PromotionPayState.Watting));
                    break;
                case 2:
                    var signAuditFilter = Filter.And(
                        Filter.Eq(x => x.SignStatus, PromotionSignStatus.UnAudited),
                        Filter.Or(
                            Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.Payed),
                            Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.SubmitSuccess)));
                    var refundAuditFilter = Filter.And(
                        Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                        Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditSuccess),
                        Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit));
                    statusFilter = Filter.And(statusFilter, Filter.Or(signAuditFilter, refundAuditFilter));
                    break;
                case 3:
                    statusFilter = Filter.And(statusFilter,
                        Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                        Filter.Ne(x => x.RefundStatus, PromotionRefundStatus.RefundAudit),
                        activeFilter);
                    break;
                case 4:
                    statusFilter = Filter.And(statusFilter, canceledFilter,
                        Filter.Ne(x => x.PayStatus, PromotionPayState.RefundSuccess),
                        Filter.Ne(x => x.RefundStatus, PromotionRefundStatus.Refunded));
                    break;
                case 5:
                    statusFilter = Filter.And(statusFilter, refundedFilter);
                    break;
            }

            var timeSort = orderField == 2 || (orderField == 1 && dataType == 1)
                ? Sort.Ascending(x => x.ActivitySessionStartTime)
                : Sort.Descending(x => x.ActivitySessionStartTime);
            var sort = Sort.Combine(timeSort, Sort.Descending(x => x.ID));
            var queryFilter = Filter.And(baseFilter, statusFilter, filter,
                Filter.Gte(x => x.ActivitySessionStartTime, threeYearsAgo));
            var missingOrders = new List<PromotionOrder>();
            if (resolveMissingTime != null)
            {
                // null 同时匹配缺字段记录；只查询当前商场、用户和状态匹配的可展示订单。
                missingOrders = await base.GetListAsync(filter: Filter.And(baseFilter, statusFilter,
                    Filter.Eq(x => x.ActivitySessionStartTime, null)));
                if (missingOrders.Count > 0)
                {
                    await resolveMissingTime(missingOrders);
                    missingOrders = missingOrders.Where(order => MatchesXGZDTime(order, dataType, threeYearsAgo, nowTime)).ToList();
                }
            }
            if (missingOrders.Count == 0)
                return await base.GetListAsync(filter: queryFilter, sort: sort,
                    skip: (pageIndex - 1) * pageSize, limit: pageSize);

            // 两部分合并后再分页，避免缺字段记录插入后漏项或跨页重复。
            var orders = await base.GetListAsync(filter: queryFilter, sort: sort, limit: checked(pageIndex * pageSize));
            orders.AddRange(missingOrders);
            return OrderXGZDPage(orders, dataType, orderField, pageIndex, pageSize);
        }

        internal static bool MatchesXGZDTime(PromotionOrder order, int dataType, DateTime threeYearsAgo, DateTime nowTime)
        {
            if (!order.ActivitySessionStartTime.HasValue || order.ActivitySessionStartTime.Value < threeYearsAgo)
                return false;
            var refunded = order.PayStatus == PromotionPayState.RefundSuccess
                || order.RefundStatus == PromotionRefundStatus.Refunded;
            var canceled = order.PayStatus == PromotionPayState.IsCancel || order.IsNotPayToCancel
                || order.OrderStatus == PromotionOrderStatus.Expired || order.SignStatus == PromotionSignStatus.SignFaile;
            if (dataType == 2)
                return order.ActivitySessionStartTime.Value < nowTime || canceled || refunded;
            // 与原 activeFilter 保持一致（原规则不以 IsNotPayToCancel 单独排除即将开始）。
            return !refunded && order.PayStatus != PromotionPayState.IsCancel
                && order.OrderStatus != PromotionOrderStatus.Expired && order.SignStatus != PromotionSignStatus.SignFaile
                && order.ActivitySessionStartTime.Value >= nowTime;
        }

        internal static List<PromotionOrder> OrderXGZDPage(List<PromotionOrder> orders, int dataType,
            int orderField, int pageIndex, int pageSize)
        {
            var sorted = orderField == 2 || (orderField == 1 && dataType == 1)
                ? orders.OrderBy(x => x.ActivitySessionStartTime)
                : orders.OrderByDescending(x => x.ActivitySessionStartTime);
            return sorted.ThenByDescending(x => x.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        }
        #endregion

        #region 查询订单
        /// <summary>
        /// 根据ID查询订单
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public Task<PromotionOrder> GetOrderByID(long id)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            return base.GetAsync(filter: filter);
        }

        #endregion

        #region 把订单状态更改为已支付
        /// <summary>
        /// 把订单状态更改为已支付
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <returns></returns>
        public async Task ModifyOrderStatus(long id)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID),id);
            var update = Update.Set(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed);
            await base.UpdateOneAsync(filter: filter, update: update);
        }

        #endregion

        #region 支付回调
        public async Task<PromotionOrder> ModifyOrderStatusByRunStatus(long id)
        {
            var filter = Filter.And(Filter.Eq(nameof(PromotionOrder.ID), id), 
                                    Filter.Eq(nameof(PromotionOrder.RunStatus), 0),
                                    Filter.Ne(nameof(PromotionOrder.PayStatus), PromotionPayState.IsCancel));
            var update = Update.Set(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed);
            var findEn= await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn ;
        }
        #endregion

        #region 根据条件查询订单
        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionid">活动ID</param>
        /// <param name="sessionid">场次ID</param>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        public async Task<PromotionOrder> GetOrderBySomeID(long mallId,long promotionid,long sessionid,long userid)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.MallID),mallId) & Filter.Eq(nameof(PromotionOrder.PromotionID),promotionid)
                         & Filter.Eq(nameof(PromotionOrder.SessionID),sessionid) & Filter.Eq(nameof(PromotionOrder.UserID),userid);
            var sort = Sort.Descending(nameof(PromotionOrder.CreateTime));
            return await base.GetAsync(filter: filter, sort: sort);
        }

        #endregion


        #region 订单执行状态修改
        /// <summary>
        /// 订单执行状态修改
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="oldOrderStatus">当前订单状态</param>
        /// <returns></returns>
        public async Task<bool> OrderRunStatusChange(long id, PromotionPayState orderStatus)
        {
            var filter = Filter.And(Filter.Eq(nameof(PromotionOrder.ID), id),
                                    Filter.Eq(nameof(PromotionOrder.PayStatus), orderStatus),
                                    Filter.Eq(nameof(PromotionOrder.RunStatus), 0));
            var update = Update.Set(nameof(PromotionOrder.RunStatus), 1)
                               .Set(nameof(PromotionOrder.PayStatus), PromotionPayState.IsCancel)
                               .Set(nameof(PromotionOrder.IsNotPayToCancel), true);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return (findEn != null);
        }
        #endregion

        #region 已支付待审核订单执行状态修改
        /// <summary>
        /// 已支付待审核订单执行状态修改
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="oldOrderStatus">当前订单状态</param>
        /// <returns></returns>
        public async Task<bool> OrderRunStatusChange(long id)
        {
            var filter = Filter.And(Filter.Eq(nameof(PromotionOrder.ID), id),                                    
                                    Filter.Or(Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed),
                                    Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.SubmitSuccess)),
                                    Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.UnAudited),
                                    Filter.Eq(nameof(PromotionOrder.RunStatus), 0));
            var update = Update.Set(nameof(PromotionOrder.RunStatus), 1)
                               .Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile)
                               .Set(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.AuditFaile)
                               .Set(nameof(PromotionOrder.IsUnAuditedToCancel), true);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return (findEn != null);
        }
        #endregion


        #region V3 支持单用户多场次多人次报名

        #region 更改父类订单状态 改为隐藏
        /// <summary>
        /// 更改父类订单状态 改为隐藏
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public async Task ParentOrderHide(long orderId)
        {
            var filter = Filter.Eq(x => x.ID,orderId);
            var update = Update.Set(x => x.IsShow,2);
            await base.UpdateOneAsync(filter: filter, update: update);
        }

        #endregion

        #region 更改报名状态
        /// <summary>
        /// 更改报名状态
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="signStatus">报名状态</param>
        /// <returns></returns>
        public async Task UpdateSignStatus(long orderId, PromotionSignStatus signStatus)
        {
            var filter = Filter.Eq(x => x.ID , orderId);
            var update = Update.Set(x => x.SignStatus,signStatus);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 查询订单最新数据
        public async Task<PromotionOrder> GetOrder(long orderID)
        {
            var filter = Filter.Eq(x => x.ID,orderID);
            var update = Update.Set(x => x.Desc, $"{orderID}");
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        public async Task<PromotionOrder> GetOrderByOrderNo(string orderNo)
        {
            var filter = Filter.Eq(x => x.OrderNo, orderNo);
            var update = Update.Set(x => x.Desc, "");
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 根据父类订单查询已退订的子订单数量
        /// </summary>
        /// <param name="parentOrderNo">父订单号</param>
        /// <returns></returns>
        public async Task<long> GetResetOrderCount(string parentOrderNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ParentOrderNo, parentOrderNo),
                                Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignFaile),
                                Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditFaile)
                );
            return await base.CountAsync(filter: filter,readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #endregion

        #region 接入优惠核心

        #region 通过父类订单查询子订单数据
        public async Task<List<PromotionOrder>> GetPromotionOrderList(string parentOrderNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ParentOrderNo, parentOrderNo),
                                Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignFaile),
                                Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditFaile)
                );
            var projection = Projection.Include(x => x.OrderStatus)
                                       .Include(x => x.SignStatus)
                                       .Include(x => x.ParentOrderNo);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #endregion

        #region 有 UserID 以及 PromotionID的索引，所以直接通过UserID+PromotionID查询
        /// <summary>
        /// 查询活动订单
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetOrderListByUIDPID(long userId,long promotionID)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.UserID,userId),
                         Filter.Eq(x => x.PromotionID,promotionID),
                         Filter.Eq(x => x.IsParentOrder,0),
                         Filter.Eq(x => x.IsShow,1)
                );
            var projection = Projection.Include(x => x.ID);
            return await base.GetListAsync(filter: filter, projection: projection,sort:Sort.Descending(x => x.ID));
        }
        #endregion

        #region 获取订单数据
        /// <summary>
        /// 获取订单数据
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="activityId">活动ID</param>
        /// <returns></returns>
        public Task<PromotionOrder> GetOrderData(long orderId,long activityId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.PromotionID,activityId)
                );
            var projection = Projection.Include(x => x.SessionID)
                                       .Include(x => x.OrderStatus)
                                       .Include(x => x.ID)
                                       .Include(x => x.RefundStatus)
                                       .Include(x => x.OrderNo)
                                       .Include(x => x.PayCenterOrderID)
                                       .Include(x => x.PromotionID)
                                       .Include(x => x.SignID)
                                       .Include(x => x.OrderNo)
                                       .Include(x => x.UserID)
                                       .Include(x => x.UserName)
                                       .Include(x => x.Mobile)
                                       .Include(x => x.Bonus)
                                       .Include(x => x.IsSupportRefund)
                                       .Include(x => x.IsNeedFee)
                                       .Include(x => x.IsAudit)
                                       .Include(x => x.NoPassTime)
                                       .Include(x => x.Amount)
                                       .Include(x => x.Version)
                                       .Include(x => x.IsAutoPassAudit)
                                       .Include(x => x.AutoAuditEndTime)
                                       .Include(x => x.IsEmpower)
                                       .Include(x => x.IsUseDiscount)
                                       .Include(x => x.ActualPayAmount)
                                       .Include(x => x.PayType)
                                       .Include(x => x.IsMerchantCreation)
                                       .Include(x => x.ShopName)
                                       .Include(x => x.ShopID)
                                       .Include(x => x.MallName)
                                       ;
            return base.GetAsync(filter: filter);
        }
        #endregion

        #region 把待退款状态改为排队中
        /// <summary>
        /// 把待退款状态改为排队中
        /// </summary>
        /// <param name="orderId">订单状态</param>
        /// <returns></returns>
        public async Task<PromotionOrder> ModifyRefundStatus(long orderId, string refundTaskNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.NotRefund)
                );
            var update = Update.Set(x => x.RefundStatus, PromotionRefundStatus.Refunding)
                               .Set(x => x.RefundTaskNo, refundTaskNo)
                               .Set(x => x.RefundApplyTime, DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 把待退款状态改为待审核
        /// <summary>
        /// 把待退款状态改为待审核
        /// </summary>
        /// <param name="orderId">订单状态</param>
        /// <returns></returns>
        public async Task<PromotionOrder> ModifyRefundAuditStatus(long orderId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.NotRefund)
                );
            var update = Update.Set(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                               .Set(x => x.RefundApplyTime, DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 把待审核状态改为未退款
        /// <summary>
        /// 把待审核状态改为未退款
        /// </summary>
        /// <param name="orderId">订单状态</param>
        /// <returns></returns>
        public async Task<PromotionOrder> ModifyAuditRefundStatus(long orderId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                );
            var update = Update.Set(x => x.RefundStatus, PromotionRefundStatus.NotRefund);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 定制查询订单列表
        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="activityIdList">活动ID集合</param>
        /// <param name="userId">用户ID</param>
        /// <param name="searchType">(0:全部；1:待审核[报名待审核、退款待审核]；2:报名成功；3:报名失败；4:待支付)</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetOrderListDZ(long mallId,List<long> activityIdList, long userId, int searchType, 
                                                               List<long> signIdList = null, int pageIndex=1, int pageSize=10)
        {
            var filter = Filter.And(
                                Filter.In(x => x.PromotionID, activityIdList),
                                Filter.Eq(nameof(PromotionOrder.MallID), mallId),
                                Filter.Eq(nameof(PromotionOrder.UserID), userId)
                );
            if (signIdList != null && signIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.In(x => x.SignID, signIdList)
                    );
            }
            switch (searchType)
            {
                case 1:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.UnAudited);
                    //待审核里面必须是已支付的
                    var filterOr = Filter.Or(Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed), Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.SubmitSuccess));
                    filter = Filter.And(filter, filterOr);
                    // 增加退款待审核
                    var refundFilter = Filter.And(
                                              Filter.Eq(x => x.MallID, mallId),
                                              Filter.Eq(x => x.UserID, userId),
                                              Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                                              Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditSuccess),
                                              Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                        );
                    filter = Filter.Or(filter, refundFilter);
                    break;
                case 2:
                    filter = Filter.And(filter,
                                        Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                                        Filter.Ne(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                                       );
                    break;
                case 3:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile);
                    //报名记录报名失败的里面不包含订单关闭的
                    //filter = filter & Filter.Ne(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Expired);
                    break;
                case 4:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                    break;
            }
            filter = Filter.And(filter, Filter.Ne(x => x.IsShow, 2));// 父类订单拆单后不展示
            var sort = Sort.Descending(nameof(PromotionOrder.UpdateTime));
            var _skip = (pageIndex - 1) * pageSize;
            if (searchType == 0)
            {
                #region 查询所有
                //首先查询出待支付
                var waittingFilter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                var waittingList = await base.GetListAsync(filter: waittingFilter, sort: sort, skip: _skip, limit: pageSize);
                if (waittingList == null || waittingList.Count < pageSize)
                {
                    //待支付记录数Count
                    var wattingCount = await base.CountAsync(filter: waittingFilter);
                    //查询非待支付数量
                    var limitCount = pageSize - (waittingList == null ? 0 : waittingList.Count);
                    int skipCount = (int)((pageIndex - 1) * pageSize - wattingCount);
                    if (skipCount < 0) { skipCount = 0; }
                    //再查询非待支付Filter
                    var notWaittingFilter = filter & Filter.Ne(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting);
                    var notWaittingList = await base.GetListAsync(filter: notWaittingFilter, sort: sort, limit: limitCount, skip: skipCount);
                    if (notWaittingList != null && notWaittingList.Count > 0)
                    {
                        waittingList.AddRange(notWaittingList);
                    }
                    return waittingList;
                }
                else
                {
                    return waittingList;
                }
                #endregion
            }
            else
            {
                return await base.GetListAsync(filter: filter, sort: sort, skip: _skip, limit: pageSize);
            }

        }
        #endregion

        #region 查询开票订单数据
        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="orderIdList">已开票成功的ID集合</param>
        /// <param name="searchType">(0:全部；1:退款待审核；2:报名成功；</param>
        /// <param name="pageSize">每页数据</param>
        /// <param name="pageID">每页最小ID</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetBillingOrderList(long mallId, long userId,List<long> orderIdList, int searchType, int pageSize,long pageID)
        {
            var filter = Filter.And(
                                Filter.Eq(nameof(PromotionOrder.MallID), mallId),
                                Filter.Eq(nameof(PromotionOrder.UserID), userId),
                                Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                                Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditSuccess),
                                Filter.Eq(x => x.PayStatus, PromotionPayState.PaySuccess),
                                Filter.Or(
                                       Filter.Eq(x => x.PayType, PromotionPayType.AllMoney),
                                       Filter.Eq(x => x.PayType, PromotionPayType.Mixed)
                                        )
                                );

            if (orderIdList!=null && orderIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                 Filter.Nin(x => x.ID, orderIdList)
                    );
            }
            switch (searchType)
            {
                case 1:
                    // 退款待审核
                    filter = Filter.And(filter, Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit));
                    break;
                case 2:
                    // 不支持退款的、支持退款且支付时间超过15天了  -- 20240304经与产品确认改为核销即可开票
                    /*var filter1 = Filter.Or(
                                         Filter.And(
                                            Filter.Eq(x => x.IsSupportRefund, false),
                                            Filter.Eq(x => x.IsAutoExpiredRefund, false)
                                             ),                                         
                                         Filter.And(
                                                Filter.Eq(x => x.IsSupportRefund, true),
                                                Filter.Lte(x => x.PayTime, DateTime.Now.AddDays(-15))
                                             ),
                                         Filter.And(
                                                Filter.Eq(x => x.IsAutoExpiredRefund, true),
                                                Filter.Lt(x => x.AutoExpiredTime, DateTime.Now)
                                             )
                        );*/
                    // 不支持退款的 都可以开票，支持退款的 核销可开票   --20240304经与产品确认改为核销即可开票
                    var filter2 = Filter.Or(
                                         Filter.And(
                                                Filter.Eq(x => x.IsSupportRefund, false),
                                                Filter.Eq(x => x.IsAutoExpiredRefund, false)
                                             ),
                                         Filter.And(
                                                //Filter.Eq(x => x.IsSupportRefund, true),
                                                Filter.Where(x => x.IsSupportRefund || x.IsAutoExpiredRefund),
                                                Filter.Eq(x => x.IsConsumed, true)
                                             )
                        );
                    // 报名成功
                    filter = Filter.And(filter,
                                        Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.NotRefund),
                                       //filter1   -- 20240304经与产品确认改为核销即可开票
                                        filter2 //  -- 20240304经与产品确认改为核销即可开票
                                       );

                    break;
                default: //20250227 从默认查询活动不支持退款调整为 查询可开票列表
                    /*filter = Filter.And(filter,
                                       Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignSuccess),
                                       Filter.Eq(x => x.IsAutoExpiredRefund, false)*/

                   var filter3 = Filter.Or(
                                        Filter.And(
                                               Filter.Eq(x => x.IsSupportRefund, false),
                                               Filter.Eq(x => x.IsAutoExpiredRefund, false)
                                            ),
                                        Filter.And(
                                               //Filter.Eq(x => x.IsSupportRefund, true),
                                               Filter.Where(x => x.IsSupportRefund || x.IsAutoExpiredRefund),
                                               Filter.Eq(x => x.IsConsumed, true)
                                            )
                       );
                    // 报名成功
                    filter = Filter.And(filter,
                                        Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.NotRefund),
                                        //filter1   -- 20240304经与产品确认改为核销即可开票
                                        filter3 //  -- 20240304经与产品确认改为核销即可开票
                                       );
                    break;
            }
            filter = Filter.And(filter, Filter.Ne(x => x.IsShow, 2));// 父类订单拆单后不展示

            if(pageID > 0)
            {
                filter =Filter.And(filter, Filter.Lt(x => x.ID, pageID));
            }

            var sort = Sort.Descending(nameof(PromotionOrder.ID));

            return await base.GetListAsync(filter: filter, sort: sort,  limit: pageSize);
        }
        #endregion

        #region 查询开票的订单数据
        /// <summary>
        /// 查询开票的订单数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderIdList">订单ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetBillingToOrderList(long mallID,List<long> orderIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.ID, orderIdList)
                               );
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.PayStatus)
                                       .Include(x => x.SignStatus)
                                       .Include(x => x.Amount)
                                       .Include(x => x.OrderNo)
                                       .Include(x => x.PayCenterOrderID)
                                       .Include(x => x.PayType)
                                       .Include(x => x.IsSupportRefund)
                                       .Include(x => x.IsConsumed)
                                       .Include(x => x.IsAutoExpiredRefund)
                                       .Include(x => x.RefundStatus)
                                       
                                       ; 
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 修改身份信息,场次信息
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="sessionID"></param>
        /// <param name="realName"></param>
        /// <param name="idCard"></param>
        /// <returns></returns>
        public async Task ModifyRealName(long id,long sessionID,string realName,String idCard)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.SessionID, sessionID)
                               .Set(x => x.RealName, realName)
                               .Set(x => x.IDCard, idCard);
            await base.UpdateOneAsync(filter, update);
        }

        public async Task ModifySessionID(long id,long sessionID)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.SessionID, sessionID);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 记录取消券次数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public async Task CancelCoupon(long id,int quantity = 1)
        {
            var filter = Filter.Eq(x => x.ID, id);
            if(quantity < 0)
            {
                filter = Filter.And(filter, Filter.Gte(x => x.CancelQuantity, -quantity));
            }
            var update = Update.Inc(x => x.CancelQuantity, quantity);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改使用优惠
        /// <summary>
        /// 修改使用优惠
        /// </summary>
        /// <param name="id"></param>
        /// <param name="orderRecord"></param>
        /// <param name="rightsID"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        public async Task ModifyActivityConfig(long id,string orderRecord, string rightsID,decimal amount)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.OrderRightsID, rightsID)
                               .Set(x => x.BenefitAmout, amount)
                               .Set(x => x.OrderRecord, orderRecord);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 回滚优惠核心使用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task RollBackModifyActivityConfig(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.OrderRightsID, "")
                               .Set(x => x.BenefitAmout, 0)
                               .Set(x => x.OrderRecord, "");
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 全额优惠后更改支付状态
        /// <summary>
        /// 全额优惠后更改支付状态
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<PromotionOrder> ModifyPayStatus(long orderID)
        {
            var filter = Filter.Eq(x => x.ID, orderID);
            var update = Update.Set(x => x.PayStatus, PromotionPayState.PaySuccess)                
                               .Set(x => x.ActualPayAmount,0)
                               .Set(x => x.OrderStatus, PromotionOrderStatus.Payed);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        public async Task Revise()
        {
            var filter = Filter.And(
                 Filter.Eq(x => x.ID, 5629547),
                 Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.Payed)
                );
            var update = Update.Set(x => x.OrderStatus, PromotionOrderStatus.AuditSuccess)
                               .Set(x => x.CouponStatus, PromotionCouponStatus.SendSuccess)
                               .Set(x => x.SignStatus, PromotionSignStatus.SignSuccess);
            await base.FindOneAndUpdateAsync(filter, update);
        }

        #region 根据订单号查询数量
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentOrderNo"></param>
        /// <returns></returns>
        public async Task<int> GetOrderItemCountByParentNo(string parentOrderNo)
        {
            var filter = Filter.Eq(x => x.OrderNo, parentOrderNo);
            var projection = Projection.Include(x => x.SignIDList);
            var orderEn = await base.GetAsync(filter:filter,projection:projection);
            if(orderEn != null && orderEn.SignIDList != null)
            {
                return orderEn.SignIDList.Count;
            }
            return 0;
        }
        #endregion

        #region 根据活动ID与报名ID查询数据
        public async Task<List<PromotionOrder>> GetOrdersBySigns(long actID,List<long> signIDList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.In(x => x.SignID, signIDList)
                );
            var projection = Projection.Include(x => x.SessionID)
                                       .Include(x => x.UserID)
                                       .Include(x => x.ID);
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        public async Task UpdateRefundRejection(long orderId)
        {
            var filter = Filter.Eq( x=> x.ID,orderId);
            var update = Update.Set(x => x.IsRefundRejection, false).Set(x => x.RefundReason, "");
            await base.UpdateOneAsync(filter: filter, update: update);
        }


        /// <summary>
        /// 获取报名数量
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="actID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetUserSignOrderList(long userID,long actID,DateTime startTime,DateTime endTime)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID,userID),
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.Gte(x => x.CreateTime,startTime),
                                Filter.Lt(x => x.CreateTime,endTime),
                                Filter.Eq(x => x.IsShow,1),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.NotRefund)
                );
            var projection = Projection.Include(x => x.SessionID);
            return await GetListAsync(filter: filter, projection: projection);
        }
        /// <summary>
        /// 判断身份证号是否存在
        /// </summary>
        /// <param name="idcard"></param>
        /// <param name="actId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<PromotionOrder> UserIdentityIsExists(string idcard,long actId,long mallId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.IDCard, idcard),
                                Filter.Eq(x => x.PromotionID, actId),
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.And(
                                      Filter.Ne(x => x.OrderStatus, PromotionOrderStatus.Expired),
                                      Filter.Ne(x => x.OrderStatus, PromotionOrderStatus.AuditFaile)
                                    )
                );
            return await GetAsync(filter);
        }

		/// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetUserOrderListByDay(long userID, long actID,List<int> sessionDays)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID,userID),
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.In(x => x.SessionDay, sessionDays),
                                Filter.Eq(x => x.IsShow,1),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.NotRefund)
                );
            var projection = Projection.Include(x => x.SessionID)
                                       .Include(x => x.SessionDay);
            return await GetListAsync(filter: filter, projection: projection);
        }


    }
}
