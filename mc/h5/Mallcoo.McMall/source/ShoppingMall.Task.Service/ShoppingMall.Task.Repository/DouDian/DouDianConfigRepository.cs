using ShoppingMall.Entity.DouDian;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.DouDian
{
    /// <summary>
    /// 抖音的抖店配置仓储
    /// </summary>
    public class DouDianConfigRepository : ShoppingMallBaseRepository_Mongo<DouDianConfig, string>
    {
        /// <summary>
        /// 获取新添加进来的配置集合
        /// </summary>
        /// <returns></returns>
        public List<DouDianConfig> GetListByNew()
        {
            var filter = Filter.Where(x => x.CreateTime >= DateTime.Now.AddDays(-1));

            return GetList(filter, GetBaseProjection());
        }


        /// <summary>
        /// 根据抖店获取对应的猫酷商场ID
        /// </summary>
        /// <param name="ddShopID">抖店店铺ID</param>
        /// <returns></returns>
        public long GetMallByShop(long ddShopID)
        {
            var filter = Filter.Where(x => x.DouDianShopID == ddShopID);

            DouDianConfig config = Get(filter, GetBaseProjection());
            return config != null ? config.MallID : 0;
        }


        /// <summary>
        /// 获取基础查询字段配置
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<DouDianConfig> GetBaseProjection()
        {
            return Projection.Exclude(x => x.Creator).Exclude(x => x.CreatorID).Exclude(x => x.CreateTime)
                .Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.UpdateTime);
        }
    }
}
