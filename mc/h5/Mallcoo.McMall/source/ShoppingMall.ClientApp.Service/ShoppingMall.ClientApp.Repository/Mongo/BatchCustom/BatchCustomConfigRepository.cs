using MongoDB.Driver;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.BatchCustom
{
    public class BatchCustomConfigRepository : ShoppingMallCustomBaseRep_Mongo<BatchCustomConfig, long>
    {
        /// <summary>
        /// 获取批量定制活动配置
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public BatchCustomConfig GetConfig(long mallId)
        {
            var filter = Filter.Where(x => x.MallID==mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            //var project = Projection.Include(x => x.MinAmount);
            return Get(filter: filter, projection: null);
        }
    }
}
