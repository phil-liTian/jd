using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 京东聚合支付进件工单
    /// </summary>
    [DependencyIoc(typeof(JdaShopApplyMentOrderRepository))]
    public class JdaShopApplyMentOrderRepository : BaseRepositoryAsync<JdaShopApplyMentOrder, long>
    {
        /// <summary>
        /// 根据支付账号获取京东聚合进件工单
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<JdaShopApplyMentOrder> GetOrderByShopAccountId(long shopAccountId)
        {
            var filter = Filter.Where(x => x.ShopAccountId == shopAccountId && x.IsDel == false);
            return await GetAsync(filter);
        }


        /// <summary>
        /// 修改京东进件工单
        /// </summary>
        /// <param name="order"></param>
        public async System.Threading.Tasks.Task InsertOrUpdateAsync(JdaShopApplyMentOrder order)
        {
            if (order.ID > 0)
            {
                var filter = Filter.Where(x => x.ID == order.ID && x.IsDel == false);
                await UpdateOneAsync(filter, order, false, WriteConcern.Acknowledged);
            }
            else
            {
                await InsertAsync(order, WriteConcern.Acknowledged);
            }
        }




        /// <summary>
        /// 分页获取京东聚合进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
        /// <param name="mchId"></param>
        /// <param name="accountType"></param>
        /// <param name="merchantState"></param>
        /// <param name="orgType"></param>
        /// <param name="applyStartTime"></param>
        /// <param name="applyEndTime"></param>
        /// <param name="applyUserName"></param>
        /// <param name="channel"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<Tuple<List<JdaShopApplyMentOrder>, long>> GetPage(long mallId, string applyMentOrderId, string shopName, string customerNum, string shopNum, string merchantState, string orgType,
  string applyStartTime, string applyEndTime, string applyUserName, string channel, string shopAccountId, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.IsDel == false);
            if (mallId > 0)
            {
                filter = Filter.And(filter,Filter.Where(x => x.MallId == mallId));
            }
            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopName.Contains(shopName)));
            if (!string.IsNullOrEmpty(applyMentOrderId))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyMentOrderId == applyMentOrderId));
            if (!string.IsNullOrEmpty(customerNum))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ChannelOrderId == customerNum));
            if (!string.IsNullOrEmpty(shopNum))
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopNum == shopNum));
            if (!string.IsNullOrEmpty(orgType))
                filter = Filter.And(filter,
                    Filter.Where(x => x.OrganizationType == (JdACustomerType)int.Parse(orgType)));
            if (!string.IsNullOrEmpty(merchantState))
                filter = Filter.And(filter,
                    Filter.Where(x => x.JdAMerchantState == (MerchantState)int.Parse(merchantState)));
            if (!string.IsNullOrEmpty(applyStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(applyStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.ApplyTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(applyEndTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(applyEndTime, out endTime))
                {
                    endTime = endTime.AddDays(1);
                    filter = Filter.And(filter,
                 Filter.Where(x => x.ApplyTime < endTime));
                }
            }
            if (!string.IsNullOrEmpty(applyUserName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyUserName == applyUserName));

            if (!string.IsNullOrEmpty(shopAccountId))
            {
                long accountId = 0;
                if (long.TryParse(shopAccountId, out accountId) && accountId > 0)
                {
                    filter = Filter.And(filter,
                                 Filter.Where(x => x.ShopAccountId == accountId));
                }
            }
            var sort = Sort.Descending(nameof(JdaShopApplyMentOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<JdaShopApplyMentOrder>, long>(list, count);
        }


        /// <summary>
        /// 删除进件工单
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<bool> DeleteJdOrderByAccountId(long shopAccountId)
        {
            UpdateDefinitionBuilder<JdaShopApplyMentOrder> Update = new UpdateDefinitionBuilder<JdaShopApplyMentOrder>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.ShopAccountId == shopAccountId && x.IsDel == false, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 查询商场内进件已完结的工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<JdaShopApplyMentOrder>> GetFinishedOrdersByMallId(long mallId,string keyName,int pageSize, int pageIndex)
        {
            var filter = Filter.Where(x => x.MallId == mallId && x.ApplyBusinessStatus== ApplyBusinessStatus.Normal && x.IsDel == false && x.ApplyType== ShopApplyType.Add);
            if (!string.IsNullOrEmpty(keyName))
                filter = Filter.And(filter,
                    Filter.Where(x => x.MerchantName.Contains(keyName)));
            var sort = Sort.Descending(nameof(JdaShopApplyMentOrder.ID));
            return await this.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 恢复进件信息
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<bool> RecoveryJdOrderByAccountId(long shopAccountId)
        {
            UpdateDefinitionBuilder<JdaShopApplyMentOrder> Update = new UpdateDefinitionBuilder<JdaShopApplyMentOrder>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, false);
            var result = await (UpdateManyAsync(filterExp: x => x.ShopAccountId == shopAccountId && x.IsDel == true, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 获取已进件四方聚合的商场
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<JdaShopApplyMentOrder>> GetAllJdaOrder()
        {
            var filter = Filter.Where(x => x.IsDel == false && x.MallId > 0);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallId);
            return await GetListAsync(filter, projection);
        }
    }
}
