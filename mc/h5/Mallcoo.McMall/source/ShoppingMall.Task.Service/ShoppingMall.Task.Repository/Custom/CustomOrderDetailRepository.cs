using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 定制单 明细 
    /// </summary>
    public class CustomOrderDetailRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderDetail, long>
    {

        /// <summary>
        /// 获取定制单明细列表（仅返回部分字段）
        /// </summary>
        /// <param name="corderDetailIds"></param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetList(List<long> corderDetailIds)
        {
            var filter = Filter.Where(x => corderDetailIds.Contains(x.ID));
            var project = Projection.Include(x => x.ID).Include(x => x.ProductName);
            return GetList(filter: filter, projection: project);
        }
    }
}
