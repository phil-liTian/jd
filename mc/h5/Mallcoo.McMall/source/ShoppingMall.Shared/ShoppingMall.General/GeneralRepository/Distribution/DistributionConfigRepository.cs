using MongoDB.Driver;
using ShoppingMall.Entity.Distribution;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository.Distribution
{
    /// <summary>
    /// 分销配置表仓储
    /// </summary>
    public class DistributionConfigRepository : ShoppingMallBaseRepository_Mongo<DistributionConfig, long>
    {
        /// <summary>
        /// 获取指定商场对应的分销配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public DistributionConfig GetByMall(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return Get(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取基础Projection
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<DistributionConfig> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
