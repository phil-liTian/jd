using Mallcoo.Mall.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Repository
{
    /// <summary>
    /// 投放点信息【异步】
    /// </summary>
    public class DeliveryPointRepositoryAsync : MallSPBaseRepository_Mongo<DeliveryPoint, long>
    {
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetDeliveryPointList(BsonDocumentFilterDefinition<DeliveryPoint> filter,int limit,int skip)
        {
            var sort = Sort.Descending(nameof(DeliveryPoint.ID));

            return await base.GetListAsync(filter: filter, sort: sort, limit: limit, skip: skip);

        }
    }

    /// <summary>
    /// 投放点信息【同步】
    /// </summary>
    public class DeliveryPointRepositorySync : MallSPBaseRepositorySync_Mongo<DeliveryPoint, long>
    {
        /// <summary>
        /// 通过小票ID查询
        /// </summary>
        /// <param name="stqcID"></param>
        /// <returns></returns>
        public List<DeliveryPoint> GetListByStqcID_Sync(long stqcID)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);
            return base.GetList(filter: filter);
        }
    }
    

}
