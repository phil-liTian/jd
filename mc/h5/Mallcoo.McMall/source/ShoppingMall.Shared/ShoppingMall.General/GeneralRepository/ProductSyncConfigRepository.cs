using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.General.GeneralRepository
{
    /// <summary>
    /// 商品同步配置仓储
    /// </summary>
    public class ProductSyncConfigRepository : ShoppingMallBaseRepository_Mongo<ProductSyncConfig, long>
    {
        /// <summary>
        /// 获取指定渠道对应的所有商场ID
        /// </summary>
        /// <param name="productSource3TP">第三方渠道枚举</param>
        /// <returns></returns>
        public List<long> GetMallIDsBy3TP(ProductSource3TP productSource3TP)
        {
            var filter = Filter.Where(x => x.SyncType == productSource3TP);
            var projection = Projection.Include(x => x.MallId);

            List<ProductSyncConfig> configList = GetList(filter, projection);
            return configList.Select(x => x.MallId).ToList();
        }

        /// <summary>
        /// 获取指定商场拥有的所有第三方渠道（写入后可能会立即查询）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public List<ProductSource3TP> Get3TPsByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.MallId == mallID);
            var projection = Projection.Include(x => x.SyncType);

            List<ProductSyncConfig> configList = GetList(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
            return configList.Select(x => x.SyncType).ToList();
        }

        /// <summary>
        /// 指定商场添加一批指定第三方渠道（写入后可能会立即查询）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="productSource3TPList">第三方渠道集合</param>
        public void AddBatchForMall(long mallID, List<ProductSource3TP> productSource3TPList)
        {
            List<ProductSyncConfig> entityList = new List<ProductSyncConfig>(productSource3TPList.Count);
            foreach (ProductSource3TP ps3TP in productSource3TPList)
            {
                entityList.Add(new ProductSyncConfig()
                {
                    MallId = mallID,
                    SyncType = ps3TP
                });
            }

            InsertBatch(entityList, WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 删除指定商场的所有渠道配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        public void DeleteForMall(long mallID)
        {
            var filter = Filter.Where(x => x.MallId == mallID);
            DeleteMany(filter);
        }
    }
}
