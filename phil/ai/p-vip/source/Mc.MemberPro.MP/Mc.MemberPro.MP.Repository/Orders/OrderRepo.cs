using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    public class OrderRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<Order, long>
    {
        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="closedOrderStatus">true将查询两种关闭状态的数据（用户关闭以及系统关闭）</param>
        /// <returns></returns>
        public Task<List<Order>> GetList(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startCreateTime, DateTime? endCreateTime, OrderStatus? orderStatus, BuyTheWayType? buyTheWayType, MemberPlusOperateType? memberPlusOperateType
            , RefundState refundState, AuditState auditState, int? status, bool closedOrderStatus = false,
            string sf = "_id", string sd = "desc", string orderNo = null, long skuID = 0, long cardLevelID = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, userID, keyword, startExpireTime, endExpireTime, startCreateTime, endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, closedOrderStatus, orderNo, skuID, cardLevelID);

            SortDefinition<Order> sort = null;
            sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        /// <summary>
        /// 获取订单列表数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardNo"></param>
        /// <param name="userID"></param>
        /// <param name="keyword"></param>
        /// <param name="startExpireTime"></param>
        /// <param name="endExpireTime"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <param name="orderStatus"></param>
        /// <param name="buyTheWayType"></param>
        /// <param name="memberPlusOperateType"></param>
        /// <param name="refundState"></param>
        /// <param name="auditState"></param>
        /// <param name="status"></param>
        /// <param name="closedOrderStatus"></param>
        /// <returns></returns>
        public Task<long> GetCount(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startCreateTime, DateTime? endCreateTime, OrderStatus? orderStatus, BuyTheWayType? buyTheWayType, MemberPlusOperateType? memberPlusOperateType
            , RefundState refundState, AuditState auditState, int? status, bool closedOrderStatus = false, string orderNo = null, long skuID = 0, long cardLevelID = 0)
        {
            var filter = GetListFilter(mallID, userID, keyword, startExpireTime, endExpireTime, startCreateTime, endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, closedOrderStatus, orderNo, skuID, cardLevelID);
            return CountAsync(filter);
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardNo"></param>
        /// <param name="userID"></param>
        /// <param name="keyword"></param>
        /// <param name="startExpireTime"></param>
        /// <param name="endExpireTime"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <param name="orderStatus"></param>
        /// <param name="buyTheWayType"></param>
        /// <param name="memberPlusOperateType"></param>
        /// <param name="refundState"></param>
        /// <param name="auditState"></param>
        /// <param name="status"></param>
        /// <param name="closedOrderStatus"></param>
        /// <returns></returns>
        FilterDefinition<Order> GetListFilter(long mallID, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startCreateTime, DateTime? endCreateTime, OrderStatus? orderStatus, BuyTheWayType? buyTheWayType, MemberPlusOperateType? memberPlusOperateType
            , RefundState refundState, AuditState auditState, int? status, bool closedOrderStatus = false, string orderNo = null, long skuID = 0, long cardLevelID = 0)
        {
            var filterList = new List<FilterDefinition<Order>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            filterList.Add(Filter.Eq(x => x.Del, false));
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            filterList.Add(Filter.Eq(x => x.OrderProcessStatus, OrderProcessStatus.Processed | OrderProcessStatus.Succes));

            //前面单独换UserID来查
            //if (!string.IsNullOrEmpty(cardNo))
            //{
            //    filterList.Add(Filter.Eq(x => x.CardNo, cardNo));
            //}
            if (!string.IsNullOrEmpty(userID))
            {
                int ID = 0;

                int.TryParse(userID, out ID);

                filterList.Add(Filter.Eq(x => x.UserID, ID));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                //前面单独换UserID来查
                //filterList.Add(Filter.Or(Filter.Eq(x => x.RealName, keyword), Filter.Eq(x => x.Mobile, keyword), Filter.Eq(x => x.IDNumber, keyword)));
                filterList.Add(Filter.Or(Filter.Eq(x => x.RealName, keyword), Filter.Eq(x => x.IDNumber, keyword)));
            }

            if (startExpireTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ExpireTime, startExpireTime.Value));
            }
            if (endExpireTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ExpireTime, endExpireTime.Value));
            }

            if (startCreateTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, startCreateTime.Value));
            }
            if (endCreateTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, endCreateTime.Value));
            }

            if (orderStatus.HasValue)
            {
                if (!closedOrderStatus)
                {
                    filterList.Add(Filter.Eq(x => x.OrderStatus, orderStatus.Value));
                }
                else
                {
                    filterList.Add(Filter.Or(Filter.Eq(x => x.OrderStatus, OrderStatus.User_Close), Filter.Eq(x => x.OrderStatus, OrderStatus.System_Close)));
                }
            }
            if (buyTheWayType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.BuyTheWayType, buyTheWayType.Value));
            }
            if (memberPlusOperateType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.OperateType, memberPlusOperateType.Value));
            }

            if (refundState > 0)
            {
                filterList.Add(Filter.Where(x => x.RefundState == refundState));
            }
            if (auditState > 0)
            {
                filterList.Add(Filter.Where(x => x.AuditState == auditState));
            }

            if (!string.IsNullOrWhiteSpace(orderNo))
            {
                filterList.Add(Filter.Where(x => x.OrderNo == orderNo));
            }
            if (skuID > 0)
            {
                filterList.Add(Filter.Where(x => x.SkuID == skuID));
            }
            if (cardLevelID > 0 || cardLevelID == -1)
            {
                filterList.Add(Filter.Where(x => x.CardLevelID == cardLevelID));
            }


            return Filter.And(filterList);
        }

        #region 获取指定付费会员的订单列表
        /// <summary>
        /// 获取指定付费会员的已支付的订单列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public Task<List<Order>> GetPaydAndInvalidListByUserID(long mallID, long userID)
        {
            List<OrderStatus> orderStatusList = new List<OrderStatus>() { OrderStatus.Payed, OrderStatus.Invalid };
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && !x.Del && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes)
            && orderStatusList.Contains(x.OrderStatus));

            SortDefinition<Order> sort = Sort.Descending(t => t.ID);
            return GetListAsync(filter, sort: sort);
        }
        #endregion

        /// <summary>
        /// 获取指定用户的最后一笔已支付的订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public Task<Order> GetLastPaydByUser(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && !x.Del && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes)
            & x.OrderStatus == OrderStatus.Payed);

            var sort = Sort.Descending(x => x.ExpireTime).Descending(x => x.ID);

            return GetAsync(filter, sort: sort);
        }


        #region 获取指定订单
        /// <summary>
        /// 根据订单ID获取指定订单
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<Order> GetByID(long id, long mallID)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);

            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据订单ID集合获取对应订单集合【退单列表专用】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<Order>> GetRefundListByIDs(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.MallID == mallID);
            var projection = Projection.Include(x => x.ID).Include(x => x.OrderNo).Include(x => x.UserID).Include(x => x.CardNo).Include(x => x.Mobile)
                .Include(x => x.SkuID).Include(x => x.CardLevelID).Include(x => x.TotalPrice);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 订单退款
        /// <summary>
        /// 可以申请退款的订单退款状态
        /// </summary>
        private readonly List<RefundState> canRefundStatusList = new List<RefundState>() { RefundState.NeverRefund, RefundState.Fail };
        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="id"></param>
        /// <param name="auditState"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task<Order> ApplyRefund(long id, AuditState auditState, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && canRefundStatusList.Contains(x.RefundState) && x.Status == 1);
            var update = Update.Set(x => x.RefundState, RefundState.Refunding).Set(x => x.AuditState, auditState)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 申请退款-审核
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task<Order> ApplyRefundAudit(long id, long updateID, string updateName)
        {
            return await ApplyRefund(id, AuditState.Waiting, updateID, updateName);
        }

        /// <summary>
        /// 申请退款-无需审核
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task<Order> ApplyRefundNoAudit(long id, long updateID, string updateName)
        {
            return await ApplyRefund(id, AuditState.Pass, updateID, updateName);
        }
        #endregion

        #region 审核通过/驳回
        /// 审核通过
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task AuditPass(long id, long updateID, string updateName)
        {
            await UpdateRefundState(id, AuditState.Pass, RefundState.Refunding, updateID, updateName);
        }

        /// <summary>
        /// 审核驳回
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task AuditReject(long id, long updateID, string updateName)
        {
            await UpdateRefundState(id, AuditState.Reject, RefundState.Fail, updateID, updateName);
        }

        /// <summary>
        /// 更改审核状态
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="auditState">审核状态</param>
        /// <param name="refundState">退款状态</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        private async Task UpdateRefundState(long id, AuditState auditState, RefundState refundState, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.AuditState, auditState).Set(x => x.RefundState, refundState)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
