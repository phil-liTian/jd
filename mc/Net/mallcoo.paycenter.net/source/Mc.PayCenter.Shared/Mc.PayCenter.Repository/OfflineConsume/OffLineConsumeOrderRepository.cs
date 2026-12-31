using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.OfflineConsume
{

    [DependencyIoc(typeof(OffLineConsumeOrderRepository))]
    public class OffLineConsumeOrderRepository : BaseRepositoryAsync<OffLineConsumeOrder, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <returns></returns>
        public async Task<List<OffLineConsumeOrder>> GetOffLineOrderListByCreateTime(string createStartTime,string createEndTime)
        {

            var filter = Filter.Eq(nameof(OffLineConsumeOrder.Status), OffLineSyncStatus.WaitSync);

            if (!string.IsNullOrEmpty(createStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(createStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(createEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(createEndTime, out endTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime <= endTime));
                }
            }
            var sort = Sort.Descending(nameof(OffLineConsumeOrder.ID));
            var list = await GetListAsync(filter, null, sort);
            return list;
        }
    }
}
