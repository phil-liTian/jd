using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Subsidy
{
    [DependencyIoc(typeof(ISubsidyOrderRepository))]
    public class SubsidyOrderRepository : PayCenterBaseRepository<SubsidyOrder, string>, ISubsidyOrderRepository
    {
        /// <summary>
        /// 更新补差订单信息，这边为了简单，会将所有的数据进行变更，未来可能会写的更详细一点
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateById(SubsidyOrder order)
        {
            order.SetCommonData();
            await this.InsertOrUpdateAsync(order, false);
        }

        /// <summary>
        /// 更新补差订单信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task InsertOrUpdate(SubsidyOrder order)
        {
            await this.InsertOrUpdateAsync(order, false);
        }

        /// <summary>
        /// 通过支付单订单号获取补差订单
        /// </summary>
        /// <returns></returns>
        public async Task<SubsidyOrder> GetSubsidyOrderByPayOrderId(string payOrderId)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.PayOrderId), payOrderId);
            var sort = Sort.Descending(nameof(SubsidyOrder.CreateTime));
            return await this.GetAsync(filter, sort: sort);
        }

        /// <summary>
        /// 查询补差订单数据
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>

        public async Task<List<SubsidyOrder>> GetSubsidyOrdersByMchIdAndChannel(long mchId, PayChannel channel)
        {
            var filter = Filter.Where(p => p.ShopMchId == mchId && p.SharingChannel == channel && p.SubsidyCombineStatus != SubsidyCombineStatus.SubsidySucces);
            var projection = Projection.Include(nameof(SubsidyOrder.Amount))
                           .Include(nameof(SubsidyOrder.CanReturnSubsidyAmount))
                           .Include(nameof(SubsidyOrder.ShopMchId))
                           .Include(nameof(SubsidyOrder.ID));
            return await this.GetListAsync(filter, projection);
        }
        /// <summary>
        /// 查询补差订单数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<long> GetTotalCount(SubsidyOrder condition, int status, string startCreateTime, string endCreateTime)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.MallId), condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.ID), condition.ID);
            }

            if (!string.IsNullOrEmpty(condition.SubsidyOrderNo))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubsidyOrderNo), condition.SubsidyOrderNo);
            }

            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.PayOrderId), condition.PayOrderId);
            }

            if (!string.IsNullOrEmpty(condition.SubMchId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubMchId), condition.SubMchId);
            }

            //补差中
            if (status == 1)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.None, SubsidyDataStatus.WaitData, SubsidyDataStatus.DataComplete, SubsidyDataStatus.Processing };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.None };

                filter = filter & (
                    Filter.In("SettlementSubsidy.SubsidyDataStatus", subsiding) &
                    Filter.In("PayChannelSubsidy.SubsidiesStatus", channelSubsiding));
            }

            //补差失败
            if (status == 2)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.FundNotEnough, SubsidyDataStatus.Fail, SubsidyDataStatus.FundRoolBack };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.FAIL, SubsidiesStatus.REFUND };
                filter = filter & (
                         Filter.In("SettlementSubsidy.SubsidyDataStatus", subsiding) |
                         Filter.In("PayChannelSubsidy.SubsidiesStatus", channelSubsiding));

            }

            //补差成功
            if (status == 3)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.Complete };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.SUCCESS };
                filter = filter & (
                        Filter.Eq("SettlementSubsidy.SubsidyDataStatus", SubsidyDataStatus.Complete) &
                        Filter.Eq("PayChannelSubsidy.SubsidiesStatus", SubsidiesStatus.SUCCESS));
            }

            if (!string.IsNullOrEmpty(startCreateTime))
            {
                DateTime beginTime = DateTime.Now;
                if (DateTime.TryParse(startCreateTime, out beginTime))
                {
                    filter = filter & Filter.Gte(nameof(SubsidyOrder.CreateTime), beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime, out endTime))
                {
                    filter = filter & Filter.Lte(nameof(SubsidyOrder.CreateTime), endTime);
                }
            }
            return await this.CountAsync(filter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetPage(SubsidyOrder condition, int pageIndex, int pageSize, int status, string startCreateTime, string endCreateTime)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.MallId), condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.ID), condition.ID);
            }

            if (!string.IsNullOrEmpty(condition.SubsidyOrderNo))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubsidyOrderNo), condition.SubsidyOrderNo);
            }

            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.PayOrderId), condition.PayOrderId);
            }

            if (!string.IsNullOrEmpty(condition.SubMchId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubMchId), condition.SubMchId);
            }

            //补差中
            if (status == 1)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.None, SubsidyDataStatus.WaitData, SubsidyDataStatus.DataComplete, SubsidyDataStatus.Processing };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.None };
                SubsidyCombineStatus[] subsidyCombineStatuses = new SubsidyCombineStatus[] {
                    SubsidyCombineStatus.Subsiding
                };
                filter = filter & (
                   (Filter.In("SettlementSubsidy.SubsidyDataStatus", subsiding) &
                    Filter.In("PayChannelSubsidy.SubsidiesStatus", channelSubsiding) &
                    Filter.Ne("SharingChannel", PayChannel.AllInSharing)) |
                    Filter.In("SubsidyCombineStatus", subsidyCombineStatuses));
            }

            //补差失败
            if (status == 2)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.FundNotEnough, SubsidyDataStatus.Fail, SubsidyDataStatus.FundRoolBack };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.FAIL, SubsidiesStatus.REFUND };
                filter = filter & (
                         Filter.In("SettlementSubsidy.SubsidyDataStatus", subsiding) |
                         Filter.In("PayChannelSubsidy.SubsidiesStatus", channelSubsiding) |
                         Filter.Eq("SubsidyCombineStatus", SubsidyCombineStatus.SubsidyFail));

            }

            //补差成功
            if (status == 3)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.Complete };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.SUCCESS };
                filter = filter & (
                       (Filter.Eq("SettlementSubsidy.SubsidyDataStatus", SubsidyDataStatus.Complete) &
                        Filter.Eq("PayChannelSubsidy.SubsidiesStatus", SubsidiesStatus.SUCCESS)) |
                         Filter.Eq("SubsidyCombineStatus", SubsidyCombineStatus.SubsidySucces));
            }

            //待补差
            if (status == 4)
            {
                filter = filter & (
                             Filter.Eq("SubsidyCombineStatus", SubsidyCombineStatus.SubsidyWait));
            }

            if (!string.IsNullOrEmpty(startCreateTime))
            {
                DateTime beginTime = DateTime.Now;
                if (DateTime.TryParse(startCreateTime, out beginTime))
                {
                    filter = filter & Filter.Gte(nameof(SubsidyOrder.CreateTime), beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime, out endTime))
                {
                    filter = filter & Filter.Lte(nameof(SubsidyOrder.CreateTime), endTime);
                }
            }

            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(nameof(SubsidyOrder.CreateTime));
            return await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);
        }

        /// <summary>
        ///  通过订单Id，获取补差订单表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetSubsidyOrders(List<string> orderIds)
        {
            var subsidyOrderList = new List<SubsidyOrder>();
            var filter = Filter.In(nameof(SubsidyOrder.PayOrderId), orderIds);
            var subsidyOrders = await this.GetListAsync(filter);
            if (subsidyOrders != null)
            {
                subsidyOrderList = subsidyOrders.GroupBy(l => l.PayOrderId).Select(l =>
                {
                    return l.OrderBy(m => m.CreateTime).FirstOrDefault();
                }).ToList(); ;
            }
            return subsidyOrderList;
        }

        /// <summary>
        /// 获取完成补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetCompleteSubsidyOrders(long mallId, string beginTime, string endTime, long accountId)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.MallId), mallId)
                      & Filter.Eq(nameof(SubsidyOrder.ShopMchId), accountId)
                      & Filter.Eq(nameof(SubsidyOrder.SubsidyCombineStatus), SubsidyCombineStatus.SubsidySucces)
                      & Filter.Gte(nameof(SubsidyOrder.SubsidyCombineCompleteTime), DateTime.Parse(beginTime + " 00:00:00"))
                      & Filter.Lte(nameof(SubsidyOrder.SubsidyCombineCompleteTime), DateTime.Parse(endTime + " 23:59:59"));
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 分頁获取补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetPageByCombineOrderId(int pageIndex, int pageSize, string combineOrderId)
        {
            SubsidyCombineStatus[] notifyStateList = new SubsidyCombineStatus[] { SubsidyCombineStatus.SubsidyWait, SubsidyCombineStatus.SubsidyFail };
            var filter = Filter.Eq(nameof(SubsidyOrder.CombineSubsidyOrderId), combineOrderId)
                      & Filter.In(nameof(SubsidyOrder.SubsidyCombineStatus), notifyStateList);
            var skip = pageIndex * pageSize;
            var sort = Sort.Descending(p => p.CreateTime);

            var projection = Projection.Include(nameof(SubsidyOrder.ID))
                .Include(nameof(SubsidyOrder.CanReturnSubsidyAmount))
                .Include(nameof(SubsidyOrder.Amount));
            return await this.GetListAsync(filter, projection, sort: sort, limit: pageSize, skip: skip, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 分頁获取补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetPageListByCombineOrderId(int pageIndex, int pageSize, string combineOrderId)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.CombineSubsidyOrderId), combineOrderId);
            var skip = pageIndex * pageSize;
            var sort = Sort.Descending(p => p.CreateTime);

            return await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 批量更新补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task BatchUpdatSubsidyingOrder(SubsidyCombineOrder subsidyCombineOrder)
        {
            var filter = Builders<SubsidyOrder>.Filter.Eq(a => a.CombineSubsidyOrderId, subsidyCombineOrder.ID);
            var update = Builders<SubsidyOrder>.Update
                .Set(x => x.PayChannelSubsidy.Code, subsidyCombineOrder.Code)
                .Set(x => x.PayChannelSubsidy.Message, subsidyCombineOrder.Message)
                .Set(x => x.SubsidyCombineStatus, subsidyCombineOrder.SubsidyCombineStatus)
                .Set(x => x.SubsidyOrderNo, subsidyCombineOrder.SubsidyOrderNo)
                .Set(x => x.SubsidyProfitFlowId, subsidyCombineOrder.SubsidyProfitFlowId)
                .Set(x => x.SubsidyCombineCompleteTime, subsidyCombineOrder.SubsidyCombineCompleteTime)
                .Set(x => x.UpdateTime, subsidyCombineOrder.UpdateTime);
            await UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 批量更新补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task BatchUpdatSubsidFinshOrder(SubsidyCombineOrder subsidyCombineOrder)
        {
            var filter = Builders<SubsidyOrder>.Filter.Eq(a => a.CombineSubsidyOrderId, subsidyCombineOrder.ID);
            var update = Builders<SubsidyOrder>.Update
                .Set(x => x.PayChannelSubsidy.Code, subsidyCombineOrder.Code)
                .Set(x => x.PayChannelSubsidy.Message, subsidyCombineOrder.Message)
                .Set(x => x.PayChannelSubsidy.SubsidiesStatus, subsidyCombineOrder.SubsidyCombineStatus == SubsidyCombineStatus.SubsidySucces ? SubsidiesStatus.SUCCESS : SubsidiesStatus.FAIL)
                .Set(x => x.PayChannelSubsidy.CompleteTime, subsidyCombineOrder.SubsidyCombineCompleteTime)
                .Set(x => x.SubsidyCombineStatus, subsidyCombineOrder.SubsidyCombineStatus)
                .Set(x => x.SubsidyOrderNo, subsidyCombineOrder.SubsidyOrderNo)
                .Set(x => x.SubsidyCombineCompleteTime, subsidyCombineOrder.SubsidyCombineCompleteTime)
                .Set(x => x.UpdateTime, subsidyCombineOrder.UpdateTime);
            await UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 合并补差单号获取补差的订单
        /// </summary>
        /// <param name="combineSubsidyId"></param>
        /// <returns></returns>
        public async Task<List<string>> GetPayOrderIdByCombineSubsidyId(string combineSubsidyId)
        {
            var filter = Builders<SubsidyOrder>.Filter.Eq(a => a.CombineSubsidyOrderId, combineSubsidyId);
            var projection = Projection.Include(nameof(SubsidyOrder.ID))
                .Include(nameof(SubsidyOrder.PayOrderId));
            var subsidyOrders = await GetListAsync(filter, projection);
            return subsidyOrders.Select(a => a.PayOrderId).ToList();
        }

        /// <summary>
        /// 合并支付单号获取补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<string>> GetPayOrderIdByCombineId(string combineId)
        {
            var filter = Builders<SubsidyOrder>.Filter.Eq(a => a.CombineOrderId, combineId);
            var projection = Projection.Include(nameof(SubsidyOrder.ID))
                .Include(nameof(SubsidyOrder.PayOrderId));
            var subsidyOrders = await GetListAsync(filter, projection);
            return subsidyOrders.Select(a => a.PayOrderId).ToList();
        }

        /// <summary>
        /// 锁定补差的订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task SubsidyReturnOrder(string payOrderId, long returnSubsidyAmount)
        {
            var filter = Builders<SubsidyOrder>.Filter.Eq(a => a.PayOrderId, payOrderId);
            var update = Builders<SubsidyOrder>.Update.Set(x => x.CanReturnSubsidyAmount, returnSubsidyAmount);
            await UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 查询补差订单数据 数量
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>

        public async Task<long> GetCountByMchIdAndChannel(long mchId, PayChannel channel, string beginTime, string endTime)
        {
            var filter = Filter.Where(p => p.ShopMchId == mchId && p.SharingChannel == channel)
                & Filter.Gte(nameof(SubsidyOrder.CreateTime), DateTime.Parse(beginTime + " 00:00:00"))
                      & Filter.Lte(nameof(SubsidyOrder.CreateTime), DateTime.Parse(endTime + " 23:59:59"));
            return await this.CountAsync(filter);
        }

        /// <summary>
        /// 查询补差订单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetByMchIdAndChannel(long mchId, PayChannel channel, string beginTime, string endTime)
        {
            var filter = Filter.Where(p => p.ShopMchId == mchId && p.SharingChannel == channel)
                 & Filter.Gte(nameof(SubsidyOrder.CreateTime), DateTime.Parse(beginTime + " 00:00:00"))
                       & Filter.Lte(nameof(SubsidyOrder.CreateTime), DateTime.Parse(endTime + " 23:59:59"));
            return await this.GetListAsync(filter);
        }
    }
}
