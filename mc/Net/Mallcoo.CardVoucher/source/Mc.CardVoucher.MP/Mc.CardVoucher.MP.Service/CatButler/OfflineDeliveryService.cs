using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 投放记录
    /// </summary>
    public class OfflineDeliveryService
    {
        /// <summary>
        /// 投放记录仓储
        /// </summary>
        private OfflineDeliveryRespositoryAsync offDeliveryAsync
        {
            get { return RepositoryContainer.Resolve<OfflineDeliveryRespositoryAsync>(); }
        }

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
        public Task<Tuple<List<OfflineDelivery>, long>> GetList(long mid, long? offlinID, OperatorType opType, DateTime? opStartTime, DateTime? opEndTime, int skip = 0, int limit = 10)
        {
            return offDeliveryAsync.GetList(mid: mid, offlinID: offlinID, opType: opType, opStartTime: opStartTime, opEndTime: opEndTime, skip: skip, limit: limit);
        }
        #endregion 


        /// <summary>
        /// 新增操作记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<bool> Add(OfflineDelivery entity)
        {
            return offDeliveryAsync.Add(entity: entity);
        }

        /// <summary>
        /// 循环增加数据
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddBatch(List<OfflineDelivery> entityList)
        {
            return offDeliveryAsync.InsertBatchAsync(entitys: entityList);
        }

    }
}
