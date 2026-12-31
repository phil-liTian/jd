using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.ContractModel.MP.OrderRefund;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.MP.Repository.Orders
{
    /// <summary>
    /// 退单表仓储
    /// </summary>
    public class OrderRefundRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderRefund, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(OrderRefund entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 重新退款
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task<OrderRefund> ReRefund(string id, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && x.RefundState == Enum.RefundState.Fail);
            var update = Update.Set(x => x.RefundState, Enum.RefundState.Refunding)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        #region 审核驳回
        /// <summary>
        /// 审核驳回
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="rejectReason">驳回原因</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task<OrderRefund> AuditReject(string id, string rejectReason, long updateID, string updateName)
        {
            var filter = GetAuditFilter(id);
            var update = Update.Set(x => x.RefundState, Enum.RefundState.Fail).Set(x => x.RefundFailReason, "申请被驳回")
                .Set(x => x.AuditState, Enum.AuditState.Reject).Set(x => x.RejectReason, rejectReason)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 审核通过
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task<OrderRefund> AuditPass(string id, long updateID, string updateName)
        {
            var filter = GetAuditFilter(id);
            var update = Update.Set(x => x.AuditState, Enum.AuditState.Pass)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 获取审核的查询条件
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        private FilterDefinition<OrderRefund> GetAuditFilter(string id)
        {
            return Filter.Where(x => x.ID == id && x.AuditState == Enum.AuditState.Waiting && x.RefundState == Enum.RefundState.Refunding && !x.Del && x.Status == 1);
        }
        #endregion

        /// <summary>
        /// 根据ID获取指定退单实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<OrderRefund> GetByID(long mallID, string id)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && !x.Del);

            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据ID获取指定退单实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">主键</param>
        /// <param name="orderID">订单ID</param>
        /// <returns></returns>
        public async Task<OrderRefund> GetByID(long mallID, string id, long orderID)
        {
            var filter = Filter.Where(x => x.ID == id && x.OrderID == orderID && x.MallID == mallID);

            return await GetAsync(filter);
        }

        /// <summary>
        /// 获取指定订单对应的最新退单信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<OrderRefund> GetNewByOrder(long mallID, long orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID && x.MallID == mallID && !x.Del);
            var sort = Sort.Descending(x => x.CreateTime);

            return await GetAsync(filter, sort: sort);
        }

        /// <summary>
        /// 获取指定用户对应的所有退款单
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<List<OrderRefund>> GetListByUser(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && !x.Del);
            var sort = Sort.Descending(x => x.CreateTime);

            return await GetListAsync(filter, limit: 99);
        }

        /// <summary>
        /// 获取订单对应的退款金额
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public async Task<List<OrderRefund>> GetPriceListByOrders(long mallID, IEnumerable<long> orderIds)
        {
            var filter = Filter.Where(x => x.MallID == mallID && orderIds.Contains(x.OrderID) && !x.Del);
            var sort = Sort.Descending(x => x.CreateTime);
            var projection = Projection.Include(x => x.ID).Include(x => x.OrderID).Include(x => x.RefundPrice);

            return await GetListAsync(filter, projection, sort);
        }

        /// <summary>
        /// 获取指定商场的待审核退单数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<long> GetCountByWaitAudit(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.AuditState == Enum.AuditState.Waiting && x.RefundState == Enum.RefundState.Refunding && !x.Del);

            return await CountAsync(filter);
        }



        #region 分页获取退单列表
        /// <summary>
        /// 分页获取退单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<OrderRefund>> GetPage(GetRefundPageRequest request)
        {
            var filter = GetPageFilter(request);
            var sort = Sort.Descending(x => x.CreateTime);
            var skipCount = (request.PageIndex - 1) * request.PageSize;

            return await GetListAsync(filter, sort: sort, limit: request.PageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取分页条件总数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetTotalCount(GetRefundPageRequest request)
        {
            return await CountAsync(GetPageFilter(request));
        }

        /// <summary>
        /// 获取分页查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private FilterDefinition<OrderRefund> GetPageFilter(GetRefundPageRequest request)
        {
            var filter = Filter.Where(x => x.MallID == request.MallID && x.Status == 1 && !x.Del);

            if (request.UserID > 0)
            {
                filter &= Filter.Where(x => x.UserID == request.UserID);
            }
            if (!string.IsNullOrWhiteSpace(request.OrderNo))
            {
                filter &= Filter.Where(x => x.OrderNo == request.OrderNo);
            }
            if (!string.IsNullOrWhiteSpace(request.RefundNo))
            {
                filter &= Filter.Where(x => x.ID == request.RefundNo);
            }
            if (request.AuditState > 0)
            {
                filter &= Filter.Where(x => x.AuditState == request.AuditState);
            }
            if (request.RefundState > 0)
            {
                filter &= Filter.Where(x => x.RefundState == request.RefundState);
            }

            #region 退款时间
            if (request.RefundTimeStart.HasValue)
            {
                filter &= Filter.Where(x => x.RefundTime >= request.RefundTimeStart);
            }
            if (request.RefundTimeEnd.HasValue)
            {
                filter &= Filter.Where(x => x.RefundTime <= request.RefundTimeEnd);
            }
            #endregion

            return filter;
        }
        #endregion
    }
}
