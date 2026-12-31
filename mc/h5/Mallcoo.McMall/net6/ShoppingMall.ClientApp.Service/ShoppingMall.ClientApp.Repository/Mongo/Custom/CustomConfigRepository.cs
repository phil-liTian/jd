using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class CustomConfigRepository : ShoppingMallCustomBaseRep_Mongo<CustomConfig, long>
    {
        /// <summary>
        /// 获取定制活动配置
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public List<CustomConfig> GetConfigs(Expression<Func<CustomConfig, bool>> expression)
        {
            var filter = Filter.Where(expression);
            return GetList(filter: filter, projection: GetBaseProjection());
        }

        /// <summary>
        /// 获取基础返回字段对象
        /// </summary>
        /// <returns></returns>
        public ProjectionDefinition<CustomConfig> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.Sort).Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
        }

        /// <summary>
        /// 获取指定的一批定制配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<CustomConfig> GetListByIds(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.MallID == mallID);
            return GetList(filter, GetBaseProjection());
        }
    }
}
