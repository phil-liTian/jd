using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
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
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.Sort).Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            return GetList(filter: filter, projection: project);
        }
    }
}
