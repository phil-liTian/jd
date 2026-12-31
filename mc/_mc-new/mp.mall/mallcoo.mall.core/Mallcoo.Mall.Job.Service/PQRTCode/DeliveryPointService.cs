using Mallcoo.Mall.BaseRepository;
using Mallcoo.Mall.Repository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Job.Service
{
    /// <summary>
    /// 获取投放点数据
    /// </summary>
    public class DeliveryPointService
    {
        #region 仓储
        /// <summary>
        /// 异步
        /// </summary>
        private DeliveryPointRepositoryAsync dpRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<DeliveryPointRepositoryAsync>();
            }
        }
        /// <summary>
        /// 同步
        /// </summary>
        private DeliveryPointRepositorySync dpRepSync
        {
            get
            {
                return RepositoryContainer.Resolve<DeliveryPointRepositorySync>();
            }
        }
        #endregion

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<DeliveryPoint> GetListByID(long id)
        {
            return await dpRepAsync.GetAsync(id: id);
        }
        #endregion

        public async Task<long> TotalCount(BsonDocumentFilterDefinition<DeliveryPoint> filter)
        {
            return await dpRepAsync.CountAsync(filter: filter);
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetDeliveryPointList(BsonDocumentFilterDefinition<DeliveryPoint> filter, int limit, int skip)
        {
            return await dpRepAsync.GetDeliveryPointList(filter: filter, limit: limit, skip: skip);
        }

        #region 同步

        /// <summary>
        /// 根据ID查询（同步）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DeliveryPoint GetByID_Sync(long id)
        {
            return dpRepSync.Get(id: id);
        }

        /// <summary>
        /// 根据小票ID查询【同步】
        /// </summary>
        /// <param name="stqcID"></param>
        /// <returns></returns>
        public List<DeliveryPoint> GetListByStqcID_Sync(long stqcID)
        {
            return dpRepSync.GetListByStqcID_Sync(stqcID: stqcID);
        }

        #endregion 
    }
}
