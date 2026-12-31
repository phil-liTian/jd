using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.FundOversea
{
    /// <summary>
    /// 出境单出境流水表
    /// </summary>
    [DependencyIoc(typeof(FundOverseaRecordRepository))]
    public class FundOverseaRecordRepository : BaseRepositoryAsync<FundOverseaRecord, string>
    {
        /// <summary>
        /// 查询单支付单出境记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaRecord>> GetRecordList(long mallId, string payOrderId)
        {
            var filter = Filter.Eq(nameof(FundOverseaRecord.MallId), mallId)
                                & Filter.Eq(nameof(FundOverseaRecord.PaymentOrderId), payOrderId);
            var sort = Sort.Descending(l => l.ID);
            return await this.GetListAsync(filter, sort: sort);
        }

    }
}
