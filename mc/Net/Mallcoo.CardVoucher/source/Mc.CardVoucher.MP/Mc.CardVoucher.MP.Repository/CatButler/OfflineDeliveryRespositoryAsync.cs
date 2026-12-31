using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 投放记录
    /// </summary>
    public class OfflineDeliveryRespositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<OfflineDelivery, long>
    {

        #region 查询投放记录数据

        /// <summary>
        /// 查询投放记录数据
        /// </summary>
        /// <param name="opType">操作类型</param>
        /// <param name="opStartTime">操作开始时间</param>
        /// <param name="opEndTime">操作结束时间</param>
        /// <param name="skip">跳过</param>
        /// <param name="limit">每页显示多少</param>
        /// <returns></returns>
        public async Task<Tuple<List<OfflineDelivery>, long>> GetList(long mid,long? offlinID,OperatorType opType, DateTime? opStartTime, DateTime? opEndTime, int skip = 0, int limit = 10)
        {
            var filter = Filter.Eq(nameof(OfflineDelivery.MallID), mid);
            if((int)opType>0)
            {
                filter = filter & Filter.Eq(nameof(OfflineDelivery.OperatorType), opType);
            }
            if(offlinID.HasValue && offlinID.Value>0)
            {
                filter = filter & Filter.Eq(nameof(OfflineDelivery.OfflineID), offlinID.Value);
            }
            if(opStartTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(OfflineDelivery.OperatorTime), opStartTime.Value);
            }
            if(opEndTime.HasValue)
            {
                var endTime = Convert.ToDateTime((opEndTime.Value.ToString("yyyy-MM-dd") + " 23:59:59"));
                filter = filter & Filter.Lte(nameof(OfflineDelivery.OperatorTime), endTime);
            }
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(OfflineDelivery.OperatorTime)), limit: limit, skip: skip);

            return new Tuple<List<OfflineDelivery>, long>(list, count);
        }

        #endregion

        #region 新增操作记录

        /// <summary>
        /// 新增操作记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(OfflineDelivery entity)
        {
            await base.InsertAsync(entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        #endregion


    }
}
