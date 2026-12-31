using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(IPaymentOrderFlowRepository))]
    public class PaymentOrderFlowRepository : PayCenterBaseRepository<PaymentOrderFlow, string>, IPaymentOrderFlowRepository
    {
        /// <summary>
        /// 填充支付参数结果
        /// </summary>
        /// <param name="flow"></param>
        /// <returns></returns>
        public async Task FillPayParamsResult(PaymentOrderFlow flow)
        {
            var filter = Filter.Eq(nameof(PaymentOrderFlow.ID), flow.ID);
            var update = Update.Set(nameof(PaymentOrderFlow.ComponentPayStatus), flow.ComponentPayStatus)
                .Set(nameof(PaymentOrderFlow.UpdateTime), DateTime.Now)
                .Set(nameof(PaymentOrderFlow.DataSource), flow.DataSource)
                .Set(nameof(PaymentOrderFlow.ComponentErrorMsg), flow.ComponentErrorMsg);
            await this.UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 根据支付订单号获取列表
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task<List<PaymentOrderFlow>> GetListByPayOrderIds(List<string> payOrderIds)
        {
            if (payOrderIds == null || payOrderIds.Count <= 0)
            {
                return null;
            }
            var filter = Filter.In(nameof(PaymentOrderFlow.PayOrderId), payOrderIds);
            var sort = Sort.Descending(nameof(PaymentOrderFlow.CreateTime));
            return base.GetListAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}
